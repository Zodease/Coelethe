using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }

    public event Action<bool> OnPauseStateChanged;
    public event Action OnGameOverTriggered;

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private bool autoCreatePrototypeHUD = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        IsPaused = false;
        IsGameOver = false;
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (autoCreatePrototypeHUD && FindAnyObjectByType<CoeletheHUD>() == null)
            gameObject.AddComponent<CoeletheHUD>();
    }

    public void RegisterPausePanel(GameObject panel)
    {
        if (pausePanel == null)
        {
            pausePanel = panel;
            if (pausePanel != null)
                pausePanel.SetActive(IsPaused);
        }
    }

    public void PauseGame()
    {
        if (IsGameOver || IsPaused)
            return;

        IsPaused = true;
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        OnPauseStateChanged?.Invoke(true);
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        OnPauseStateChanged?.Invoke(false);
    }

    public void TogglePause()
    {
        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void GameOver()
    {
        if (IsGameOver)
            return;

        if (IsPaused)
            ResumeGame();

        IsGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER!");
        OnGameOverTriggered?.Invoke();
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Gamepad pad = Gamepad.current;

        if (IsGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R)
                || (kb != null && kb.rKey.wasPressedThisFrame)
                || (pad != null && pad.buttonSouth.wasPressedThisFrame))
            {
                RestartLevel();
            }

            return;
        }

        if (IsPaused)
        {
            if (Input.GetKeyDown(KeyCode.R) || (kb != null && kb.rKey.wasPressedThisFrame))
            {
                RestartLevel();
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape)
            || Input.GetKeyDown(KeyCode.P)
            || Input.GetKeyDown(KeyCode.Tab)
            || (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame))
            || (pad != null && (pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame)))
        {
            TogglePause();
        }
    }

    public void RestartLevel()
    {
        IsPaused = false;
        IsGameOver = false;
        Time.timeScale = 1f;

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex >= 0)
            SceneManager.LoadScene(activeScene.buildIndex);
        else
            SceneManager.LoadScene(activeScene.name);
    }
}
