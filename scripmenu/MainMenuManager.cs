using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private const string UNLOCK_KEY = "JuegoCompletado";

    [Header("Botones Principales")]
    public Button startButton;           // 1. Inicio
    public Button settingsButton;        // 2. Ajustes
    public Button quitButton;            // 3. Salir
    public Button levelSelectButton;     // 4. Botón Selector de Niveles (arrastra el Button directo)

    [Header("Paneles Emergentes")]
    public GameObject settingsPanel;
    public GameObject levelSelectPanel;
    public Slider volumeSlider;

    [Header("Nombres de Escenas")]
    public string cutsceneSceneName = "IntroCutscene";

    void Start()
    {
        Time.timeScale = 1f;

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);

        // Conectar botones
        if (startButton != null) startButton.onClick.AddListener(StartGame);
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);

        if (levelSelectButton != null)
            levelSelectButton.onClick.AddListener(OpenLevelSelect);

        // Cargar volumen
        if (volumeSlider != null)
        {
            float savedVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
            volumeSlider.value = savedVol;
            AudioListener.volume = savedVol;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        RefreshLevelSelectUnlock();
    }

    public void RefreshLevelSelectUnlock()
    {
        // 0 = No ha terminado el juego (oculto), 1 = Ya lo terminó (visible y activo)
        bool isUnlocked = PlayerPrefs.GetInt(UNLOCK_KEY, 0) == 1;

        if (levelSelectButton != null)
        {
            levelSelectButton.gameObject.SetActive(isUnlocked);
            levelSelectButton.interactable = isUnlocked;
        }
    }

    // Haz clic derecho sobre el título "Main Menu Manager" en el Inspector -> "Reiniciar Progreso" para probar desde cero
    [ContextMenu("Reiniciar Progreso (Bloquear Niveles)")]
    public void ResetProgress()
    {
        PlayerPrefs.SetInt(UNLOCK_KEY, 0);
        PlayerPrefs.Save();
        RefreshLevelSelectUnlock();
        Debug.Log("Progreso reiniciado: Botón de niveles oculto.");
    }

    public void StartGame() => SceneManager.LoadScene(cutsceneSceneName);
    public void OpenSettings() { if (settingsPanel != null) settingsPanel.SetActive(true); }
    public void CloseSettings() { if (settingsPanel != null) settingsPanel.SetActive(false); }
    public void OpenLevelSelect() { if (levelSelectPanel != null) levelSelectPanel.SetActive(true); }
    public void CloseLevelSelect() { if (levelSelectPanel != null) levelSelectPanel.SetActive(false); }
    public void LoadSpecificLevel(string sceneName) => SceneManager.LoadScene(sceneName);

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}