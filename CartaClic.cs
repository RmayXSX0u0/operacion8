using UnityEngine;
using UnityEngine.EventSystems;

public class CartaClic : MonoBehaviour, IPointerClickHandler
{
    public int indiceCarta; // 0, 1 o 2
    public ControladorEntrevista controlador;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controlador != null)
        {
            controlador.ElegirCarta(indiceCarta);
        }
    }
}