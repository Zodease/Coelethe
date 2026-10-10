using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    private enum AttackState
    {
        Idle,
        Attacking,
        Cooldown
    }

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private bool hasHitThisAttack;

    [Header("Target Detection")]
    [SerializeField] private LayerMask enemyLayer;

    private AttackState currentState = AttackState.Idle;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Awake()
    {
        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();
        }

        if (spriteRenderer == null)
            Debug.LogError("PlayerAttack: Visual üzerinde SpriteRenderer bulunamadý!", this);
    }

    private void Update()
    {
        if (currentState != AttackState.Idle)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(AttackRoutine());
        }
    }

    public void AnimationHit()
    {
        Debug.Log("PlayerAttack AnimationHit'e ulaþtý!");

        if (currentState != AttackState.Attacking)
        {
            Debug.LogWarning("Saldýrý durumu Attacking deðil: " + currentState);
            return;
        }

        if (hasHitThisAttack)
        {
            Debug.Log("Bu saldýrýda hasar zaten verildi.");
            return;
        }

        hasHitThisAttack = true;
        DealDamage();
    }

    private IEnumerator AttackRoutine()
    {
        currentState = AttackState.Attacking;
        hasHitThisAttack = false;

        if (animator != null)
        {
            animator.SetTrigger("Attack");

            // Animator'ýn Attack durumuna geçmesini bekle.
            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                yield return null;
            }

            // Attack animasyonunun bitmesini bekle.
            while (animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")
                   && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(attackCooldown);
        }

        yield return new WaitForSeconds(attackCooldown);

        currentState = AttackState.Idle;
    }

    private void DealDamage()
    {
        Debug.Log("DealDamage metoduna girildi!");
        float direction = spriteRenderer != null && spriteRenderer.flipX
            ? 1f
            : -1f;

        Vector2 attackPosition =
            (Vector2)transform.position +
            Vector2.right * direction * attackRange * 0.5f;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPosition,
            attackRange * 0.5f,
            enemyLayer
        );
        Debug.Log("Saldýrý alanýnda bulunan collider sayýsý: " + hits.Length);

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            Debug.Log("Bulunan nesne: " + hit.name);
            if (enemy != null && damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float direction = sr != null && sr.flipX ? 1f : -1f;

        Vector2 attackPosition =
            (Vector2)transform.position +
            Vector2.right * direction * attackRange * 0.5f;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPosition,
            attackRange * 0.5f
        );
    }
}
