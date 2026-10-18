
using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private Collider2D hitbox;
    private readonly HashSet<EnemyHealth> hitEnemies = new();

    private Vector3 leftFacingPosition;
    private bool facingInitialized;

    private void Awake()
    {
        hitbox = GetComponent<Collider2D>();

        // Inspector'da ayarladýðýn baþlangýç konumunu sakla.
        leftFacingPosition = transform.localPosition;
        facingInitialized = true;

        hitbox.enabled = false;
    }

    public void BeginAttack()
    {
        hitEnemies.Clear();
        hitbox.enabled = true;
    }

    public void EndAttack()
    {
        hitbox.enabled = false;
    }

    public void SetFacingDirection(bool facingLeft)
    {
        Vector3 pos = leftFacingPosition;

        if (facingLeft)
        {
            pos.x = -Mathf.Abs(leftFacingPosition.x);
        }
        else
        {
            pos.x = Mathf.Abs(leftFacingPosition.x) - 0.7f;
        }

        transform.localPosition = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null && hitEnemies.Add(enemy))
            enemy.TakeDamage(damage);
    }
}
