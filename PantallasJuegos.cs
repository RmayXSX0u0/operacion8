using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PantallasJuego : MonoBehaviour
{
    [Header("Pantallas")]
    public GameObject panelPausa;
    public GameObject panelVictoria;
    public GameObject panelDerrota;
    public GameObject panelAjustes;

    [Header("Botón de Pausa")]
    public AnimacionBotonHover animacionBotonPausa;

    private bool estaPausado = false;

    void Start()
    {
        Time.timeScale = 1f;
        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (panelAjustes != null) panelAjustes.SetActive(false);
    }

    public void AlternarPausa()
    {
        if (estaPausado)
            Reanudar();
        else
            Pausar();
    }

    public void Pausar()
    {
        estaPausado = true;
        Time.timeScale = 0f;

        if (panelPausa != null)
        {
            AsegurarOpacidadCompleta(panelPausa);
            panelPausa.SetActive(true);
        }

        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(true);
    }

    public void Reanudar()
    {
        estaPausado = false;
        Time.timeScale = 1f;

        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(false);
    }

    public void ReiniciarEscenaActual()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AbrirAjustes()
    {
        if (panelAjustes != null)
        {
            AsegurarOpacidadCompleta(panelAjustes);
            panelAjustes.SetActive(true);
        }
    }

    public void CerrarAjustes()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
    }

    public void CargarEscena(string nombreEscena)
    {
        estaPausado = false;
        Time.timeScale = 1f;
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(false);
        SceneManager.LoadScene(nombreEscena);
    }

    public void MostrarVictoria()
    {
        estaPausado = false;
        Time.timeScale = 0f;
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(false);
        if (panelPausa != null) panelPausa.SetActive(false);

        if (panelVictoria != null)
        {
            AsegurarOpacidadCompleta(panelVictoria);
            panelVictoria.SetActive(true);
        }
    }

    public void MostrarDerrota()
    {
        estaPausado = false;
        Time.timeScale = 0f;
        if (animacionBotonPausa != null) animacionBotonPausa.EstablecerHoverFijado(false);
        if (panelPausa != null) panelPausa.SetActive(false);

        if (panelDerrota != null)
        {
            AsegurarOpacidadCompleta(panelDerrota);
            panelDerrota.SetActive(true);
        }
    }

    private void AsegurarOpacidadCompleta(GameObject panel)
    {
        Image imagenFondo = panel.GetComponent<Image>();
        if (imagenFondo != null)
        {
            Color colorActual = imagenFondo.color;
            colorActual.a = 1f;
            imagenFondo.color = colorActual;
        }
    }
}