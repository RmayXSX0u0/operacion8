using System.Collections;
using UnityEngine;
using TMPro;

public class EfectoMaquinaEscribir : MonoBehaviour
{
    [Header("Referencias")]
    public TMP_Text componenteTexto;
    public Animator animatorZorro;

    [Header("Configuración de escritura")]
    [TextArea(2, 6)]
    public string textoActual = "Hola, bienvenido...";
    [Range(0.01f, 0.2f)]
    public float velocidadPorLetra = 0.04f;
    public bool escribirAlIniciar = true;

    [Header("Parámetro del Animator (Opcional)")]
    public string parametroHablando = "EstaHablando";

    private Coroutine rutinaEscritura;
    private string ultimoTextoInspector;
    private string ultimoTextoTMP;

    void Awake()
    {
        if (componenteTexto == null)
            componenteTexto = GetComponent<TMP_Text>();
    }

    void Start()
    {
        if (componenteTexto == null) return;

        ultimoTextoInspector = textoActual;
        ultimoTextoTMP = componenteTexto.text;

        if (escribirAlIniciar)
        {
            string inicial = !string.IsNullOrEmpty(textoActual) ? textoActual : componenteTexto.text;
            EscribirTexto(inicial);
        }
    }

    void Update()
    {
        if (componenteTexto == null) return;

        // 1. Si cambias el texto desde el Inspector en Play
        if (textoActual != ultimoTextoInspector)
        {
            ultimoTextoInspector = textoActual;
            EscribirTexto(textoActual);
            return;
        }

        // 2. Si otro script cambia componenteTexto.text directamente
        if (componenteTexto.text != ultimoTextoTMP)
        {
            ultimoTextoTMP = componenteTexto.text;
            textoActual = componenteTexto.text;
            ultimoTextoInspector = textoActual;
            IniciarRutina(componenteTexto.text);
        }
    }

    public void EscribirTexto(string nuevoTexto)
    {
        if (componenteTexto == null) return;

        textoActual = nuevoTexto ?? string.Empty;
        ultimoTextoInspector = textoActual;
        ultimoTextoTMP = textoActual;

        componenteTexto.text = textoActual;
        IniciarRutina(textoActual);
    }

    private void IniciarRutina(string texto)
    {
        if (rutinaEscritura != null)
        {
            StopCoroutine(rutinaEscritura);
            rutinaEscritura = null;
        }

        rutinaEscritura = StartCoroutine(RutinaEscribir(texto));
    }

    private IEnumerator RutinaEscribir(string texto)
    {
        componenteTexto.maxVisibleCharacters = 0;
        componenteTexto.ForceMeshUpdate(true, true);

        if (animatorZorro != null && !string.IsNullOrEmpty(parametroHablando))
        {
            animatorZorro.enabled = true;
            animatorZorro.SetBool(parametroHablando, true);
        }

        int totalCaracteres = componenteTexto.textInfo.characterCount;
        float espera = Mathf.Max(0.01f, velocidadPorLetra);

        for (int i = 1; i <= totalCaracteres; i++)
        {
            componenteTexto.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(espera);
        }

        if (animatorZorro != null && !string.IsNullOrEmpty(parametroHablando))
        {
            animatorZorro.SetBool(parametroHablando, false);
        }

        rutinaEscritura = null;
    }
}