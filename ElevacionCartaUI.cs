using UnityEngine;
using UnityEngine.EventSystems;

public class ElevacionCartaUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float desplazamientoY = 140f;
    [SerializeField] private float velocidad = 14f;

    private RectTransform rectTransform;
    private Vector2 posicionBase;
    private Vector2 posicionObjetivo;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        posicionBase = rectTransform.anchoredPosition;
        posicionObjetivo = posicionBase;
    }

    private void OnEnable()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        posicionBase = rectTransform.anchoredPosition;
        posicionObjetivo = posicionBase;
    }

    private void Update()
    {
        if (rectTransform == null) return;

        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition,
            posicionObjetivo,
            Time.unscaledDeltaTime * velocidad
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        posicionObjetivo = posicionBase + new Vector2(0f, desplazamientoY);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        posicionObjetivo = posicionBase;
    }
}