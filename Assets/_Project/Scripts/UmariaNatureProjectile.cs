using UnityEngine;

public class UmariaNatureProjectile : MonoBehaviour
{
    private Transform ownerRoot;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private ParticleSystem trailParticles;

    private Vector2 velocity;
    private int damage;
    private float knockbackForce;
    private float slowMultiplier;
    private float slowDuration;
    private float lifeTimer;
    private float baseScale = 1f;
    private bool hasDetonated;

    public static UmariaNatureProjectile Spawn(
        Vector3 position,
        float directionX,
        float speed,
        int damage,
        float knockbackForce,
        float slowMultiplier,
        float slowDuration,
        float lifetime,
        Sprite orbSprite,
        Transform owner,
        int sortingLayerId,
        int sortingOrder)
    {
        GameObject obj = new GameObject("Umaria_NatureOrb");
        obj.transform.position = position;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = orbSprite != null ? orbSprite : NatureVfxFactory.GetOrbFallbackSprite();
        sr.sortingLayerID = sortingLayerId;
        sr.sortingOrder = sortingOrder;

        Rigidbody2D body = obj.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.24f;

        UmariaNatureProjectile proj = obj.AddComponent<UmariaNatureProjectile>();
        proj.Initialize(
            owner,
            body,
            sr,
            new Vector2(Mathf.Sign(directionX) * speed, 0f),
            damage,
            knockbackForce,
            slowMultiplier,
            slowDuration,
            lifetime
        );

        return proj;
    }

    private void Initialize(
        Transform owner,
        Rigidbody2D body,
        SpriteRenderer sr,
        Vector2 initialVelocity,
        int dmg,
        float knockback,
        float slowMult,
        float slowDur,
        float lifetime)
    {
        ownerRoot = owner;
        rb = body;
        spriteRenderer = sr;
        velocity = initialVelocity;
        damage = dmg;
        knockbackForce = knockback;
        slowMultiplier = slowMult;
        slowDuration = slowDur;
        lifeTimer = lifetime;

        if (sr != null && sr.sprite != null)
        {
            float spriteWidth = sr.sprite.bounds.size.x;
            if (spriteWidth > 0.001f)
                baseScale = Mathf.Clamp(0.54f / spriteWidth, 0.7f, 2.5f);
        }

        transform.localScale = Vector3.one * baseScale;
        trailParticles = NatureVfxFactory.CreateProjectileTrail(transform);
    }

    private void FixedUpdate()
    {
        if (hasDetonated || rb == null)
            return;

        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
    }

    private void Update()
    {
        if (hasDetonated)
            return;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Detonate();
            return;
        }

        float pulse = 1f + Mathf.Sin(Time.time * 22f) * 0.10f;
        transform.localScale = Vector3.one * (baseScale * pulse);
        transform.Rotate(0f, 0f, -velocity.x * 26f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasDetonated || other == null)
            return;

        if (ownerRoot != null && (other.transform == ownerRoot || other.transform.IsChildOf(ownerRoot)))
            return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage, transform.position, knockbackForce);

            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            if (ai != null)
                ai.ApplySlow(slowMultiplier, slowDuration);

            HitStop.Trigger(0.03f);
            CameraFollow.Instance?.Shake(0.08f, 0.09f);
            Detonate();
            return;
        }

        if (other.isTrigger)
            return;

        Detonate();
    }

    private void Detonate()
    {
        if (hasDetonated)
            return;

        hasDetonated = true;
        NatureVfxFactory.SpawnProjectileExplosion(transform.position);

        if (trailParticles != null)
        {
            trailParticles.transform.SetParent(null, true);
            trailParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        Destroy(gameObject);
    }
}
