using UnityEngine;

public class ChasmDeathZone : MonoBehaviour
{
    [SerializeField] private int pitfallDamage = 1;
    [SerializeField] private Vector3 fallbackRespawnPoint = new Vector3(-8.5f, 0.25f, 0f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            if (playerHealth.IsDead)
                return;

            playerHealth.TakeDamage(pitfallDamage, playerHealth.transform.position);

            if (!playerHealth.IsDead && playerHealth.CurrentHealth > 0)
            {
                Vector3 respawnPos = CheckpointShrine.GetRespawnPosition(fallbackRespawnPoint);
                PlayerMovement movement = playerHealth.GetComponent<PlayerMovement>();
                if (movement != null)
                    movement.TeleportTo(respawnPos);
                else
                    playerHealth.transform.position = respawnPos;

                NatureVfxFactory.SpawnProjectileExplosion(respawnPos + Vector3.up * 0.85f);
                CameraFollow.Instance?.SnapToTarget();
            }

            return;
        }

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(999);
        }
    }
}
