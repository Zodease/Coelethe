using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    private static HitStop instance;
    private Coroutine activeRoutine;

    public static void Trigger(float duration)
    {
        if (duration <= 0f)
            return;

        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        EnsureInstance();
        instance.StartHitStop(duration);
    }

    private static void EnsureInstance()
    {
        if (instance != null)
            return;

        instance = FindAnyObjectByType<HitStop>();
        if (instance != null)
            return;

        GameObject host = GameManager.Instance != null
            ? GameManager.Instance.gameObject
            : new GameObject("HitStop");

        instance = host.AddComponent<HitStop>();
    }

    private void StartHitStop(float duration)
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);

        if (GameManager.Instance == null || !GameManager.Instance.IsPaused)
            Time.timeScale = 1f;

        activeRoutine = null;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}
