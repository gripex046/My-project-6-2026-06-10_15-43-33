using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TowerSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panelPrefab;
    [SerializeField] private Canvas uiCanvas;
    [SerializeField] private BuyTowers buyTowers;

    private GameObject panelInstance;
    private Vector3 placePos;

    void Awake()
    {
        if (uiCanvas == null) uiCanvas = FindObjectOfType<Canvas>();
        if (buyTowers == null) buyTowers = FindObjectOfType<BuyTowers>();
        if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && panelInstance == null && !IsPointerOverUI())
        {
            placePos = GetMouseWorldPos();
            OpenMenuAt(placePos);
        }
        else if (Input.GetMouseButtonDown(0) && panelInstance != null && !IsPointerOverUI())
        {
            CloseMenu();
        }

        if (panelInstance != null && Input.GetKeyDown(KeyCode.Escape)) CloseMenu();
    }

    Vector3 GetMouseWorldPos()
    {
        var cam = Camera.main;
        var sp = Input.mousePosition;
        if (cam == null) return Vector3.zero;
        var w = cam.ScreenToWorldPoint(sp);
        w.z = 0;
        return w;
    }

    void OpenMenuAt(Vector3 worldPos)
    {
        if (uiCanvas == null) return;

        panelInstance = panelPrefab != null
            ? Instantiate(panelPrefab, uiCanvas.transform, false)
            : CreateDefaultPanel(uiCanvas.transform);

        if (panelInstance == null) return;

        var panelRT = panelInstance.GetComponent<RectTransform>();
        var canvasRT = uiCanvas.GetComponent<RectTransform>();
        var camForCanvas = uiCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : uiCanvas.worldCamera;

        panelRT.SetParent(uiCanvas.transform, false);
        panelRT.localScale = Vector3.one;
        panelRT.pivot = new Vector2(0.5f, 0.5f);
        panelRT.anchorMin = panelRT.anchorMax = new Vector2(0.5f, 0.5f);

        Canvas.ForceUpdateCanvases();

        Vector2 screenPoint = Camera.main != null
            ? (Vector2)Camera.main.WorldToScreenPoint(worldPos)
            : (Vector2)Input.mousePosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRT, screenPoint, camForCanvas, out Vector2 localPoint))
        {
            panelRT.anchoredPosition = localPoint;

            Vector2 panelSize = panelRT.rect.size;
            Vector2 half = panelSize * 0.5f;
            Rect c = canvasRT.rect;

            float minX = c.xMin + half.x;
            float maxX = c.xMax - half.x;
            float minY = c.yMin + half.y;
            float maxY = c.yMax - half.y;

            panelRT.anchoredPosition = new Vector2(
                Mathf.Clamp(panelRT.anchoredPosition.x, minX, maxX),
                Mathf.Clamp(panelRT.anchoredPosition.y, minY, maxY)
            );
        }
        else
        {
            panelInstance.transform.position = (Vector3)screenPoint;
        }

        var buttons = panelInstance.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            int idx = i;
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => OnSelect(idx));
        }
    }

    void OnSelect(int index)
    {
        if (buyTowers != null) buyTowers.TryBuyAndPlace(index, placePos);
        CloseMenu();
    }

    void CloseMenu()
    {
        if (panelInstance != null) Destroy(panelInstance);
        panelInstance = null;
    }

    bool IsPointerOverUI()
    {
        var es = EventSystem.current;
        if (es == null) return false;
        return es.IsPointerOverGameObject();
    }

    GameObject CreateDefaultPanel(Transform parent)
    {
        var panel = new GameObject("TSUIPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(140, 80);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        panel.GetComponent<Image>().color = new Color(0,0,0,0.75f);

        for (int i = 0; i < 2; i++)
        {
            var btn = new GameObject("Btn" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btn.transform.SetParent(panel.transform, false);
            var brt = btn.GetComponent<RectTransform>();
            brt.sizeDelta = new Vector2(100, 28);
            brt.anchoredPosition = new Vector2(0, 16 - i * 34);
            btn.GetComponent<Image>().color = Color.white;

            var txtObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            txtObj.transform.SetParent(btn.transform, false);
            var txt = txtObj.GetComponent<Text>();
            txt.text = i == 0 ? "Tower A" : "Tower B";
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.black;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 12;
            var trt = txtObj.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.sizeDelta = Vector2.zero;
        }

        return panel;
    }
}
