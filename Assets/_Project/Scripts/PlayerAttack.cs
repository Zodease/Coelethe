
using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private enum AttackState
    {
        Idle,
        Attacking,
        Cooldown
    }

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private SwordHitbox swordHitbox;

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

        if (swordHitbox == null)
            swordHitbox = GetComponentInChildren<SwordHitbox>();

        if (swordHitbox == null)
            Debug.LogError("PlayerAttack: SwordHitbox bulunamadý!", this);
    }

    private void Update()
    {
        if (currentState != AttackState.Idle)
            return;

        if (Input.GetMouseButtonDown(0))
            StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        currentState = AttackState.Attacking;

        if (animator != null)
        {
            animator.SetTrigger("Attack");

            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
                yield return null;

            while (animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")
                   && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;
        }
        else
        {
            yield return new WaitForSeconds(attackCooldown);
        }

        if (swordHitbox != null)
            swordHitbox.EndAttack();

        currentState = AttackState.Cooldown;
        yield return new WaitForSeconds(attackCooldown);

        currentState = AttackState.Idle;
    }

    public void AnimationHit()
    {
        // Eski dairesel saldýrý sistemi artýk kullanýlmýyor.
    }




    public void AnimationHitboxStart()
    {
        if (currentState != AttackState.Attacking || swordHitbox == null)
            return;

        bool facingLeft = spriteRenderer == null || !spriteRenderer.flipX;

        swordHitbox.SetFacingDirection(facingLeft);
        swordHitbox.BeginAttack();
    }




    public void AnimationHitboxEnd()
    {
        if (swordHitbox != null)
            swordHitbox.EndAttack();
    }
}
