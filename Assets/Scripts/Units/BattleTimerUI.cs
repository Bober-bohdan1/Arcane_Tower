
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleTimerUI : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;

    private TextMeshProUGUI timerText;
    private TextMeshProUGUI blueScoreText;
    private TextMeshProUGUI redScoreText;
    private TextMeshProUGUI statusText;

    void Awake()
    {
        CreateInterface();
    }

    private void CreateInterface()
    {
        GameObject panel = CreateImage(
            "BattleTimer",
            transform,
            Hex("#C5A05B"),
            new Vector2(560, 140),
            Vector2.zero
        );

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0, -15);

        GameObject background = CreateImage(
            "Background",
            panel.transform,
            Hex("#241A17"),
            new Vector2(552, 132),
            Vector2.zero
        );

        GameObject timerFrame = CreateImage(
            "TimerFrame",
            background.transform,
            Hex("#C5A05B"),
            new Vector2(230, 112),
            Vector2.zero
        );

        GameObject timerBackground = CreateImage(
            "TimerBackground",
            timerFrame.transform,
            Hex("#161110"),
            new Vector2(224, 106),
            Vector2.zero
        );

        statusText = CreateText(
            "Status",
            timerBackground.transform,
            "TIME LEFT",
            18,
            Hex("#C7B39B"),
            new Vector2(220, 30),
            new Vector2(0, 30)
        );

        timerText = CreateText(
            "Timer",
            timerBackground.transform,
            "03:00",
            52,
            Hex("#E7C479"),
            new Vector2(220, 70),
            new Vector2(0, -15)
        );

        CreateText(
            "BlueLabel",
            background.transform,
            "BLUE",
            22,
            Hex("#5598EF"),
            new Vector2(140, 35),
            new Vector2(-190, 35)
        );

        blueScoreText = CreateText(
            "BlueScore",
            background.transform,
            "0",
            60,
            Hex("#5598EF"),
            new Vector2(140, 80),
            new Vector2(-190, -15)
        );

        CreateText(
            "RedLabel",
            background.transform,
            "RED",
            22,
            Hex("#E05B50"),
            new Vector2(140, 35),
            new Vector2(190, 35)
        );

        redScoreText = CreateText(
            "RedScore",
            background.transform,
            "0",
            60,
            Hex("#E05B50"),
            new Vector2(140, 80),
            new Vector2(190, -15)
        );

        // Таймер залишається під панелями результату
        panel.transform.SetAsFirstSibling();
    }

    public void UpdateTimer(
        float time,
        bool overtime,
        bool doubleEnergy)
    {
        int totalSeconds = Mathf.CeilToInt(
            Mathf.Max(0, time)
        );

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text =
            $"{minutes:00}:{seconds:00}";

        if (overtime)
        {
            statusText.text = "OVERTIME";
            timerText.color = Hex("#E05B50");
        }
        else if (doubleEnergy)
        {
            statusText.text = "DOUBLE ENERGY";
            timerText.color = Hex("#F07960");
        }
        else
        {
            statusText.text = "TIME LEFT";
            timerText.color = Hex("#E7C479");
        }
    }

    public void UpdateScore(int blue, int red)
    {
        blueScoreText.text = blue.ToString();
        redScoreText.text = red.ToString();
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

    private Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(
            hex,
            out Color color
        );

        return color;
    }
}
