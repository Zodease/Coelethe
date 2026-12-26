using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [Header("Combat Values")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float baseKnockback = 5.5f;

    [Header("Hitbox Alignment (Local Space on Visual)")]
    [SerializeField] private bool autoFixLegacyBanditOffset = true;
    [SerializeField] private Vector2 correctedLocalPosition = new Vector2(0.36f, -0.04f);
    [SerializeField] private Vector2 correctedBoxSize = new Vector2(0.75f, 0.72f);

    [Header("Impact Juice")]
    [SerializeField] private float hitStopDuration = 0.04f;
    [SerializeField] private float finisherHitStopDuration = 0.065f;
    [SerializeField] private float screenShakeDuration = 0.09f;
    [SerializeField] private float screenShakeMagnitude = 0.11f;

    private Collider2D hitbox;
    private readonly HashSet<EnemyHealth> hitEnemies = new();
    private readonly Collider2D[] overlapBuffer = new Collider2D[16];

    private Vector3 initialLocalPosition;
    private float initialColliderOffsetX;
    private float absEffectiveCenterX;

    private int activeBonusDamage;
    private float activeKnockbackMultiplier = 1f;
    private bool activeIsFinisher;

    private void Awake()
    {
        hitbox = GetComponent<Collider2D>();

        if (autoFixLegacyBanditOffset && hitbox is BoxCollider2D box)
        {
            if (transform.localPosition.y > 0.25f || box.offset.y > 0.25f)
            {
                transform.localPosition = new Vector3(correctedLocalPosition.x, correctedLocalPosition.y, 0f);
                box.offset = Vector2.zero;
                box.size = correctedBoxSize;
                box.isTrigger = true;
            }
        }

        initialLocalPosition = transform.localPosition;
        initialColliderOffsetX = hitbox != null ? hitbox.offset.x : 0f;
        absEffectiveCenterX = Mathf.Max(0.28f, Mathf.Abs(initialLocalPosition.x + initialColliderOffsetX));

        if (hitbox != null)
            hitbox.enabled = false;
    }

    public void BeginAttack()
    {
        BeginAttack(0, 1f, false);
    }

    public void BeginAttack(int bonusDamage, float knockbackMultiplier, bool isFinisher)
    {
        hitEnemies.Clear();
        activeBonusDamage = Mathf.Max(0, bonusDamage);
        activeKnockbackMultiplier = Mathf.Max(0.1f, knockbackMultiplier);
        activeIsFinisher = isFinisher;

        if (hitbox != null)
        {
            hitbox.enabled = true;
            Physics2D.SyncTransforms();
            CheckImmediateOverlaps();
        }
    }

    public void EndAttack()
    {
        if (hitbox != null)
            hitbox.enabled = false;
    }

    public void SetFacingDirection(bool facingLeft)
    {
        Vector3 pos = initialLocalPosition;
        float desiredCenterX = facingLeft ? -absEffectiveCenterX : absEffectiveCenterX;
        pos.x = desiredCenterX - initialColliderOffsetX;
        transform.localPosition = pos;
    }

    private void CheckImmediateOverlaps()
    {
        if (hitbox == null)
            return;

        ContactFilter2D filter = new ContactFilter2D
        {
            useTriggers = true,
            useLayerMask = false
        };

        int count = hitbox.Overlap(filter, overlapBuffer);
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i] != null)
                TryDamageCollider(overlapBuffer[i]);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamageCollider(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamageCollider(other);
    }

    private void TryDamageCollider(Collider2D other)
    {
        if (hitbox == null || !hitbox.enabled)
            return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null && hitEnemies.Add(enemy))
        {
            Vector2 attackerOrigin = transform.root != null
                ? (Vector2)transform.root.position
                : (Vector2)transform.position;

            enemy.TakeDamage(
                damage + activeBonusDamage,
                attackerOrigin,
                baseKnockback * activeKnockbackMultiplier
            );

            NatureVfxFactory.SpawnHitImpactSparks(
                enemy.transform.position + new Vector3(0f, 0.28f, 0f),
                activeIsFinisher
            );

            HitStop.Trigger(activeIsFinisher ? finisherHitStopDuration : hitStopDuration);
            CameraFollow.Instance?.Shake(
                activeIsFinisher ? screenShakeDuration * 1.35f : screenShakeDuration,
                activeIsFinisher ? screenShakeMagnitude * 1.45f : screenShakeMagnitude
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null)
            return;

        Gizmos.color = (hitbox != null && hitbox.enabled) ? Color.red : Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(box.offset, box.size);
    }
}
