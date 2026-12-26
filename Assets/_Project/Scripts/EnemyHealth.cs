using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private Image healthBarFill;

    [Header("Hit Feedback")]
    [SerializeField] private float hitFlashDuration = 0.1f;
    [SerializeField] private Color untintedHitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float defaultKnockbackUp = 3.2f;
    [SerializeField] private float knockbackStunDuration = 0.18f;

    public event Action<int, int> OnDamaged;
    public event Action OnDied;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private EnemyAI enemyAI;
    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyAI = GetComponent<EnemyAI>();
        originalScale = transform.localScale;

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, transform.position, 0f);
    }

    public void TakeDamage(int damage, Vector2 attackerPosition, float knockbackForce)
    {
        if (currentHealth <= 0 || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"{gameObject.name} HP: {currentHealth}/{maxHealth}");

        UpdateHealthBar();
        OnDamaged?.Invoke(currentHealth, maxHealth);

        if (currentHealth > 0)
        {
            if (enemyAI != null && knockbackForce > 0f)
            {
                float dirX = transform.position.x >= attackerPosition.x ? 1f : -1f;
                enemyAI.ApplyKnockback(
                    new Vector2(dirX * knockbackForce, defaultKnockbackUp),
                    knockbackStunDuration
                );
            }

            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(HitFlash());
        }
        else
        {
            Die();
        }
    }

    private IEnumerator HitFlash()
    {
        if (spriteRenderer == null)
            yield break;

        bool isUntinted = Mathf.Approximately(originalColor.r, 1f)
            && Mathf.Approximately(originalColor.g, 1f)
            && Mathf.Approximately(originalColor.b, 1f);

        spriteRenderer.color = isUntinted ? untintedHitFlashColor : Color.white;
        transform.localScale = new Vector3(originalScale.x * 1.18f, originalScale.y * 0.82f, originalScale.z);

        yield return new WaitForSeconds(hitFlashDuration);

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        transform.localScale = originalScale;
        flashCoroutine = null;
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill != null && maxHealth > 0)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} defeated!");
        OnDied?.Invoke();
        Destroy(gameObject);
    }
}
