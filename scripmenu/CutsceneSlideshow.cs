using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CutsceneSlideshow : MonoBehaviour
{
    [System.Serializable]
    public struct Slide
    {
        public Sprite image;
        [TextArea(2, 4)]
        public string captionText;
        public float duration; // Segundos que dura esta diapositiva
    }

    [Header("Elementos de UI")]
    public Image slideImageDisplay;
    public TMP_Text captionDisplay;
    public Button skipButton;

    [Header("Diapositivas de la Cinemática")]
    public Slide[] slides;

    [Header("Siguiente Escena")]
    public string nextSceneName = "Minigame";

    private bool isSkipping = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (skipButton != null)
            skipButton.onClick.AddListener(SkipCutscene);

        if (slides != null && slides.Length > 0)
            StartCoroutine(PlaySlideshow());
        else
            SkipCutscene();
    }

    private IEnumerator PlaySlideshow()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            if (isSkipping) yield break;

            if (slideImageDisplay != null && slides[i].image != null)
                slideImageDisplay.sprite = slides[i].image;

            if (captionDisplay != null)
                captionDisplay.text = slides[i].captionText;

            float waitTime = slides[i].duration > 0f ? slides[i].duration : 4f;
            yield return new WaitForSeconds(waitTime);
        }

        if (!isSkipping)
            SkipCutscene();
    }

    public void SkipCutscene()
    {
        if (isSkipping) return;
        isSkipping = true;
        SceneManager.LoadScene(nextSceneName);
    }
}