
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private Image healthBarFill;

    [Header("Hit Feedback")]
    [SerializeField] private float hitFlashDuration = 0.1f;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 0.8f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Health Bar Animation")]
    [SerializeField] private float healthBarSmoothSpeed = 8f;

    private Coroutine healthBarCoroutine;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Color originalColor;
    private Coroutine feedbackCoroutine;

    private bool isDead;
    private bool isInvulnerable;

    private void Awake()
    {
        currentHealth = maxHealth;

        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvulnerable || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log($"Player HP: {currentHealth}/{maxHealth}");

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // Hasar animasyonu
        if (animator != null)
        {
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Hurt");
        }

        // Baðýþýklýðý hemen baþlat.
        isInvulnerable = true;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(InvulnerabilityEffect());
    }

    private IEnumerator InvulnerabilityEffect()
    {
        float elapsed = 0f;

        // Ýlk anda kýrmýzý hasar efekti
        if (spriteRenderer != null)
            spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(hitFlashDuration);
        elapsed += hitFlashDuration;

        // Baðýþýklýk süresince yanýp sönme
        while (elapsed < invulnerabilityDuration)
        {
            if (spriteRenderer != null)
            {
                Color color = originalColor;
                color.a = 0.25f;
                spriteRenderer.color = color;
            }

            float waitTime = Mathf.Min(
                blinkInterval,
                invulnerabilityDuration - elapsed
            );

            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;

            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;

            waitTime = Mathf.Min(
                blinkInterval,
                invulnerabilityDuration - elapsed
            );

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

        Debug.Log("Hasar baðýþýklýðý sona erdi.");
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null || maxHealth <= 0)
            return;

        float targetFill = (float)currentHealth / maxHealth;

        if (healthBarCoroutine != null)
            StopCoroutine(healthBarCoroutine);

        healthBarCoroutine = StartCoroutine(
            SmoothHealthBar(targetFill)
        );
    }

    private IEnumerator SmoothHealthBar(float targetFill)
    {
        while (Mathf.Abs(healthBarFill.fillAmount - targetFill) > 0.001f)
        {
            healthBarFill.fillAmount = Mathf.Lerp(
                healthBarFill.fillAmount,
                targetFill,
                Time.deltaTime * healthBarSmoothSpeed
            );

            yield return null;
        }

        healthBarFill.fillAmount = targetFill;
        healthBarCoroutine = null;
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

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
            movement.enabled = false;

        PlayerAttack attack = GetComponent<PlayerAttack>();
        if (attack != null)
            attack.enabled = false;

        if (animator != null)
        {
            animator.ResetTrigger("Hurt");
            animator.ResetTrigger("Recover");
            animator.SetTrigger("Death");
        }

        GameManager.Instance?.GameOver();
    }
}
