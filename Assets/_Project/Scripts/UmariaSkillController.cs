using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class UmariaSkillController : MonoBehaviour
{
    [Header("Nature Orb Skill")]
    [SerializeField] private Sprite orbSprite;
    [SerializeField] private float cooldown = 1.5f;
    [SerializeField] private float projectileSpeed = 11.5f;
    [SerializeField] private int projectileDamage = 1;
    [SerializeField] private float projectileKnockback = 4.2f;
    [SerializeField] private float projectileLifetime = 2.2f;
    [SerializeField] private float slowMultiplier = 0.45f;
    [SerializeField] private float slowDuration = 2.5f;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0.88f, 1.38f);

    [Header("Cast Feedback")]
    [SerializeField] private float castShakeDuration = 0.06f;
    [SerializeField] private float castShakeMagnitude = 0.055f;

    public event Action<float, float> OnSkillCooldownChanged;

    public float CooldownDuration => cooldown;
    public float CooldownRemaining => cooldownTimer;
    public bool IsReady => cooldownTimer <= 0f;

    private PlayerMovement playerMovement;
    private SpriteRenderer visualRenderer;
    private Animator animator;
    private bool hasCastTrigger;
    private Color cachedOriginalTint = Color.white;
    private float cooldownTimer;
    private bool wasLeftTriggerPressed;
    private Coroutine castFlashCoroutine;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();

        Transform visual = transform.Find("Visual");
        if (visual != null)
        {
            visualRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (visualRenderer != null)
            cachedOriginalTint = visualRenderer.color;
    }

    private void Start()
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == "Cast" && p.type == AnimatorControllerParameterType.Trigger)
                {
                    hasCastTrigger = true;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
            return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
            OnSkillCooldownChanged?.Invoke(cooldownTimer, cooldown);
        }

        if (cooldownTimer <= 0f && ReadSkillPressedThisFrame())
        {
            CastNatureOrb();
        }
    }

    private bool ReadSkillPressedThisFrame()
    {
        if (Input.GetKeyDown(KeyCode.E)
            || Input.GetKeyDown(KeyCode.Q)
            || Input.GetMouseButtonDown(1))
        {
            return true;
        }

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.eKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame))
            return true;

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.wasPressedThisFrame)
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            if (pad.buttonEast.wasPressedThisFrame)
                return true;

            bool ltPressed = pad.leftTrigger.ReadValue() > 0.5f;
            bool ltJustPressed = ltPressed && !wasLeftTriggerPressed;
            wasLeftTriggerPressed = ltPressed;
            if (ltJustPressed)
                return true;
        }
        else
        {
            wasLeftTriggerPressed = false;
        }

        return false;
    }

    public void CastNatureOrb()
    {
        bool facingLeft = playerMovement != null
            ? playerMovement.IsFacingLeft
            : (visualRenderer != null && visualRenderer.flipX);

        float dirX = facingLeft ? -1f : 1f;
        Vector3 spawnPos = transform.position + new Vector3(spawnOffset.x * dirX, spawnOffset.y, 0f);

        int sortingLayerId = visualRenderer != null ? visualRenderer.sortingLayerID : 0;
        int sortingOrder = visualRenderer != null ? visualRenderer.sortingOrder + 2 : 12;

        UmariaNatureProjectile.Spawn(
            spawnPos,
            dirX,
            projectileSpeed,
            projectileDamage,
            projectileKnockback,
            slowMultiplier,
            slowDuration,
            projectileLifetime,
            orbSprite,
            transform,
            sortingLayerId,
            sortingOrder
        );

        NatureVfxFactory.SpawnNatureCastBurst(spawnPos, facingLeft);
        CameraFollow.Instance?.Shake(castShakeDuration, castShakeMagnitude);

        if (animator != null && hasCastTrigger)
        {
            animator.ResetTrigger("Cast");
            animator.SetTrigger("Cast");
        }

        if (visualRenderer != null)
        {
            if (castFlashCoroutine != null)
                StopCoroutine(castFlashCoroutine);
            castFlashCoroutine = StartCoroutine(CastGlowRoutine());
        }

        cooldownTimer = cooldown;
        OnSkillCooldownChanged?.Invoke(cooldownTimer, cooldown);
    }

    private IEnumerator CastGlowRoutine()
    {
        visualRenderer.color = new Color(0.84f, 1f, 0.84f, 1f);
        yield return new WaitForSeconds(0.09f);
        if (visualRenderer != null)
            visualRenderer.color = cachedOriginalTint;
        castFlashCoroutine = null;
    }
}
