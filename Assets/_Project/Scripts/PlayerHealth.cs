using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image delayedHealthBarFill;

    [Header("Hit Feedback")]
    [SerializeField] private float hitFlashDuration = 0.1f;
    [SerializeField] private float knockbackForceX = 5.5f;
    [SerializeField] private float knockbackForceY = 4.5f;
    [SerializeField] private float hurtHitStopDuration = 0.045f;
    [SerializeField] private float hurtShakeDuration = 0.15f;
    [SerializeField] private float hurtShakeMagnitude = 0.18f;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 0.8f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Health Bar Animation")]
    [SerializeField] private float healthBarSmoothSpeed = 12f;
    [SerializeField] private float delayedBarWaitTime = 0.30f;
    [SerializeField] private float delayedBarCatchSpeed = 1.8f;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerDied;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private int currentHealth;
    private bool isDead;
    private bool isInvulnerable;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerMovement playerMovement;
    private Color originalColor;

    private Coroutine feedbackCoroutine;
    private Coroutine healthBarCoroutine;
    private Coroutine delayedBarCoroutine;

    private bool hasHurtTrigger;
    private bool hasRecoverTrigger;
    private bool hasDeathTrigger;

    private void Awake()
    {
        currentHealth = maxHealth;
        playerMovement = GetComponent<PlayerMovement>();

        Transform visual = transform.Find("Visual");
        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        AutoBindDelayedHealthBar();
        CacheAnimatorParameters();
        UpdateHealthBar(instant: true);
    }

    private void AutoBindDelayedHealthBar()
    {
        if (delayedHealthBarFill == null && healthBarFill != null && healthBarFill.transform.parent != null)
        {
            Transform sibling = healthBarFill.transform.parent.Find("dealtdmg_hp");
            if (sibling != null)
                delayedHealthBarFill = sibling.GetComponent<Image>();
        }

        if (delayedHealthBarFill != null)
        {
            delayedHealthBarFill.type = Image.Type.Filled;
            delayedHealthBarFill.fillMethod = Image.FillMethod.Horizontal;
            delayedHealthBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            delayedHealthBarFill.fillAmount = 1f;
        }
    }

    private void CacheAnimatorParameters()
    {
        hasHurtTrigger = HasTrigger("Hurt");
        hasRecoverTrigger = HasTrigger("Recover");
        hasDeathTrigger = HasTrigger("Death");
    }

    private bool HasTrigger(string triggerName)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == triggerName && param.type == AnimatorControllerParameterType.Trigger)
                return true;
        }

        return false;
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, transform.position);
    }

    public void TakeDamage(int damage, Vector2 sourcePosition)
    {
        if (isDead || isInvulnerable || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"Player HP: {currentHealth}/{maxHealth}");

        UpdateHealthBar(instant: false);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        HitStop.Trigger(hurtHitStopDuration);
        CameraFollow.Instance?.Shake(hurtShakeDuration, hurtShakeMagnitude);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (playerMovement != null)
        {
            float dirX = transform.position.x >= sourcePosition.x ? 1f : -1f;
            playerMovement.ApplyKnockback(new Vector2(dirX * knockbackForceX, knockbackForceY), 0.16f);
        }

        if (animator != null && hasHurtTrigger)
        {
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Hurt");
        }

        isInvulnerable = true;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(InvulnerabilityEffect());
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        int previous = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        if (currentHealth != previous)
        {
            UpdateHealthBar(instant: false);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    private IEnumerator InvulnerabilityEffect()
    {
        float elapsed = 0f;

        if (spriteRenderer != null)
            spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(hitFlashDuration);
        elapsed += hitFlashDuration;

        while (elapsed < invulnerabilityDuration)
        {
            if (spriteRenderer != null)
            {
                Color color = originalColor;
                color.a = 0.25f;
                spriteRenderer.color = color;
            }

            float waitTime = Mathf.Min(blinkInterval, invulnerabilityDuration - elapsed);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;

            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;

            waitTime = Mathf.Min(blinkInterval, invulnerabilityDuration - elapsed);
            if (waitTime > 0f)
            {
                yield return new WaitForSeconds(waitTime);
                elapsed += waitTime;
            }
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        isInvulnerable = false;
        feedbackCoroutine = null;
    }

    private void UpdateHealthBar(bool instant)
    {
        if (maxHealth <= 0)
            return;

        float targetFill = (float)currentHealth / maxHealth;

        if (healthBarFill != null)
        {
            if (healthBarCoroutine != null)
                StopCoroutine(healthBarCoroutine);

            if (instant)
                healthBarFill.fillAmount = targetFill;
            else
                healthBarCoroutine = StartCoroutine(SmoothHealthBar(targetFill));
        }

        if (delayedHealthBarFill != null)
        {
            if (delayedBarCoroutine != null)
                StopCoroutine(delayedBarCoroutine);

            if (instant || delayedHealthBarFill.fillAmount < targetFill)
                delayedHealthBarFill.fillAmount = targetFill;
            else
                delayedBarCoroutine = StartCoroutine(DelayedCatchupBar(targetFill));
        }
    }

    private IEnumerator SmoothHealthBar(float targetFill)
    {
        while (Mathf.Abs(healthBarFill.fillAmount - targetFill) > 0.001f)
        {
            healthBarFill.fillAmount = Mathf.Lerp(
                healthBarFill.fillAmount,
                targetFill,
                Time.unscaledDeltaTime * healthBarSmoothSpeed
            );

            yield return null;
        }

        healthBarFill.fillAmount = targetFill;
        healthBarCoroutine = null;
    }

    private IEnumerator DelayedCatchupBar(float targetFill)
    {
        yield return new WaitForSecondsRealtime(delayedBarWaitTime);

        while (delayedHealthBarFill.fillAmount > targetFill + 0.001f)
        {
            delayedHealthBarFill.fillAmount = Mathf.MoveTowards(
                delayedHealthBarFill.fillAmount,
                targetFill,
                delayedBarCatchSpeed * Time.unscaledDeltaTime
            );
            yield return null;
        }

        delayedHealthBarFill.fillAmount = targetFill;
        delayedBarCoroutine = null;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isInvulnerable = false;

        Debug.Log("Player defeated!");

        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
            feedbackCoroutine = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (playerMovement != null)
            playerMovement.enabled = false;

        PlayerAttack attack = GetComponent<PlayerAttack>();
        if (attack != null)
            attack.enabled = false;

        if (animator != null)
        {
            if (hasHurtTrigger) animator.ResetTrigger("Hurt");
            if (hasRecoverTrigger) animator.ResetTrigger("Recover");
            if (hasDeathTrigger) animator.SetTrigger("Death");
        }

        OnPlayerDied?.Invoke();
        GameManager.Instance?.GameOver();
    }
}
