using UnityEngine;

public class GestorMusica : MonoBehaviour
{
    public static GestorMusica Instancia { get; private set; }

    [Header("Pistas de Música")]
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaSolicitud;
    [SerializeField] private AudioClip musicaEntrevista;
    [SerializeField] private AudioClip musicaPausa;

    [Header("Ajustes")]
    [Range(0f, 1f)][SerializeField] private float volumen = 0.2f;
    [SerializeField] private bool noDestruirEntreEscenas = true;

    private AudioSource fuenteAudio;
    private AudioClip pistaGuardadaAntesDePausa;
    private bool estaEnPausa = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;

        if (noDestruirEntreEscenas)
        {
            DontDestroyOnLoad(gameObject);
        }

        fuenteAudio = GetComponent<AudioSource>();
        if (fuenteAudio == null)
        {
            fuenteAudio = gameObject.AddComponent<AudioSource>();
        }

        fuenteAudio.loop = true;
        fuenteAudio.playOnAwake = false;
        fuenteAudio.ignoreListenerPause = true;
        fuenteAudio.volume = volumen;
    }

    private void OnValidate()
    {
        if (fuenteAudio != null)
        {
            fuenteAudio.volume = volumen;
        }
    }

    public void EstablecerVolumen(float nuevoVolumen)
    {
        volumen = Mathf.Clamp01(nuevoVolumen);

        if (fuenteAudio != null)
        {
            fuenteAudio.volume = volumen;
        }
    }

    public void ReiniciarMusica()
    {
        if (fuenteAudio == null) return;

        if (estaEnPausa && pistaGuardadaAntesDePausa != null)
        {
            fuenteAudio.clip = pistaGuardadaAntesDePausa;
        }

        estaEnPausa = false;
        pistaGuardadaAntesDePausa = null;

        if (fuenteAudio.clip != null)
        {
            fuenteAudio.Stop();
            fuenteAudio.time = 0f;
            fuenteAudio.Play();
        }
    }

    public void ReproducirMenu()
    {
        estaEnPausa = false;
        pistaGuardadaAntesDePausa = null;
        CambiarPista(musicaMenu);
    }

    public void ReproducirSolicitud()
    {
        estaEnPausa = false;
        pistaGuardadaAntesDePausa = null;
        CambiarPista(musicaSolicitud);
    }

    public void ReproducirEntrevista()
    {
        estaEnPausa = false;
        pistaGuardadaAntesDePausa = null;
        CambiarPista(musicaEntrevista);
    }

    public void AlternarPausa(bool pausado)
    {
        if (pausado)
        {
            if (!estaEnPausa)
            {
                estaEnPausa = true;
                pistaGuardadaAntesDePausa = fuenteAudio.clip;
                CambiarPista(musicaPausa);
            }
        }
        else if (estaEnPausa)
        {
            estaEnPausa = false;
            AudioClip volverA = pistaGuardadaAntesDePausa != null ? pistaGuardadaAntesDePausa : musicaEntrevista;
            pistaGuardadaAntesDePausa = null;
            CambiarPista(volverA);
        }
    }

    public void ReproducirPistaPersonalizada(AudioClip clip)
    {
        estaEnPausa = false;
        pistaGuardadaAntesDePausa = null;
        CambiarPista(clip);
    }

    private void CambiarPista(AudioClip nuevaPista)
    {
        if (nuevaPista == null || fuenteAudio == null) return;

        if (fuenteAudio.clip == nuevaPista && fuenteAudio.isPlaying) return;

        fuenteAudio.clip = nuevaPista;
        fuenteAudio.Play();
    }
}