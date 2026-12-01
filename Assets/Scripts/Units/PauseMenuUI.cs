using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuUI : MonoBehaviour
{
    [Header("Налаштування")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private TMP_FontAsset font;

    private BattleManager battleManager;

    private GameObject pausePanel;
    private GameObject settingsPanel;

    private bool isPaused = false;

    private Color gold = new Color32(231, 196, 121, 255);
    private Color red = new Color32(118, 44, 39, 255);
    private Color dark = new Color32(51, 37, 30, 255);

    void Start()
    {
        battleManager =
            FindAnyObjectByType<BattleManager>();

        CreateInterface();

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

        AudioListener.volume =
            PlayerPrefs.GetFloat("MasterVolume", 1f);
    }

    void Update()
    {
        if (battleManager != null &&
            battleManager.IsGameEnded())
        {
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsPanel.activeSelf)
            {
                CloseSettings();
                return;
            }

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (battleManager != null &&
            battleManager.IsGameEnded())
        {
            return;
        }

        isPaused = true;

        Time.timeScale = 0f;

        pausePanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    private void CreateInterface()
    {
        GameObject canvasObject = new GameObject(
            "PauseCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas =
            canvasObject.GetComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;

        // Панель паузи
        pausePanel = CreateImage(
            "PausePanel",
            root,
            Hex("#000000BB"),
            Vector2.zero,
            Vector2.zero
        );

        Stretch(pausePanel);

        pausePanel.GetComponent<Image>().raycastTarget = true;

        Transform content = CreateWindow(
            pausePanel.transform,
            new Vector2(650, 780)
        );

        CreateText(
            "Title",
            content,
            "GAME PAUSED",
            55,
            gold,
            new Vector2(600, 90),
            new Vector2(0, 280)
        );

        CreateText(
            "Subtitle",
            content,
            "THE BATTLE AWAITS",
            23,
            Hex("#C7B39B"),
            new Vector2(550, 40),
            new Vector2(0, 215)
        );

        CreateImage(
            "Divider",
            content,
            gold,
            new Vector2(500, 3),
            new Vector2(0, 170)
        );

        CreateButton(
            "RESUME",
            content,
            new Vector2(480, 85),
            new Vector2(0, 95),
            red
        ).onClick.AddListener(ResumeGame);

        CreateButton(
            "RESTART",
            content,
            new Vector2(480, 85),
            new Vector2(0, -10),
            dark
        ).onClick.AddListener(RestartGame);

        CreateButton(
            "SETTINGS",
            content,
            new Vector2(480, 85),
            new Vector2(0, -115),
            dark
        ).onClick.AddListener(OpenSettings);

        CreateButton(
            "MAIN MENU",
            content,
            new Vector2(480, 85),
            new Vector2(0, -220),
            dark
        ).onClick.AddListener(ReturnToMainMenu);

        CreateText(
            "Hint",
            content,
            "PRESS ESC TO RESUME",
            20,
            Hex("#C7B39B"),
            new Vector2(550, 40),
            new Vector2(0, -325)
        );

        // Панель налаштувань
        settingsPanel = CreateImage(
            "SettingsPanel",
            root,
            Hex("#000000BB"),
            Vector2.zero,
            Vector2.zero
        );

        Stretch(settingsPanel);

        settingsPanel.GetComponent<Image>().raycastTarget = true;

        Transform settingsContent = CreateWindow(
            settingsPanel.transform,
            new Vector2(650, 500)
        );

        CreateText(
            "SettingsTitle",
            settingsContent,
            "SETTINGS",
            55,
            gold,
            new Vector2(600, 80),
            new Vector2(0, 160)
        );

        CreateText(
            "VolumeLabel",
            settingsContent,
            "MASTER VOLUME",
            28,
            gold,
            new Vector2(500, 50),
            new Vector2(0, 65)
        );

        TextMeshProUGUI volumeText = CreateText(
            "VolumeValue",
            settingsContent,
            Mathf.RoundToInt(AudioListener.volume * 100) + "%",
            30,
            gold,
            new Vector2(500, 50),
            new Vector2(0, -65)
        );

        Slider volumeSlider = CreateSlider(
            settingsContent,
            new Vector2(450, 30),
            new Vector2(0, 0)
        );

        volumeSlider.value =
            PlayerPrefs.GetFloat("MasterVolume", 1f);

        volumeText.text =
            Mathf.RoundToInt(volumeSlider.value * 100) + "%";

        volumeSlider.onValueChanged.AddListener(value =>
        {
            AudioListener.volume = value;

            volumeText.text =
                Mathf.RoundToInt(value * 100) + "%";

            PlayerPrefs.SetFloat("MasterVolume", value);
            PlayerPrefs.Save();
        });

        CreateButton(
            "BACK",
            settingsContent,
            new Vector2(480, 85),
            new Vector2(0, -165),
            red
        ).onClick.AddListener(CloseSettings);
    }

    private Transform CreateWindow(
        Transform parent,
        Vector2 size)
    {
        GameObject frame = CreateImage(
            "GoldFrame",
            parent,
            gold,
            size,
            Vector2.zero
        );

        GameObject background = CreateImage(
            "Window",
            frame.transform,
            Hex("#2B1E19"),
            size - new Vector2(10, 10),
            Vector2.zero
        );

        return background.transform;
    }

    private Button CreateButton(
        string label,
        Transform parent,
        Vector2 size,
        Vector2 position,
        Color color)
    {
        GameObject frame = CreateImage(
            label + "_Frame",
            parent,
            gold,
            size,
            position
        );

        GameObject obj = CreateImage(
            label + "_Button",
            frame.transform,
            Color.white,
            size - new Vector2(6, 6),
            Vector2.zero
        );

        Image image = obj.GetComponent<Image>();
        image.raycastTarget = true;

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;

        colors.normalColor = color;
        colors.highlightedColor = Hex("#A34135");
        colors.pressedColor = Hex("#4D1C19");
        colors.selectedColor = color;
        colors.fadeDuration = 0.1f;

        button.colors = colors;

        CreateText(
            "Label",
            obj.transform,
            label,
            32,
            gold,
            size,
            Vector2.zero
        );

        // Звук натискання кнопки
        button.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
        });

        return button;
    }

    private Slider CreateSlider(
        Transform parent,
        Vector2 size,
        Vector2 position)
    {
        GameObject sliderObject = CreateImage(
            "VolumeSlider",
            parent,
            dark,
            size,
            position
        );

        sliderObject.GetComponent<Image>().raycastTarget = true;

        Slider slider =
            sliderObject.AddComponent<Slider>();

        slider.minValue = 0f;
        slider.maxValue = 1f;

        GameObject fillArea = CreateImage(
            "FillArea",
            sliderObject.transform,
            Color.clear,
            size,
            Vector2.zero
        );

        Stretch(fillArea);

        GameObject fill = CreateImage(
            "Fill",
            fillArea.transform,
            gold,
            size,
            Vector2.zero
        );

        Stretch(fill);

        slider.fillRect =
            fill.GetComponent<RectTransform>();

        GameObject handleArea = CreateImage(
            "HandleArea",
            sliderObject.transform,
            Color.clear,
            size,
            Vector2.zero
        );

        Stretch(handleArea);

        GameObject handle = CreateImage(
            "Handle",
            handleArea.transform,
            Hex("#E7C479"),
            new Vector2(25, 45),
            Vector2.zero
        );

        slider.handleRect =
            handle.GetComponent<RectTransform>();

        slider.targetGraphic =
            handle.GetComponent<Image>();

        return slider;
    }

    private GameObject CreateImage(
        string objectName,
        Transform parent,
        Color color,
        Vector2 size,
        Vector2 position)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        return obj;
    }

    private TextMeshProUGUI CreateText(
        string objectName,
        Transform parent,
        string content,
        float fontSize,
        Color color,
        Vector2 size,
        Vector2 position)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        TextMeshProUGUI text =
            obj.GetComponent<TextMeshProUGUI>();

        if (font != null)
            text.font = font;

        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.raycastTarget = false;

        return text;
    }

    private void Stretch(GameObject obj)
    {
        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(
            hex,
            out Color color
        );

        return color;
    }
}