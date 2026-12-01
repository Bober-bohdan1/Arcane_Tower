
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using TMPro;

public class BattleResultUI : MonoBehaviour
{
    [Header("Керування")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("Шрифт")]
    [SerializeField] private TMP_FontAsset font;

    [Header("Іконки")]
    [SerializeField] private Sprite victoryIcon;
    [SerializeField] private Sprite defeatIcon;

    private GameObject victoryPanel;
    private GameObject defeatPanel;
    private GameObject drawPanel;

    void Awake()
    {
        if (battleManager == null)
        {
            battleManager =
                FindAnyObjectByType<BattleManager>();
        }

        victoryPanel = CreateResultPanel(true);
        defeatPanel = CreateResultPanel(false);

        drawPanel = CreateResultPanel(true, true);

        HideAllPanels();
    }

    private void HideAllPanels()
    {
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
        drawPanel.SetActive(false);
    }

    public void ShowResult(bool victory)
    {
        HideAllPanels();

        GameObject panel = victory
            ? victoryPanel
            : defeatPanel;

        panel.transform.SetAsLastSibling();
        panel.SetActive(true);

        if (victory)
            AudioManager.Instance?.PlayVictory();
        else
            AudioManager.Instance?.PlayDefeat();
    }

    public void ShowDraw()
    {
        HideAllPanels();

        drawPanel.transform.SetAsLastSibling();
        drawPanel.SetActive(true);

        AudioManager.Instance?.StopMusic();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (battleManager != null)
        {
            battleManager.RestartGame();
        }
        else
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private GameObject CreateResultPanel(
        bool victory,
        bool draw = false)
    {
        Color gold = Hex("#E7C479");

        Color accent = victory || draw
            ? gold
            : Hex("#D46B60");

        string panelName = draw
            ? "DrawPanel"
            : victory ? "VictoryPanel" : "DefeatPanel";

        // Затемнення екрана
        GameObject panel = CreateImage(
            panelName,
            transform,
            Hex("#000000CC"),
            Vector2.zero,
            Vector2.zero
        );

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().raycastTarget = true;

        panel.transform.SetAsLastSibling();

        // Зовнішня рамка
        GameObject frame = CreateImage(
            "OuterFrame",
            panel.transform,
            accent,
            new Vector2(700, 740),
            Vector2.zero
        );

        GameObject border = CreateImage(
            "InnerFrame",
            frame.transform,
            Hex("#171110"),
            new Vector2(688, 728),
            Vector2.zero
        );

        GameObject innerFrame = CreateImage(
            "GoldFrame",
            border.transform,
            Hex("#80613A"),
            new Vector2(668, 708),
            Vector2.zero
        );

        GameObject window = CreateImage(
            "Window",
            innerFrame.transform,
            Hex("#2B1E19"),
            new Vector2(664, 704),
            Vector2.zero
        );

        // Декоративні кути
        foreach (float x in new[] { -350f, 350f })
        {
            foreach (float y in new[] { -370f, 370f })
            {
                CreateImage(
                    "Corner",
                    frame.transform,
                    accent,
                    new Vector2(20, 20),
                    new Vector2(x, y)
                );
            }
        }

        // Іконка результату
        Sprite icon = draw
            ? null
            : victory ? victoryIcon : defeatIcon;

        if (icon != null)
        {
            GameObject iconObject = CreateImage(
                "ResultIcon",
                window.transform,
                Color.white,
                new Vector2(130, 130),
                new Vector2(0, 250)
            );

            Image iconImage =
                iconObject.GetComponent<Image>();

            iconImage.sprite = icon;
            iconImage.preserveAspect = true;
        }
        else
        {
            CreateText(
                "Decoration",
                window.transform,
                "-----  *  -----",
                45,
                accent,
                new Vector2(500, 80),
                new Vector2(0, 250)
            );
        }

        // Заголовок
        string title = draw
            ? "DRAW"
            : victory ? "VICTORY" : "DEFEAT";

        CreateText(
            "Title",
            window.transform,
            title,
            85,
            accent,
            new Vector2(640, 120),
            new Vector2(0, 130)
        );

        // Опис результату
        string description = draw
            ? "Both armies fought equally"
            : victory
                ? "The battle is won"
                : "The battle is lost";

        CreateText(
            "Description",
            window.transform,
            description,
            30,
            Hex("#C7B39B"),
            new Vector2(620, 60),
            new Vector2(0, 35)
        );

        // Декоративна лінія
        CreateImage(
            "Divider",
            window.transform,
            Hex("#80613A"),
            new Vector2(480, 3),
            new Vector2(0, -25)
        );

        // Кнопка повторної гри
        CreateButton(
            "RestartButton",
            window.transform,
            victory || draw ? "PLAY AGAIN" : "TRY AGAIN",
            new Vector2(0, -115),
            Hex("#762C27"),
            RestartGame
        );

        // Кнопка повернення до меню
        CreateButton(
            "MainMenuButton",
            window.transform,
            "MAIN MENU",
            new Vector2(0, -225),
            Hex("#33251E"),
            ReturnToMainMenu
        );

        return panel;
    }

    private void CreateButton(
        string objectName,
        Transform parent,
        string label,
        Vector2 position,
        Color backgroundColor,
        UnityAction action)
    {
        GameObject buttonFrame = CreateImage(
            objectName + "_Frame",
            parent,
            Hex("#E7C479"),
            new Vector2(370, 90),
            position
        );

        GameObject buttonObject = CreateImage(
            objectName,
            buttonFrame.transform,
            Color.white,
            new Vector2(362, 82),
            Vector2.zero
        );

        Image buttonImage =
            buttonObject.GetComponent<Image>();

        buttonImage.raycastTarget = true;

        Button button =
            buttonObject.AddComponent<Button>();

        button.targetGraphic = buttonImage;

        ColorBlock colors = button.colors;

        colors.normalColor = backgroundColor;
        colors.highlightedColor = Hex("#A34135");
        colors.pressedColor = Hex("#4D1C19");
        colors.selectedColor = backgroundColor;
        colors.disabledColor = Hex("#555555");
        colors.fadeDuration = 0.1f;

        button.colors = colors;

        button.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButtonClick();
            action.Invoke();
        });

        CreateText(
            "ButtonText",
            buttonObject.transform,
            label,
            32,
            Hex("#F0D39B"),
            new Vector2(350, 75),
            Vector2.zero
        );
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
            typeof(CanvasRenderer),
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

    private Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(
            hex,
            out Color color
        );

        return color;
    }

    [ContextMenu("Test Victory")]
    private void TestVictory()
    {
        if (Application.isPlaying)
            ShowResult(true);
    }

    [ContextMenu("Test Defeat")]
    private void TestDefeat()
    {
        if (Application.isPlaying)
            ShowResult(false);
    }

    [ContextMenu("Test Draw")]
    private void TestDraw()
    {
        if (Application.isPlaying)
            ShowDraw();
    }
}
