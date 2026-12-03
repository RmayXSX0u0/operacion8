using UnityEngine;
using UnityEngine.EventSystems;

public class AnimacionBotonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Estados visuales")]
    public GameObject estadoNormal;
    public GameObject estadoHover;

    [Header("Animación de escala")]
    public float escalaNormal = 1f;
    public float escalaHover = 1.08f;
    public float escalaPresionado = 0.96f;
    public float velocidad = 14f;

    private float escalaObjetivo;
    private bool hoverFijado = false;

    void Awake()
    {
        if (!hoverFijado)
        {
            ResetearEstadoVisual();
        }
    }

    void OnEnable()
    {
        if (!hoverFijado)
        {
            ResetearEstadoVisual();
        }
    }

    void Update()
    {
        float actual = transform.localScale.x;
        float siguiente = Mathf.Lerp(actual, escalaObjetivo, Time.unscaledDeltaTime * velocidad);
        transform.localScale = Vector3.one * siguiente;
    }

    public void EstablecerHoverFijado(bool fijado)
    {
        hoverFijado = fijado;

        if (hoverFijado)
        {
            escalaObjetivo = escalaHover;
            EstablecerHover(true);
        }
        else
        {
            ResetearEstadoVisual();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverFijado) return;

        escalaObjetivo = escalaHover;
        EstablecerHover(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverFijado) return;

        escalaObjetivo = escalaNormal;
        EstablecerHover(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (hoverFijado) return;

        escalaObjetivo = escalaPresionado;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (hoverFijado)
        {
            escalaObjetivo = escalaHover;
            EstablecerHover(true);
            return;
        }

        escalaObjetivo = escalaHover;
    }

    private void ResetearEstadoVisual()
    {
        escalaObjetivo = escalaNormal;
        transform.localScale = Vector3.one * escalaNormal;
        EstablecerHover(false);
    }

    private void EstablecerHover(bool estaEncima)
    {
        if (estadoNormal != null) estadoNormal.SetActive(!estaEncima);
        if (estadoHover != null) estadoHover.SetActive(estaEncima);
    }
}