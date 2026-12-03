using UnityEngine;

public class ComputerWinAnimation : MonoBehaviour
{
    [Header("Movimiento de Celebración")]
    public float moveDistance = 45f; // Píxeles que se mueve de lado a lado
    public float tiltAngle = 3.5f;   // Ligera inclinación como baile
    public float speed = 10f;        // Velocidad del bamboleo

    private RectTransform rectTransform;
    private Vector2 initialPosition;
    private bool isCelebrating = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        initialPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        if (!isCelebrating) return;

        // Usa unscaledTime para seguir moviéndose aunque Time.timeScale sea 0
        float wave = Mathf.Sin(Time.unscaledTime * speed);

        Vector2 pos = initialPosition;
        pos.x += wave * moveDistance;
        rectTransform.anchoredPosition = pos;

        rectTransform.localRotation = Quaternion.Euler(0f, 0f, -wave * tiltAngle);
    }

    public void StartWinAnimation()
    {
        isCelebrating = true;
    }
}