using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QTEPromptUI : MonoBehaviour
{
    private static QTEPromptUI instance;

    private Canvas canvas;
    private GameObject promptPanel;
    private Text promptText;
    private Text resultText;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        CriarUI();
    }

    void CriarUI()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        gameObject.AddComponent<GraphicRaycaster>();

        promptPanel = new GameObject("PromptPanel");
        promptPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = promptPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.15f, 0.3f);
        panelRect.anchorMax = new Vector2(0.85f, 0.7f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelBg = promptPanel.AddComponent<Image>();
        panelBg.color = new Color(0.05f, 0.02f, 0.02f, 0.85f);

        GameObject promptObj = new GameObject("PromptText");
        promptObj.transform.SetParent(promptPanel.transform, false);
        promptText = promptObj.AddComponent<Text>();
        promptText.font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        promptText.fontSize = 36;
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.color = Color.white;
        promptText.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform textRect = promptObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.05f, 0.45f);
        textRect.anchorMax = new Vector2(0.95f, 0.95f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        GameObject resultObj = new GameObject("ResultText");
        resultObj.transform.SetParent(promptPanel.transform, false);
        resultText = resultObj.AddComponent<Text>();
        resultText.font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        resultText.fontSize = 44;
        resultText.fontStyle = FontStyle.Bold;
        resultText.alignment = TextAnchor.MiddleCenter;
        resultText.color = Color.green;
        RectTransform resultRect = resultObj.GetComponent<RectTransform>();
        resultRect.anchorMin = new Vector2(0.05f, 0.05f);
        resultRect.anchorMax = new Vector2(0.95f, 0.55f);
        resultRect.offsetMin = Vector2.zero;
        resultRect.offsetMax = Vector2.zero;
        resultText.gameObject.SetActive(false);

        promptPanel.SetActive(false);
    }

    public static void Mostrar(string mensagem)
    {
        if (instance == null) return;
        instance.promptPanel.SetActive(true);
        instance.promptText.gameObject.SetActive(true);
        instance.promptText.text = mensagem;
        instance.resultText.gameObject.SetActive(false);
        instance.StartCoroutine(instance.AnimarTexto());
    }

    public static void Esconder()
    {
        if (instance == null) return;
        instance.StopAllCoroutines();
        instance.promptPanel.SetActive(false);
    }

    public static void MostrarResultado(string resultado, Color cor)
    {
        if (instance == null) return;
        instance.StopCoroutine(nameof(instance.AnimarTexto));
        instance.resultText.gameObject.SetActive(true);
        instance.resultText.text = resultado;
        instance.resultText.color = cor;
        instance.promptText.gameObject.SetActive(false);
        instance.StartCoroutine(instance.EsconderAposDelay(2.5f));
    }

    IEnumerator AnimarTexto()
    {
        while (true)
        {
            promptText.color = Color.white;
            yield return new WaitForSecondsRealtime(0.3f);
            promptText.color = Color.red;
            yield return new WaitForSecondsRealtime(0.3f);
        }
    }

    IEnumerator EsconderAposDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        promptPanel.SetActive(false);
        promptText.gameObject.SetActive(true);
    }
}
