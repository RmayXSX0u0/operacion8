using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AjustesMenu : MonoBehaviour
{
    [Header("Control de Volumen General")]
    public Slider sliderSonido;

    [Header("Control de Pantalla")]
    public TMP_Text textoPantallaCompleta;

    private const string KEY_SONIDO = "VolumenGeneral";
    private const string KEY_PANTALLA = "PantallaCompleta";

    void Awake()
    {
        // 1. Cargar volumen general
        float volumenGuardado = PlayerPrefs.GetFloat(KEY_SONIDO, 1f);
        AudioListener.volume = volumenGuardado;

        if (sliderSonido != null)
        {
            sliderSonido.onValueChanged.RemoveAllListeners();
            sliderSonido.value = volumenGuardado;
            sliderSonido.onValueChanged.AddListener(CambiarVolumenGeneral);
        }

        // 2. Cargar modo de pantalla
        bool esCompleta = PlayerPrefs.GetInt(KEY_PANTALLA, 1) == 1;
        AplicarModoPantalla(esCompleta);
    }

    void OnEnable()
    {
        float volumenGuardado = PlayerPrefs.GetFloat(KEY_SONIDO, 1f);
        AudioListener.volume = volumenGuardado;

        if (sliderSonido != null)
        {
            sliderSonido.SetValueWithoutNotify(volumenGuardado);
        }

        bool esCompleta = PlayerPrefs.GetInt(KEY_PANTALLA, 1) == 1;
        ActualizarTextoPantalla(esCompleta);
    }

    public void CambiarVolumenGeneral(float valor)
    {
        AudioListener.volume = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(KEY_SONIDO, valor);
        PlayerPrefs.Save();
    }

    public void AlternarPantallaCompleta()
    {
        bool nuevoEstado = !Screen.fullScreen;
        AplicarModoPantalla(nuevoEstado);

        PlayerPrefs.SetInt(KEY_PANTALLA, nuevoEstado ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void AplicarModoPantalla(bool completa)
    {
        if (completa)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Screen.fullScreen = true;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Screen.fullScreen = false;
        }

        ActualizarTextoPantalla(completa);
    }

    private void ActualizarTextoPantalla(bool completa)
    {
        if (textoPantallaCompleta != null)
        {
            textoPantallaCompleta.text = completa ? "PANTALLA: COMPLETA" : "PANTALLA: VENTANA";
        }
    }
}