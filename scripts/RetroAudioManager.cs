using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RetroAudioManager : MonoBehaviour
{
    public static RetroAudioManager Instance;

    [Header("Música de Fondo Dinámica")]
    public AudioSource musicSource;
    public float normalMusicPitch = 1f;
    public float franticMusicPitch = 1.14f;

    [Header("Solicitudes y Decisiones")]
    public AudioClip stampAcceptClip;
    public AudioClip windowsErrorClip;
    public AudioClip urgentBeepClip;

    [Header("Interfaz Retro")]
    public AudioClip uiClickClip;
    public AudioClip popupAppearClip;
    public AudioClip streakUpClip;
    public AudioClip winJingleClip;
    public AudioClip loseJingleClip;

    private AudioSource sfxSource;
    private float targetMusicPitch = 1f;

    void Awake()
    {
        Instance = this;
        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Update()
    {
        if (musicSource != null && Mathf.Abs(musicSource.pitch - targetMusicPitch) > 0.001f)
        {
            musicSource.pitch = Mathf.Lerp(musicSource.pitch, targetMusicPitch, Time.unscaledDeltaTime * 5f);
        }
    }

    public void SetFranticMusic(bool isFrantic)
    {
        targetMusicPitch = isFrantic ? franticMusicPitch : normalMusicPitch;
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void PlayAcceptGood() => PlaySound(stampAcceptClip, 0.95f, 1.05f);
    public void PlayError() => PlaySound(windowsErrorClip, 1f, 1f);
    public void PlayUrgentBeep() => PlaySound(urgentBeepClip, 1.1f, 1.1f);
    public void PlayUIClick() => PlaySound(uiClickClip, 0.96f, 1.04f);
    public void PlayPopup() => PlaySound(popupAppearClip, 0.95f, 1.05f);
    public void PlayStreakUp() => PlaySound(streakUpClip, 1f, 1.15f);
    public void PlayWin() => PlaySound(winJingleClip, 1f, 1f);
    public void PlayLose() => PlaySound(loseJingleClip, 1f, 1f);

    private void PlaySound(AudioClip clip, float minPitch, float maxPitch)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip);
    }
}