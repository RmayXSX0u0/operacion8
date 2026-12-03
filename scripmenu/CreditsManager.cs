using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CreditsManager : MonoBehaviour
{
    [Header("Desplazamiento de Créditos (Opcional)")]
    public RectTransform creditsTextRect; // El texto largo con los nombres
    public float scrollSpeed = 60f;
    public float totalDuration = 12f;     // Segundos totales de créditos

    [Header("Botón Saltar / Regresar")]
    public Button backToMenuButton;
    public string mainMenuSceneName = "MainMenu";

    private bool isFinishing = false;

    void Start()
    {
        Time.timeScale = 1f;

        // Desbloquea permanentemente el Botón 4 (Selector de Niveles)
        PlayerPrefs.SetInt("JuegoCompletado", 1);
        PlayerPrefs.Save();

        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(ReturnToMenu);

        StartCoroutine(AutoReturnRoutine());
    }

    void Update()
    {
        if (creditsTextRect != null)
            creditsTextRect.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
    }

    private IEnumerator AutoReturnRoutine()
    {
        yield return new WaitForSeconds(totalDuration);
        ReturnToMenu();
    }

    public void ReturnToMenu()
    {
        if (isFinishing) return;
        isFinishing = true;

        // Guarda el desbloqueo en el disco antes de regresar al menú
        PlayerPrefs.SetInt("JuegoCompletado", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(mainMenuSceneName);
    }
}