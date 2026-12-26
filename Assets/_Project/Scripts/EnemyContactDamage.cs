using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Contact Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageInterval = 1f;

    [Header("Anti-Wedging Separation")]
    [SerializeField] private float headSlideForceX = 4.2f;
    [SerializeField] private float headSlideForceY = 5.2f;

    private float nextDamageTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null)
            return;

        PlayerMovement movement = collision.gameObject.GetComponentInParent<PlayerMovement>();
        if (movement != null && collision.transform.position.y > transform.position.y + 0.30f)
        {
            float pushDir = collision.transform.position.x >= transform.position.x ? 1f : -1f;
            movement.ApplyKnockback(new Vector2(pushDir * headSlideForceX, headSlideForceY), 0.10f);
        }

        if (Time.time < nextDamageTime)
            return;

        playerHealth.TakeDamage(damage, transform.position);
        nextDamageTime = Time.time + damageInterval;
    }
}
