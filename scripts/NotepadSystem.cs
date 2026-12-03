using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NotepadSystem : MonoBehaviour
{
    [Header("1. Icono del Bloc en el escritorio")]
    public Button notepadIconButton;

    [Header("2. Ventana del Folleto")]
    public GameObject pamphletWindow;
    public Image pamphletImage;
    public Button closeButton;
    public float windowAnimSpeed = 14f;

    [Header("3. Lista de los 3 Folletos (Sprites)")]
    public Sprite[] pamphletSprites;

    private int currentIndex = 0;
    private Coroutine windowRoutine;
    private bool pausedByNotepad = false;

    void Start()
    {
        if (pamphletWindow != null)
        {
            pamphletWindow.transform.localScale = Vector3.zero;
            pamphletWindow.SetActive(false);
        }

        if (notepadIconButton != null)
            notepadIconButton.onClick.AddListener(OnNotepadClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePamphlet);
    }

    public void OnNotepadClicked()
    {
        if (pamphletWindow == null || pamphletSprites == null || pamphletSprites.Length == 0) return;

        // No permite abrir el folleto si el juego ya está pausado por el menú de pausa o Game Over
        if (!pamphletWindow.activeSelf && Time.timeScale == 0f) return;

        if (RetroAudioManager.Instance != null)
            RetroAudioManager.Instance.PlayUIClick();

        // Asigna el folleto correspondiente y avanza el índice para la próxima vez
        if (pamphletImage != null)
            pamphletImage.sprite = pamphletSprites[currentIndex];

        currentIndex = (currentIndex + 1) % pamphletSprites.Length;

        if (!pamphletWindow.activeSelf)
        {
            // Pausa el juego para leer tranquilo
            Time.timeScale = 0f;
            pausedByNotepad = true;

            pamphletWindow.SetActive(true);
            if (windowRoutine != null) StopCoroutine(windowRoutine);
            windowRoutine = StartCoroutine(AnimateWindow(Vector3.one, false));
        }
        else
        {
            // Si ya estaba abierto y le vuelven a picar al bloc, cambia al siguiente folleto con rebote
            pamphletWindow.transform.localScale = Vector3.one * 1.08f;
            if (windowRoutine != null) StopCoroutine(windowRoutine);
            windowRoutine = StartCoroutine(AnimateWindow(Vector3.one, false));
        }
    }

    public void ClosePamphlet()
    {
        if (pamphletWindow == null || !pamphletWindow.activeSelf) return;

        if (RetroAudioManager.Instance != null)
            RetroAudioManager.Instance.PlayUIClick();

        // Reanuda el juego solo si fue pausado por el bloc de notas
        if (pausedByNotepad)
        {
            Time.timeScale = 1f;
            pausedByNotepad = false;
        }

        if (windowRoutine != null) StopCoroutine(windowRoutine);
        windowRoutine = StartCoroutine(AnimateWindow(Vector3.zero, true));
    }

    private IEnumerator AnimateWindow(Vector3 target, bool deactivateAtEnd)
    {
        Transform winTransform = pamphletWindow.transform;

        // Usa unscaledDeltaTime para animar aunque Time.timeScale sea 0
        while (Vector3.Distance(winTransform.localScale, target) > 0.02f)
        {
            winTransform.localScale = Vector3.Lerp(winTransform.localScale, target, Time.unscaledDeltaTime * windowAnimSpeed);
            yield return null;
        }
        winTransform.localScale = target;

        if (deactivateAtEnd)
            pamphletWindow.SetActive(false);
    }
}