using UnityEngine;
using UnityEngine.UI;

public class ScrollArrowButtons : MonoBehaviour
{
    [Header("Referencias UI")]
    public ScrollRect scrollRect;
    public Button downArrowButton;
    public Button upArrowButton; // Opcional

    [Header("Ajuste manual (0 = calcula automático desde el Grid)")]
    public float customRowHeight = 0f;

    private RectTransform contentRect;
    private RectTransform viewportRect;
    private GridLayoutGroup gridLayout;

    void Start()
    {
        if (scrollRect != null)
        {
            contentRect = scrollRect.content;
            viewportRect = scrollRect.viewport != null
                ? scrollRect.viewport
                : scrollRect.GetComponent<RectTransform>();

            gridLayout = contentRect.GetComponent<GridLayoutGroup>();
        }

        if (downArrowButton != null)
            downArrowButton.onClick.AddListener(ScrollDown);

        if (upArrowButton != null)
            upArrowButton.onClick.AddListener(ScrollUp);
    }

    private float GetRowStep()
    {
        if (customRowHeight > 0f)
            return customRowHeight;

        // Calcula exactamente el alto de 1 fila (3 columnas) + su separación
        if (gridLayout != null)
            return gridLayout.cellSize.y + gridLayout.spacing.y;

        return 515f;
    }

    public void ScrollDown()
    {
        if (contentRect == null) return;

        scrollRect.StopMovement(); // Detiene cualquier inercia previa del mouse
        float maxScroll = Mathf.Max(0f, contentRect.rect.height - viewportRect.rect.height);

        Vector2 pos = contentRect.anchoredPosition;
        pos.y = Mathf.Clamp(pos.y + GetRowStep(), 0f, maxScroll);
        contentRect.anchoredPosition = pos;
    }

    public void ScrollUp()
    {
        if (contentRect == null) return;

        scrollRect.StopMovement();
        float maxScroll = Mathf.Max(0f, contentRect.rect.height - viewportRect.rect.height);

        Vector2 pos = contentRect.anchoredPosition;
        pos.y = Mathf.Clamp(pos.y - GetRowStep(), 0f, maxScroll);
        contentRect.anchoredPosition = pos;
    }
}