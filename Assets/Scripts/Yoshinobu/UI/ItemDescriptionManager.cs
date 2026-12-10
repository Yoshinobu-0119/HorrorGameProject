using UnityEngine;
using TMPro;

public class ItemDescriptionManager : MonoBehaviour
{
    [Header("オブジェクト")]
    [SerializeField] private GameObject descriptionPanel; // 実際に動かしたい背景「Image」を割り当て
    [SerializeField] private TextMeshProUGUI itemTitleObject;
    [SerializeField] private TextMeshProUGUI itemDescriptionObject;
    [SerializeField] private TextMeshProUGUI itemSellValueObject;

    [Header("追従位置設定")]
    [SerializeField] private Vector2 cursorOffset = new Vector2(20f, -20f);
    [SerializeField] private float zOffset = -100f; // ★追加：3Dモデル(-20)やテキスト(-60)より手前に出すZ座標
    [SerializeField] private bool clampToScreen = true;
    [SerializeField] private Vector2 screenPadding = new Vector2(16f, 16f);

    private RectTransform panelRect;
    private RectTransform canvasRect;
    private Canvas rootCanvas;

    private void Awake()
    {
        if (descriptionPanel != null)
        {
            panelRect = descriptionPanel.GetComponent<RectTransform>();
            rootCanvas = descriptionPanel.GetComponentInParent<Canvas>();
            if (rootCanvas != null)
            {
                canvasRect = rootCanvas.GetComponent<RectTransform>();
            }
        }
        HideDescription();
    }

    public void ShowDescription(ItemData data)
    {
        if (data == null)
        {
            HideDescription();
            return;
        }

        if (itemTitleObject != null) itemTitleObject.text = data.itemName;
        if (itemDescriptionObject != null) itemDescriptionObject.text = data.itemDescription;
        if (itemSellValueObject != null) itemSellValueObject.text = data.baseSellValue.ToString();

        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(true);
            // ★追加：Hierarchy上でも最前面（一番下）に移動
            descriptionPanel.transform.parent.SetAsLastSibling();
        }
    }

    public void HideDescription()
    {
        if (descriptionPanel != null) descriptionPanel.SetActive(false);
    }

    public void UpdatePosition(Vector2 screenPosition)
    {
        if (descriptionPanel == null || !descriptionPanel.activeSelf || panelRect == null || canvasRect == null) return;

        Camera uiCam = (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? rootCanvas.worldCamera
            : null;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, uiCam, out Vector2 canvasLocalPos))
        {
            Vector2 targetPos = canvasLocalPos + cursorOffset;

            if (clampToScreen)
            {
                Rect cRect = canvasRect.rect;
                Vector2 size = panelRect.rect.size;
                Vector2 pivot = panelRect.pivot;

                float minX = cRect.xMin + size.x * pivot.x + screenPadding.x;
                float maxX = cRect.xMax - size.x * (1f - pivot.x) - screenPadding.x;
                float minY = cRect.yMin + size.y * pivot.y + screenPadding.y;
                float maxY = cRect.yMax - size.y * (1f - pivot.y) - screenPadding.y;

                // ★パネルサイズがCanvasより小さい場合のみクランプする
                if (minX < maxX) targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
                if (minY < maxY) targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);
            }

            // ★変更：Z座標に zOffset (-100f) を指定して3Dモデルよりカメラ側（手前）に配置
            Vector3 worldPos = canvasRect.TransformPoint(new Vector3(targetPos.x, targetPos.y, zOffset));
            panelRect.position = worldPos;
        }
    }
}