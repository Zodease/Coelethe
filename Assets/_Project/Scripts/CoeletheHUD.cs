using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class CoeletheHUD : MonoBehaviour
{
    [Header("Character Label")]
    [SerializeField] private string activeCharacterName = "UMARIA";

    [Header("Theme Palette")]
    [SerializeField] private Color panelBgColor = new Color(0.07f, 0.09f, 0.08f, 0.78f);
    [SerializeField] private Color pauseScrimColor = new Color(0.03f, 0.04f, 0.04f, 0.72f);
    [SerializeField] private Color accentNatureColor = new Color(0.55f, 0.88f, 0.45f, 1f);
    [SerializeField] private Color accentFinisherColor = new Color(0.95f, 0.85f, 0.42f, 1f);
    [SerializeField] private Color buttonNormalColor = new Color(0.14f, 0.19f, 0.16f, 0.95f);
    [SerializeField] private Color buttonHighlightColor = new Color(0.24f, 0.36f, 0.26f, 1f);
    [SerializeField] private Color textPrimaryColor = new Color(0.93f, 0.94f, 0.90f, 1f);
    [SerializeField] private Color textMutedColor = new Color(0.70f, 0.75f, 0.70f, 0.92f);

    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;
    private PlayerAttack playerAttack;
    private UmariaSkillController skillController;

    private TextMeshProUGUI statusText;
    private TextMeshProUGUI skillText;
    private Image skillFillImage;
    private TextMeshProUGUI comboText;
    private CanvasGroup comboCanvasGroup;
    private GameObject controlsHintBar;
    private GameObject pauseMenuPanel;
    private GameObject resumeButtonObj;

    private int cachedHp;
    private int cachedMaxHp;
    private bool cachedWalkHeld;
    private float comboFadeTimer;
    private bool controlsVisible = true;

    private void Start()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        playerAttack = FindAnyObjectByType<PlayerAttack>();
        skillController = FindAnyObjectByType<UmariaSkillController>();

        BuildCanvasAndElements();

        if (playerHealth != null)
        {
            cachedHp = playerHealth.CurrentHealth;
            cachedMaxHp = playerHealth.MaxHealth;
            playerHealth.OnHealthChanged += HandleHealthChanged;
        }

        if (playerAttack != null)
            playerAttack.OnComboChanged += HandleComboChanged;

        if (skillController != null)
        {
            skillController.OnSkillCooldownChanged += HandleSkillCooldownChanged;
            HandleSkillCooldownChanged(skillController.CooldownRemaining, skillController.CooldownDuration);
        }

        CheckpointShrine.OnShrineActivated += HandleShrineActivated;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterPausePanel(pauseMenuPanel);
            GameManager.Instance.OnPauseStateChanged += HandlePauseStateChanged;
        }

        RefreshStatusText();
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandleHealthChanged;

        if (playerAttack != null)
            playerAttack.OnComboChanged -= HandleComboChanged;

        if (skillController != null)
            skillController.OnSkillCooldownChanged -= HandleSkillCooldownChanged;

        CheckpointShrine.OnShrineActivated -= HandleShrineActivated;

        if (GameManager.Instance != null)
            GameManager.Instance.OnPauseStateChanged -= HandlePauseStateChanged;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)
            || (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.hKey.wasPressedThisFrame))
        {
            ToggleControlsHints();
        }

        if (playerMovement != null && playerMovement.IsWalkHeld != cachedWalkHeld)
        {
            cachedWalkHeld = playerMovement.IsWalkHeld;
            RefreshStatusText();
        }

        if (comboCanvasGroup != null && comboCanvasGroup.alpha > 0f)
        {
            if (comboFadeTimer > 0f)
            {
                comboFadeTimer -= Time.unscaledDeltaTime;
            }
            else
            {
                comboCanvasGroup.alpha = Mathf.MoveTowards(
                    comboCanvasGroup.alpha,
                    0f,
                    Time.unscaledDeltaTime * 2.5f
                );
            }
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        cachedHp = current;
        cachedMaxHp = max;
        RefreshStatusText();
    }

    private void HandleShrineActivated(CheckpointShrine shrine)
    {
        if (comboText == null || comboCanvasGroup == null || shrine == null)
            return;

        comboText.text = $"{shrine.ShrineTitle}  •  CHECKPOINT";
        comboText.color = accentNatureColor;
        comboCanvasGroup.alpha = 1f;
        comboFadeTimer = 1.6f;
    }

    private void HandleComboChanged(int step, int maxSteps)
    {
        if (comboText == null || comboCanvasGroup == null)
            return;

        if (step <= 0)
        {
            comboFadeTimer = 0f;
            return;
        }

        bool isFinisher = step >= maxSteps;
        comboText.text = isFinisher
            ? $"COMBO x{step}  FINISHER"
            : $"COMBO x{step}";
        comboText.color = isFinisher ? accentFinisherColor : accentNatureColor;

        comboCanvasGroup.alpha = 1f;
        comboFadeTimer = isFinisher ? 0.9f : 0.65f;
    }

    private void HandleSkillCooldownChanged(float remaining, float total)
    {
        if (skillFillImage == null || skillText == null)
            return;

        float readiness = total > 0.001f ? Mathf.Clamp01(1f - remaining / total) : 1f;
        skillFillImage.fillAmount = readiness;

        if (remaining <= 0.01f)
        {
            skillFillImage.color = accentNatureColor;
            skillText.text = "[E / RMB]  NATURE ORB   •   READY";
            skillText.color = textPrimaryColor;
        }
        else
        {
            skillFillImage.color = new Color(0.28f, 0.48f, 0.32f, 0.85f);
            skillText.text = $"[E / RMB]  NATURE ORB   •   {remaining:0.0}s";
            skillText.color = textMutedColor;
        }
    }

    private void HandlePauseStateChanged(bool paused)
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(paused);

        if (paused && resumeButtonObj != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(resumeButtonObj);
    }

    public void ToggleControlsHints()
    {
        controlsVisible = !controlsVisible;
        if (controlsHintBar != null)
            controlsHintBar.SetActive(controlsVisible);
    }

    private void RefreshStatusText()
    {
        if (statusText == null)
            return;

        string stance = cachedWalkHeld ? "WALK" : "RUN";
        string hpPart = cachedMaxHp > 0 ? $"HP {cachedHp}/{cachedMaxHp}" : "HP --";
        statusText.text = $"{activeCharacterName}   |   {hpPart}   |   {stance}";
    }

    private void EnsureEventSystemExists()
    {
        if (EventSystem.current != null || FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<InputSystemUIInputModule>();
    }

    private void BuildCanvasAndElements()
    {
        EnsureEventSystemExists();

        GameObject canvasObj = new GameObject("Coelethe_HUD_Canvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        BuildTopLeftStatusStrip(canvasObj.transform);
        BuildTopRightPauseButton(canvasObj.transform);
        BuildControlsHintBar(canvasObj.transform);
        BuildPauseMenu(canvasObj.transform);
    }

    private void BuildTopRightPauseButton(Transform root)
    {
        GameObject btnObj = CreatePanel("TopRightPauseButton", root, panelBgColor);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-36f, -32f);
        rt.sizeDelta = new Vector2(176f, 40f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = panelBgColor;
        colors.highlightedColor = buttonHighlightColor;
        colors.selectedColor = buttonHighlightColor;
        colors.pressedColor = accentNatureColor;
        btn.colors = colors;
        btn.onClick.AddListener(() => GameManager.Instance?.TogglePause());

        TextMeshProUGUI label = CreateTMP("Label", btnObj.transform, "II   PAUSE  [P]", 17f, textPrimaryColor, TextAlignmentOptions.Center);
        label.fontStyle = FontStyles.Bold;
        RectTransform lrt = label.rectTransform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;
    }

    private void BuildTopLeftStatusStrip(Transform root)
    {

        GameObject strip = CreatePanel("CharacterStatusStrip", root, panelBgColor);
        RectTransform rt = strip.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(40f, -86f);
        rt.sizeDelta = new Vector2(390f, 38f);
        strip.GetComponent<Image>().raycastTarget = false;

        statusText = CreateTMP("StatusLabel", strip.transform, "", 20f, textPrimaryColor, TextAlignmentOptions.MidlineLeft);
        RectTransform textRt = statusText.rectTransform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = new Vector2(14f, 0f);
        textRt.offsetMax = new Vector2(-14f, 0f);

        GameObject skillStrip = CreatePanel("NatureOrbSkillStrip", root, panelBgColor);
        RectTransform skillRt = skillStrip.GetComponent<RectTransform>();
        skillRt.anchorMin = new Vector2(0f, 1f);
        skillRt.anchorMax = new Vector2(0f, 1f);
        skillRt.pivot = new Vector2(0f, 1f);
        skillRt.anchoredPosition = new Vector2(40f, -130f);
        skillRt.sizeDelta = new Vector2(390f, 34f);
        skillStrip.GetComponent<Image>().raycastTarget = false;

        GameObject fillObj = CreatePanel("SkillCooldownFill", skillStrip.transform, accentNatureColor);
        RectTransform fillRt = fillObj.GetComponent<RectTransform>();
        fillRt.anchorMin = new Vector2(0f, 0f);
        fillRt.anchorMax = new Vector2(1f, 0f);
        fillRt.pivot = new Vector2(0f, 0f);
        fillRt.anchoredPosition = Vector2.zero;
        fillRt.sizeDelta = new Vector2(0f, 4f);
        skillFillImage = fillObj.GetComponent<Image>();
        skillFillImage.type = Image.Type.Filled;
        skillFillImage.fillMethod = Image.FillMethod.Horizontal;
        skillFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        skillFillImage.fillAmount = 1f;
        skillFillImage.raycastTarget = false;

        skillText = CreateTMP(
            "SkillLabel",
            skillStrip.transform,
            "[E / RMB]  NATURE ORB   •   READY",
            17f,
            textPrimaryColor,
            TextAlignmentOptions.MidlineLeft
        );
        RectTransform skillTextRt = skillText.rectTransform;
        skillTextRt.anchorMin = Vector2.zero;
        skillTextRt.anchorMax = Vector2.one;
        skillTextRt.offsetMin = new Vector2(14f, 2f);
        skillTextRt.offsetMax = new Vector2(-14f, 0f);

        GameObject comboObj = new GameObject("ComboIndicator");
        comboObj.transform.SetParent(root, false);
        comboCanvasGroup = comboObj.AddComponent<CanvasGroup>();
        comboCanvasGroup.alpha = 0f;
        comboCanvasGroup.blocksRaycasts = false;

        comboText = comboObj.AddComponent<TextMeshProUGUI>();
        ApplyDefaultFont(comboText);
        comboText.fontSize = 24f;
        comboText.fontStyle = FontStyles.Bold;
        comboText.alignment = TextAlignmentOptions.MidlineLeft;
        comboText.color = accentNatureColor;
        comboText.raycastTarget = false;

        RectTransform comboRt = comboText.rectTransform;
        comboRt.anchorMin = new Vector2(0f, 1f);
        comboRt.anchorMax = new Vector2(0f, 1f);
        comboRt.pivot = new Vector2(0f, 1f);
        comboRt.anchoredPosition = new Vector2(44f, -172f);
        comboRt.sizeDelta = new Vector2(360f, 36f);
    }

    private void BuildControlsHintBar(Transform root)
    {
        controlsHintBar = CreatePanel("ControlsHintBar", root, panelBgColor);
        RectTransform rt = controlsHintBar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(28f, 24f);
        rt.sizeDelta = new Vector2(1140f, 38f);
        controlsHintBar.GetComponent<Image>().raycastTarget = false;

        TextMeshProUGUI hints = CreateTMP(
            "HintsLabel",
            controlsHintBar.transform,
            "A/D Move  |  Shift/C Walk  |  Space Jump  |  S+Space Drop  |  LMB Combo  |  E/RMB Nature Orb  |  P/Esc Pause  |  H Hide",
            16.5f,
            textMutedColor,
            TextAlignmentOptions.MidlineLeft
        );
        RectTransform textRt = hints.rectTransform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = new Vector2(16f, 0f);
        textRt.offsetMax = new Vector2(-16f, 0f);
    }

    private void BuildPauseMenu(Transform root)
    {
        pauseMenuPanel = CreatePanel("PauseMenuPanel", root, pauseScrimColor);
        RectTransform bgRt = pauseMenuPanel.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        pauseMenuPanel.GetComponent<Image>().raycastTarget = true;

        GameObject card = CreatePanel("PauseCard", pauseMenuPanel.transform, new Color(0.08f, 0.11f, 0.09f, 0.96f));
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.pivot = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(440f, 380f);

        TextMeshProUGUI title = CreateTMP("PauseTitle", card.transform, "PAUSED", 40f, accentNatureColor, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        RectTransform titleRt = title.rectTransform;
        titleRt.anchorMin = new Vector2(0f, 1f);
        titleRt.anchorMax = new Vector2(1f, 1f);
        titleRt.pivot = new Vector2(0.5f, 1f);
        titleRt.anchoredPosition = new Vector2(0f, -26f);
        titleRt.sizeDelta = new Vector2(0f, 54f);

        TextMeshProUGUI subtitle = CreateTMP("PauseSubtitle", card.transform, "COELETHE  —  PROTOTYPE", 16f, textMutedColor, TextAlignmentOptions.Center);
        RectTransform subRt = subtitle.rectTransform;
        subRt.anchorMin = new Vector2(0f, 1f);
        subRt.anchorMax = new Vector2(1f, 1f);
        subRt.pivot = new Vector2(0.5f, 1f);
        subRt.anchoredPosition = new Vector2(0f, -78f);
        subRt.sizeDelta = new Vector2(0f, 26f);

        resumeButtonObj = CreateMenuButton("ResumeButton", card.transform, "RESUME", -138f, () => GameManager.Instance?.ResumeGame());
        CreateMenuButton("RestartButton", card.transform, "RESTART STAGE  [R]", -210f, () => GameManager.Instance?.RestartLevel());
        CreateMenuButton("ToggleHintsButton", card.transform, "TOGGLE CONTROLS HUD  [H]", -282f, ToggleControlsHints);

        pauseMenuPanel.SetActive(false);
    }

    private GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        Image img = obj.AddComponent<Image>();
        img.color = color;
        return obj;
    }

    private TextMeshProUGUI CreateTMP(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        ApplyDefaultFont(tmp);
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.raycastTarget = false;
        return tmp;
    }

    private GameObject CreateMenuButton(string name, Transform parent, string label, float yOffset, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = CreatePanel(name, parent, buttonNormalColor);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, yOffset);
        rt.sizeDelta = new Vector2(320f, 54f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = buttonNormalColor;
        colors.highlightedColor = buttonHighlightColor;
        colors.selectedColor = buttonHighlightColor;
        colors.pressedColor = accentNatureColor;
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        TextMeshProUGUI tmp = CreateTMP("Label", btnObj.transform, label, 22f, textPrimaryColor, TextAlignmentOptions.Center);
        tmp.fontStyle = FontStyles.Bold;
        RectTransform lrt = tmp.rectTransform;
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;
        return btnObj;
    }

    private static void ApplyDefaultFont(TextMeshProUGUI tmp)
    {
        if (TMP_Settings.defaultFontAsset != null)
            tmp.font = TMP_Settings.defaultFontAsset;
    }
}
