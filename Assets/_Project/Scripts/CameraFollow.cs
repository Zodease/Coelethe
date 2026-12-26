using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private float smoothSpeed = 6f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.45f, -10f);
    [SerializeField] private float zoomSmoothSpeed = 3.2f;

    [Header("Look-Ahead")]
    [SerializeField] private float lookAheadDistance = 1.0f;
    [SerializeField] private float lookAheadSmooth = 4f;

    private Camera cam;
    private PlayerMovement playerMovement;
    private float defaultOrthoSize = 5.8f;
    private Vector3 defaultOffset;

    private bool hasZoneOverride;
    private float zoneOrthoSize;
    private Vector3 zoneOffset;

    private float currentLookAheadX;
    private float shakeRemaining;
    private float shakeDuration;
    private float shakeMagnitude;
    private Vector3 basePosition;

    private void Awake()
    {
        if (Instance == null || Instance == this)
            Instance = this;

        cam = GetComponent<Camera>();
        if (cam != null)
            defaultOrthoSize = cam.orthographicSize;

        defaultOffset = offset;
        basePosition = transform.position;

        if (target != null)
            playerMovement = target.GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        if (target == null)
        {
            PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
            if (pm != null)
            {
                target = pm.transform;
                playerMovement = pm;
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetZoneOverride(float targetOrthoSize, Vector3 targetOffset)
    {
        hasZoneOverride = true;
        zoneOrthoSize = Mathf.Max(2.5f, targetOrthoSize);
        zoneOffset = new Vector3(targetOffset.x, targetOffset.y, defaultOffset.z);
    }

    public void ClearZoneOverride()
    {
        hasZoneOverride = false;
    }

    public void SnapToTarget()
    {
        if (target == null)
            return;

        Vector3 activeOffset = hasZoneOverride ? zoneOffset : defaultOffset;
        basePosition = target.position + activeOffset;
        transform.position = basePosition;
    }

    public void Shake(float duration, float magnitude)
    {
        if (duration <= 0f || magnitude <= 0f)
            return;

        if (magnitude >= shakeMagnitude || shakeRemaining <= 0f)
        {
            shakeDuration = duration;
            shakeRemaining = duration;
            shakeMagnitude = magnitude;
        }
    }

    private void LateUpdate()
    {
        Vector3 activeOffset = hasZoneOverride ? zoneOffset : defaultOffset;

        if (cam != null && cam.orthographic)
        {
            float desiredSize = hasZoneOverride ? zoneOrthoSize : defaultOrthoSize;
            float zoomLerp = 1f - Mathf.Exp(-zoomSmoothSpeed * Time.deltaTime);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, desiredSize, zoomLerp);
        }

        if (target != null)
        {
            float targetLookAhead = 0f;
            if (playerMovement != null)
                targetLookAhead = playerMovement.IsFacingLeft ? -lookAheadDistance : lookAheadDistance;

            float lookLerp = 1f - Mathf.Exp(-lookAheadSmooth * Time.deltaTime);
            currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetLookAhead, lookLerp);

            Vector3 desiredPosition = target.position + activeOffset + new Vector3(currentLookAheadX, 0f, 0f);
            float posLerp = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
            basePosition = Vector3.Lerp(basePosition, desiredPosition, posLerp);
        }

        Vector3 shakeOffset = Vector3.zero;
        if (shakeRemaining > 0f)
        {
            shakeRemaining = Mathf.Max(0f, shakeRemaining - Time.unscaledDeltaTime);
            float damper = shakeDuration > 0f ? (shakeRemaining / shakeDuration) : 0f;
            Vector2 rnd = Random.insideUnitCircle * (shakeMagnitude * damper);
            shakeOffset = new Vector3(rnd.x, rnd.y, 0f);
        }

        transform.position = basePosition + shakeOffset;
    }
}
