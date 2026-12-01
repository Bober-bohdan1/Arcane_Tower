using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Налаштування")]
    [SerializeField] private string gameTitle = "SAMURAI CLASH";
    [SerializeField] private string battleScene = "Battle_Scene";

    [Header("Оформлення")]
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private TMP_FontAsset font;

    private Button[] difficultyButtons = new Button[3];

    private Color gold = new Color32(231, 196, 121, 255);
    private Color red = new Color32(118, 44, 39, 255);
    private Color dark = new Color32(51, 37, 30, 255);

    void Start()
    {
        Time.timeScale = 1f;

        CreateEventSystem();
        CreateMenu();
        SelectDifficulty(GameSettings.Difficulty);
    }

    private void CreateEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
            return;

        new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(InputSystemUIInputModule)
        );
    }

    private void CreateMenu()
    {
        GameObject canvasObject = new GameObject(
            "MainMenuCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;

        // Фон
        GameObject background = CreateImage(
            "Background",
            root,
            Hex("#171110"),
            Vector2.zero,
            Vector2.zero
        );

        Stretch(background);

        if (backgroundSprite != null)
        {
            Image image = background.GetComponent<Image>();
            image.sprite = backgroundSprite;
            image.color = Color.white;
        }

        GameObject overlay = CreateImage(
            "Overlay",
            root,
            Hex("#00000099"),
            Vector2.zero,
            Vector2.zero
        );

        Stretch(overlay);

        // Золота рамка
        GameObject frame = CreateImage(
            "GoldFrame",
            root,
            gold,
            new Vector2(820, 850),
            Vector2.zero
        );

        GameObject innerFrame = CreateImage(
            "InnerFrame",
            frame.transform,
            Hex("#171110"),
            new Vector2(808, 838),
            Vector2.zero
        );

        GameObject window = CreateImage(
            "Window",
            innerFrame.transform,
            Hex("#2B1E19"),
            new Vector2(788, 818),
            Vector2.zero
        );

        Transform content = window.transform;

        // Декоративні кути
        foreach (float x in new[] { -410f, 410f })
        {
            foreach (float y in new[] { -425f, 425f })
            {
                CreateImage(
                    "Corner",
                    frame.transform,
                    gold,
                    new Vector2(24, 24),
                    new Vector2(x, y)
                );
            }
        }

        CreateText(
            "Decoration",
            content,
            "-------  *  -------",
            40,
            gold,
            new Vector2(700, 70),
            new Vector2(0, 325)
        );

        CreateText(
            "GameTitle",
            content,
            gameTitle,
            68,
            gold,
            new Vector2(750, 110),
            new Vector2(0, 230)
        );

        CreateText(
            "Subtitle",
            content,
            "THE BATTLE FOR THE EMPIRE",
            25,
            Hex("#C7B39B"),
            new Vector2(720, 50),
            new Vector2(0, 145)
        );

        CreateImage(
            "Divider",
            content,
            gold,
            new Vector2(600, 3),
            new Vector2(0, 95)
        );

        CreateText(
            "DifficultyTitle",
            content,
            "SELECT DIFFICULTY",
            28,
            gold,
            new Vector2(650, 50),
            new Vector2(0, 40)
        );

        // Кнопки складності
        string[] labels = { "EASY", "NORMAL", "HARD" };

        for (int i = 0; i < labels.Length; i++)
        {
            GameDifficulty difficulty = (GameDifficulty)i;

            Button button = CreateButton(
                labels[i],
                content,
                new Vector2(200, 75),
                new Vector2((i - 1) * 220, -35),
                dark,
                26
            );

            button.onClick.AddListener(
                () => SelectDifficulty(difficulty)
            );

            difficultyButtons[i] = button;
        }

        // Кнопка початку гри
        Button playButton = CreateButton(
            "PLAY",
            content,
            new Vector2(500, 100),
            new Vector2(0, -170),
            red,
            42
        );

        playButton.onClick.AddListener(PlayGame);

        // Кнопка виходу
        Button exitButton = CreateButton(
            "EXIT GAME",
            content,
            new Vector2(500, 80),
            new Vector2(0, -290),
            dark,
            30
        );

        exitButton.onClick.AddListener(ExitGame);
    }

    private void SelectDifficulty(GameDifficulty difficulty)
    {
        GameSettings.Difficulty = difficulty;

        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            if (difficultyButtons[i] == null)
                continue;

            ColorBlock colors = difficultyButtons[i].colors;

            colors.normalColor =
                i == (int)difficulty ? red : dark;

            colors.selectedColor = colors.normalColor;
            colors.highlightedColor = Hex("#A34135");
            colors.pressedColor = Hex("#4D1C19");

            difficultyButtons[i].colors = colors;
        }

        Debug.Log("Difficulty: " + difficulty);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(battleScene);
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private Button CreateButton(
        string label,
        Transform parent,
        Vector2 size,
        Vector2 position,
        Color color,
        float fontSize)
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
            fontSize,
            gold,
            size - new Vector2(10, 10),
            Vector2.zero
        );

        // Звук натискання кнопки
        button.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
        });

        return button;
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

    private void CreateText(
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
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }
}