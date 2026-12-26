using System;
using UnityEngine;

public class CheckpointShrine : MonoBehaviour
{
    public static event Action<CheckpointShrine> OnShrineActivated;
    public static CheckpointShrine ActiveShrine { get; private set; }

    [Header("Checkpoint Settings")]
    [SerializeField] private string shrineTitle = "EMERALD SHRINE";
    [SerializeField] private Vector2 respawnOffset = new Vector2(0f, 0.15f);
    [SerializeField] private int healOnFirstAttune = 1;

    [Header("Visual Feedback")]
    [SerializeField] private Color dormantTint = new Color(0.68f, 0.78f, 0.72f, 1f);
    [SerializeField] private Color attunedTint = Color.white;
    [SerializeField] private float pulseSpeed = 3.2f;

    public string ShrineTitle => shrineTitle;
    public Vector3 RespawnWorldPosition => transform.position + (Vector3)respawnOffset;
    public bool IsAttuned => isAttuned;

    private static Vector3 initialFallbackPosition;
    private static bool hasFallbackPosition;

    private SpriteRenderer[] renderers;
    private bool isAttuned;
    private bool hasGrantedHeal;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ActiveShrine = null;
        hasFallbackPosition = false;
    }

    public static void RegisterInitialPlayerOrigin(Vector3 startPos)
    {
        if (!hasFallbackPosition)
        {
            initialFallbackPosition = startPos;
            hasFallbackPosition = true;
        }
    }

    public static Vector3 GetRespawnPosition(Vector3 currentFallback)
    {
        if (ActiveShrine != null)
            return ActiveShrine.RespawnWorldPosition;

        return hasFallbackPosition ? initialFallbackPosition : currentFallback;
    }

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        ApplyTint(dormantTint);
    }

    private void Start()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
            RegisterInitialPlayerOrigin(player.transform.position);
    }

    private void Update()
    {
        if (!isAttuned || renderers == null)
            return;

        float glow = 0.92f + Mathf.Sin(Time.time * pulseSpeed) * 0.08f;
        Color c = ActiveShrine == this
            ? new Color(glow, 1f, glow, 1f)
            : new Color(0.82f, 0.92f, 0.85f, 1f);
        ApplyTint(c);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null)
            return;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null || playerHealth.IsDead)
            return;

        Attune(playerHealth);
    }

    public void Attune(PlayerHealth playerHealth)
    {
        bool newlyActive = ActiveShrine != this;
        isAttuned = true;
        ActiveShrine = this;
        ApplyTint(attunedTint);

        if (!hasGrantedHeal && healOnFirstAttune > 0 && playerHealth != null)
        {
            hasGrantedHeal = true;
            playerHealth.Heal(healOnFirstAttune);
        }

        if (newlyActive)
        {
            Vector3 burstPos = transform.position + new Vector3(0f, 1.25f, 0f);
            NatureVfxFactory.SpawnHitImpactSparks(burstPos, true);
            CameraFollow.Instance?.Shake(0.06f, 0.05f);
            OnShrineActivated?.Invoke(this);
        }
    }

    private void ApplyTint(Color c)
    {
        if (renderers == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].color = c;
        }
    }
}
