using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private enum AttackState
    {
        Idle,
        Attacking,
        Cooldown
    }

    private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
    private static readonly int Attack2Hash = Animator.StringToHash("Attack2");
    private static readonly int Attack3Hash = Animator.StringToHash("Attack3");
    private static readonly int LegacyAttackHash = Animator.StringToHash("Attack");

    [Header("Attack & Timed Combo Settings")]
    [SerializeField] private float attackCooldown = 0.08f;
    [SerializeField] private float finisherCooldown = 0.34f;
    [SerializeField] private int maxComboSteps = 3;
    [SerializeField] private float comboResetWindow = 0.90f;
    [SerializeField] private int finisherBonusDamage = 1;
    [SerializeField] private float finisherKnockbackMultiplier = 1.45f;
    [SerializeField] private SwordHitbox swordHitbox;

    [Header("Separate-Layer Nature-Energy Attack VFX")]
    [SerializeField] private Sprite[] attackVfxFrames;
    [SerializeField] private Sprite[] attack2VfxFrames;
    [SerializeField] private Sprite[] attack3VfxFrames;
    [SerializeField] private float attackVfxFps = 14f;

    [Header("Fallback Timing")]
    [SerializeField] private float fallbackHitboxDuration = 0.14f;
    [SerializeField] private float stateEntryTimeout = 0.25f;

    public event Action<int, int> OnComboChanged;
    public int CurrentComboStep => currentComboStep;

    private AttackState currentState = AttackState.Idle;
    private PlayerMovement playerMovement;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer vfxRenderer;
    private Animator animator;
    private bool has3HitComboStates;
    private bool hasLegacyAttackState;
    private bool hasComboStepParam;

    private int currentComboStep;
    private float comboResetTimer;
    private bool bufferedNextAttack;
    private Coroutine vfxCoroutine;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
            SetupVfxLayer(visual);
        }

        if (spriteRenderer == null)
            Debug.LogError("PlayerAttack: SpriteRenderer not found on Visual!", this);

        if (swordHitbox == null)
            swordHitbox = GetComponentInChildren<SwordHitbox>();

        if (swordHitbox == null)
            Debug.LogError("PlayerAttack: SwordHitbox not found!", this);

        if (GetComponent<UmariaSkillController>() == null)
            gameObject.AddComponent<UmariaSkillController>();
    }

    private void Start()
    {
        CacheAnimatorCapabilities();
    }

    private void CacheAnimatorCapabilities()
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        bool hasTrigger = HasAnimatorParameter("Attack", AnimatorControllerParameterType.Trigger);
        hasComboStepParam = HasAnimatorParameter("ComboStep", AnimatorControllerParameterType.Int);
        has3HitComboStates = hasTrigger
            && hasComboStepParam
            && animator.HasState(0, Attack1Hash)
            && animator.HasState(0, Attack2Hash)
            && animator.HasState(0, Attack3Hash);
        hasLegacyAttackState = hasTrigger && animator.HasState(0, LegacyAttackHash);
    }

    private void SetupVfxLayer(Transform visual)
    {
        Transform existing = visual.Find("AttackVFX");
        if (existing != null)
        {
            vfxRenderer = existing.GetComponent<SpriteRenderer>();
        }
        else if ((attackVfxFrames != null && attackVfxFrames.Length > 0)
                 || (attack2VfxFrames != null && attack2VfxFrames.Length > 0)
                 || (attack3VfxFrames != null && attack3VfxFrames.Length > 0))
        {
            GameObject vfxObj = new GameObject("AttackVFX");
            vfxObj.transform.SetParent(visual, false);
            vfxObj.transform.localPosition = Vector3.zero;
            vfxObj.transform.localScale = Vector3.one;
            vfxRenderer = vfxObj.AddComponent<SpriteRenderer>();
        }

        if (vfxRenderer != null && spriteRenderer != null)
        {
            vfxRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
            vfxRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
            vfxRenderer.enabled = false;
        }
    }

    private bool HasAnimatorParameter(string paramName, AnimatorControllerParameterType paramType)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName && param.type == paramType)
                return true;
        }

        return false;
    }

    private bool ReadAttackPressedThisFrame()
    {
        if (Input.GetMouseButtonDown(0)
            || Input.GetKeyDown(KeyCode.J)
            || Input.GetKeyDown(KeyCode.K)
            || Input.GetKeyDown(KeyCode.Z)
            || Input.GetKeyDown(KeyCode.X))
        {
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.jKey.wasPressedThisFrame || kb.kKey.wasPressedThisFrame
            || kb.zKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.buttonWest.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame))
            return true;

        return false;
    }

    private void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        if (vfxRenderer != null && vfxRenderer.enabled && spriteRenderer != null)
            vfxRenderer.flipX = spriteRenderer.flipX;

        if (currentComboStep > 0 && currentState == AttackState.Idle)
        {
            comboResetTimer -= Time.deltaTime;
            if (comboResetTimer <= 0f)
                ResetCombo();
        }

        if (ReadAttackPressedThisFrame())
        {
            if (currentState == AttackState.Idle)
                StartCoroutine(AttackRoutine());
            else
                bufferedNextAttack = true;
        }
    }

    private IEnumerator AttackRoutine()
    {
        do
        {
            bufferedNextAttack = false;
            currentState = AttackState.Attacking;

            currentComboStep = (currentComboStep % Mathf.Max(1, maxComboSteps)) + 1;
            comboResetTimer = comboResetWindow;
            OnComboChanged?.Invoke(currentComboStep, maxComboSteps);

            bool isFinisher = currentComboStep >= maxComboSteps;
            if (playerMovement != null)
            {
                float stepSpeed = isFinisher ? 3.5f : (currentComboStep == 2 ? 2.4f : 2.0f);
                playerMovement.ApplyAttackStep(stepSpeed, isFinisher ? 0.14f : 0.10f);
            }
            TriggerAttackVfx(currentComboStep);

            if ((has3HitComboStates || hasLegacyAttackState) && animator != null)
            {
                string expectedStateName = has3HitComboStates
                    ? $"Attack{Mathf.Clamp(currentComboStep, 1, 3)}"
                    : "Attack";

                if (hasComboStepParam)
                    animator.SetInteger("ComboStep", currentComboStep);

                animator.ResetTrigger("Attack");
                animator.SetTrigger("Attack");

                yield return null;

                float waitElapsed = 0f;
                while (!animator.GetCurrentAnimatorStateInfo(0).IsName(expectedStateName)
                       && waitElapsed < stateEntryTimeout)
                {
                    waitElapsed += Time.deltaTime;
                    yield return null;
                }

                if (animator.GetCurrentAnimatorStateInfo(0).IsName(expectedStateName))
                {
                    while (animator.GetCurrentAnimatorStateInfo(0).IsName(expectedStateName)
                           && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.96f)
                    {
                        yield return null;
                    }
                }
                else
                {
                    yield return ExecuteFallbackHitboxWindow();
                }
            }
            else
            {
                yield return ExecuteFallbackHitboxWindow();
            }

            if (swordHitbox != null)
                swordHitbox.EndAttack();

            currentState = AttackState.Cooldown;
            float cooldown = isFinisher ? finisherCooldown : attackCooldown;
            yield return new WaitForSeconds(cooldown);

            if (isFinisher)
            {
                bufferedNextAttack = false;
                ResetCombo();
            }
        }
        while (bufferedNextAttack && (GameManager.Instance == null || (!GameManager.Instance.IsPaused && !GameManager.Instance.IsGameOver)));

        currentState = AttackState.Idle;
    }

    private void TriggerAttackVfx(int step)
    {
        Sprite[] frames = step switch
        {
            2 when attack2VfxFrames != null && attack2VfxFrames.Length > 0 => attack2VfxFrames,
            3 when attack3VfxFrames != null && attack3VfxFrames.Length > 0 => attack3VfxFrames,
            _ => attackVfxFrames
        };

        if (vfxRenderer == null || frames == null || frames.Length == 0)
            return;

        if (vfxCoroutine != null)
            StopCoroutine(vfxCoroutine);

        vfxCoroutine = StartCoroutine(PlayAttackVfxRoutine(frames));
    }

    private IEnumerator PlayAttackVfxRoutine(Sprite[] frames)
    {
        vfxRenderer.enabled = true;
        float frameDuration = 1f / Mathf.Max(1f, attackVfxFps);

        for (int i = 0; i < frames.Length; i++)
        {
            if (spriteRenderer != null)
                vfxRenderer.flipX = spriteRenderer.flipX;

            vfxRenderer.sprite = frames[i];
            yield return new WaitForSeconds(frameDuration);
        }

        vfxRenderer.enabled = false;
        vfxCoroutine = null;
    }

    private IEnumerator ExecuteFallbackHitboxWindow()
    {
        AnimationHitboxStart();
        yield return new WaitForSeconds(fallbackHitboxDuration);
        AnimationHitboxEnd();
    }

    private void ResetCombo()
    {
        if (currentComboStep == 0)
            return;

        currentComboStep = 0;
        comboResetTimer = 0f;
        OnComboChanged?.Invoke(0, maxComboSteps);
    }

    public void AnimationHit()
    {

    }

    public void AnimationHitboxStart()
    {
        if (currentState != AttackState.Attacking || swordHitbox == null)
            return;

        bool facingLeft = spriteRenderer != null && spriteRenderer.flipX;
        bool isFinisher = currentComboStep >= maxComboSteps;

        swordHitbox.SetFacingDirection(facingLeft);
        swordHitbox.BeginAttack(
            isFinisher ? finisherBonusDamage : 0,
            isFinisher ? finisherKnockbackMultiplier : 1f,
            isFinisher
        );

        Vector3 vfxOrigin = transform.position + new Vector3(0f, 0.72f, 0f);
        NatureVfxFactory.SpawnAttackSlashParticles(vfxOrigin, facingLeft, currentComboStep);
    }

    public void AnimationHitboxEnd()
    {
        if (swordHitbox != null)
            swordHitbox.EndAttack();
    }
}
