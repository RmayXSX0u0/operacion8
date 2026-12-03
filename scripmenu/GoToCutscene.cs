using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GoToCutscene : MonoBehaviour
{
    [Header("Nombre exacto de la escena de cinemática")]
    public string cutsceneSceneName = "IntroCutscene";

    void Start()
    {
        // Si pones este script directo en el botón, se conecta solo
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(LoadCutscene);
    }

    public void LoadCutscene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(cutsceneSceneName);
    }
}