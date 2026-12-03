using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(Button))]
public class JobApplication : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Textos de la Hoja")]
    public TMP_Text salaryText;
    public TMP_Text hoursText;
    public TMP_Text benefitsText;
    public TMP_Text timerText;
    public TMP_Text finePrintText; // Texto nuevo abajo para letras chiquitas


    [Header("Competencia (Gente viendo)")]
    public TMP_Text viewersText;          // Arrastra aquí el texto de "gente viendo" de tu prefab
    public int highViewersThreshold = 15; // A partir de cuántos baja al doble de velocidad
    public Color normalViewersColor = Color.black;
    public Color urgentViewersColor = new Color(0.85f, 0.25f, 0f, 1f);

    [Header("Letras Chiquitas (Hover)")]
    public float revealDelay = 0.45f; // Segundos con el mouse encima para leerla
    public Color hiddenTextColor = new Color(0.2f, 0.2f, 0.2f, 0.15f);
    public Color revealedTrapColor = new Color(0.8f, 0.1f, 0.1f, 1f);

    [Header("Animación UI")]
    public static bool IsGlobalTimeFrozen = false;
    public float hoverScale = 1.06f;
    public float animSpeed = 12f;
    private float timeSpeedMultiplier = 1f;
    private JobGameManager manager;
    private int pointsValue;
    private float timeRemaining;
    private bool isResolved;
    private bool isTrapJob;
    private string actualFinePrint;
    private float hoverTimer;
    private bool isHovering;
    private Vector3 targetScale = Vector3.one;

    private bool isRankSJob = false;
    private bool hasPlayedUrgentBeep = false;

    public void Initialize(
        JobGameManager gameManager,
        int salary,
        int hours,
        bool hasBenefits,
        JobRank rank,
        int rankPoints,
        float lifetime,
        bool isTrap = false,
        string finePrint = "")
    {
        isRankSJob = (rank == JobRank.S);
        hasPlayedUrgentBeep = false;
        manager = gameManager;
        pointsValue = rankPoints;
        timeRemaining = lifetime;
        isTrapJob = isTrap;
        actualFinePrint = finePrint;
        isResolved = false;
        hoverTimer = 0f;
        isHovering = false;

        if (salaryText != null) salaryText.text = $"${salary}";
        if (hoursText != null) hoursText.text = $"{hours} hrs";
        if (benefitsText != null) benefitsText.text = hasBenefits ? "Sí" : "No";

        // Si es oferta buena (A o S), tiene probabilidad de tener mucha competencia
        int viewers = (rank == JobRank.A || rank == JobRank.S)
            ? Random.Range(8, 32)
            : Random.Range(1, 14);

        timeSpeedMultiplier = (viewers >= highViewersThreshold) ? 2f : 1f;

        if (viewersText != null)
        {
            viewersText.text = $"{viewers} viendo";
            viewersText.color = (timeSpeedMultiplier > 1f) ? urgentViewersColor : normalViewersColor;
        }
        // Configurar letras chiquitas iniciales
        if (finePrintText != null)
        {
            if (isTrapJob)
            {
                finePrintText.text = "*Ver condiciones...";
                finePrintText.color = hiddenTextColor;
            }
            else
            {
                finePrintText.text = "";
            }
        }

        transform.localScale = Vector3.zero;
        targetScale = Vector3.one;

        Button btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(AcceptJob);
    }

    void Update()
    {
        if (!isResolved)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * animSpeed);
        }

        if (isResolved || Time.timeScale == 0f) return;

        // Temporizador de inspección con el mouse para revelar letras chiquitas
        if (isHovering && isTrapJob && finePrintText != null)
        {
            hoverTimer += Time.deltaTime;
            if (hoverTimer >= revealDelay)
            {
                finePrintText.text = actualFinePrint;
                finePrintText.color = revealedTrapColor;
            }
        }

        if (IsGlobalTimeFrozen) return;
        timeRemaining -= Time.deltaTime * timeSpeedMultiplier;

        if (timerText != null)
            timerText.text = $"{Mathf.CeilToInt(timeRemaining)}s";

        if (timeRemaining <= 0f)
        {
            isResolved = true;
            manager.OnJobExpired();
            StartCoroutine(ShrinkAndDestroy());
        }
        if (isRankSJob && !hasPlayedUrgentBeep && timeRemaining <= 3f && timeRemaining > 0f)
        {
            hasPlayedUrgentBeep = true;
            if (RetroAudioManager.Instance != null)
                RetroAudioManager.Instance.PlayUrgentBeep();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isResolved || Time.timeScale == 0f) return;

        isHovering = true;
        targetScale = Vector3.one * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isResolved) return;

        isHovering = false;
        hoverTimer = 0f;
        targetScale = Vector3.one;

        // Vuelve a ocultarse si quitas el mouse
        if (isTrapJob && finePrintText != null)
        {
            finePrintText.text = "*Ver condiciones...";
            finePrintText.color = hiddenTextColor;
        }
    }

    private void AcceptJob()
    {
        if (isResolved || Time.timeScale == 0f) return;

        isResolved = true;
        manager.OnJobAccepted(pointsValue);
        StartCoroutine(ShrinkAndDestroy());
    }

    private IEnumerator ShrinkAndDestroy()
    {
        while (transform.localScale.x > 0.05f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * (animSpeed * 1.5f));
            yield return null;
        }
        Destroy(gameObject);
    }
}