using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PopupAdWindow : MonoBehaviour
{
    public Button closeButton;
    public Image adImage; // Opcional: por si quieres cambiar entre varios sprites de anuncios

    public void Setup(Sprite customSprite = null)
    {
        if (RetroAudioManager.Instance != null) RetroAudioManager.Instance.PlayPopup();
        if (adImage != null && customSprite != null)
            adImage.sprite = customSprite;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseAd);
        }

        transform.localScale = Vector3.zero;
        StartCoroutine(ScaleTo(Vector3.one));
    }

    public void CloseAd()
    {
        StopAllCoroutines();
        StartCoroutine(ScaleAndDestroy());
    }

    private IEnumerator ScaleTo(Vector3 target)
    {
        while (Vector3.Distance(transform.localScale, target) > 0.02f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, target, Time.deltaTime * 16f);
            yield return null;
        }
        transform.localScale = target;
    }

    private IEnumerator ScaleAndDestroy()
    {
        while (transform.localScale.x > 0.05f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 20f);
            yield return null;
        }
        Destroy(gameObject);
    }
}