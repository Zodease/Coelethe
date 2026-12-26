using UnityEngine;

public class CameraZoneTrigger : MonoBehaviour
{
    [SerializeField] private float zoneOrthographicSize = 6.8f;
    [SerializeField] private Vector3 zoneCameraOffset = new Vector3(0f, 1.95f, -10f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other != null && other.GetComponentInParent<PlayerMovement>() != null)
        {
            CameraFollow.Instance?.SetZoneOverride(zoneOrthographicSize, zoneCameraOffset);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other != null && other.GetComponentInParent<PlayerMovement>() != null)
        {
            CameraFollow.Instance?.ClearZoneOverride();
        }
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null)
            return;

        Gizmos.color = new Color(0.45f, 0.85f, 1f, 0.35f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(box.offset, box.size);
    }
}
