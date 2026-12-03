using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public enum JobRank { C, B, A, S }
public class JobGameManager : MonoBehaviour
{
    public ComputerWinAnimation computerAnimation;
    [Header("Reglas del Juego")]
    public int startPoints = 15;
    public int winPoints = 40;
    public int losePoints = 0;
    public int initialBatchSize = 30;

    [Header("Ofertas Trampa (Letras Chiquitas)")]
    [Range(0f, 1f)]
    public float trapChanceOnGoodJobs = 0.35f; // 35% de probabilidad en ofertas A o S
    public int trapPenaltyPoints = -10;
    public string[] trapClauses = new string[]
    {
    "*Pago 100% en vales de despensa",
    "*Disponibilidad obligatoria en domingo",
    "*Horas extra sin goce de sueldo",
    "*Contrato de prueba sin paga",
    "*Debes traer tu propia computadora"
    };

    [Header("Tiempo de vida de solicitudes (segundos)")]
    public float minLifetime = 10f;
    public float maxLifetime = 30f;

    [Header("Fórmula - Sueldo (50 a 1000)")]
    public int salaryLowMax = 350;
    public int salaryMidMax = 600;
    public int salaryHighMax = 800;

    [Header("Fórmula - Horas (6 a 16)")]
    public int hoursBestMax = 8;
    public int hoursGoodMax = 10;
    public int hoursBadMax = 12;

    [Header("Fórmula - Prestaciones")]
    public int benefitsYesScore = 5;
    public int benefitsNoScore = -5;

    [Header("Umbrales de Clase (suma interna)")]
    public int rankSMinScore = 15;
    public int rankAMinScore = 5;
    public int rankBMinScore = -5;

    [Header("Puntos que otorga cada Clase a la barra")]
    public int rankSPoints = 10;
    public int rankAPoints = 5;
    public int rankBPoints = -5;
    public int rankCPoints = -10;

    [Header("Rachas Visuales (A y S)")]
    public StreakBadgeUI streakBadge;       // Arrastra aquí tu recuadro blanco
    public int streakForRankA = 2;          // Aciertos seguidos para Racha A
    public int streakForRankS = 4;          // Aciertos seguidos para Racha S
    public int bonusPointsRankA = 2;        // Puntos extra en Racha A
    public int bonusPointsRankS = 5;        // Puntos extra en Racha S
    public float freezeDurationRankS = 4f;  // Segundos de congelación al llegar a S

    private int currentStreak = 0;
    private Coroutine freezeCoroutine;

    [Header("Pantallas y Escena Siguiente")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Transición a Créditos")]
    public string creditsSceneName = "Credits";
    public float delayBeforeCredits = 3.5f;

    [Header("Referencias UI y Prefab")]
    public JobApplication jobPrefab;
    public Transform gridContent;
    public Slider scoreBar;
    public TMP_Text scoreText;

    private int currentPoints;
    private int activeJobs;
    private bool isGameOver;

    void Start()
    {
        Time.timeScale = 1f;
        currentPoints = startPoints;
        isGameOver = false;

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (scoreBar != null)
        {
            scoreBar.minValue = losePoints;
            scoreBar.maxValue = winPoints;
        }
        currentStreak = 0;
        JobApplication.IsGlobalTimeFrozen = false;
        if (streakBadge != null) streakBadge.SetStreakState(0);

        UpdateScoreUI();
        SpawnBatch(initialBatchSize);
    }

    public void SpawnBatch(int count)
    {
        for (int i = 0; i < count; i++)
        {
            JobApplication job = Instantiate(jobPrefab, gridContent);
            int salary = Random.Range(50, 1001);
            int hours = Random.Range(6, 17);
            bool hasBenefits = Random.value > 0.5f;
            float lifetime = Random.Range(minLifetime, maxLifetime);

            JobRank rank = CalculateRank(salary, hours, hasBenefits);
            int pointsValue = GetPointsForRank(rank);

            // Revisar si una oferta buena (A o S) es trampa
            bool isTrap = false;
            string finePrint = "";

            if ((rank == JobRank.A || rank == JobRank.S) && Random.value < trapChanceOnGoodJobs && trapClauses.Length > 0)
            {
                isTrap = true;
                pointsValue = trapPenaltyPoints;
                finePrint = trapClauses[Random.Range(0, trapClauses.Length)];
            }

            job.Initialize(this, salary, hours, hasBenefits, rank, pointsValue, lifetime, isTrap, finePrint);
            activeJobs++;
        }
    }

    public JobRank CalculateRank(int salary, int hours, bool hasBenefits)
    {
        int score = 0;

        // Sueldo
        if (salary <= salaryLowMax) score += -10;
        else if (salary <= salaryMidMax) score += -5;
        else if (salary <= salaryHighMax) score += 5;
        else score += 10;

        // Horas
        if (hours <= hoursBestMax) score += 10;
        else if (hours <= hoursGoodMax) score += 5;
        else if (hours <= hoursBadMax) score += -5;
        else score += -10;

        // Prestaciones
        score += hasBenefits ? benefitsYesScore : benefitsNoScore;

        if (score >= rankSMinScore) return JobRank.S;
        if (score >= rankAMinScore) return JobRank.A;
        if (score >= rankBMinScore) return JobRank.B;
        return JobRank.C;
    }

    public int GetPointsForRank(JobRank rank)
    {
        switch (rank)
        {
            case JobRank.S: return rankSPoints;
            case JobRank.A: return rankAPoints;
            case JobRank.B: return rankBPoints;
            default: return rankCPoints;
        }
    }

    public void OnJobAccepted(int points)
    {
        if (isGameOver) return;

        activeJobs--;

        if (points > 0)
        {
            currentStreak++;
            if (RetroAudioManager.Instance != null) RetroAudioManager.Instance.PlayAcceptGood();
            if (currentStreak >= streakForRankS)
            {
                points += bonusPointsRankS;
                if (streakBadge != null) streakBadge.SetStreakState(2); // Activa S (sacudida rápida)

                if (freezeCoroutine != null) StopCoroutine(freezeCoroutine);
                freezeCoroutine = StartCoroutine(FreezeTimersRoutine());
                if (RetroAudioManager.Instance != null)
                    RetroAudioManager.Instance.PlayAcceptGood();
            }
            else if (currentStreak >= streakForRankA)
            {
                if (RetroAudioManager.Instance != null) RetroAudioManager.Instance.PlayError();
                points += bonusPointsRankA;
                if (streakBadge != null) streakBadge.SetStreakState(1); // Activa A (sacudida normal)
                if (RetroAudioManager.Instance != null)
                    RetroAudioManager.Instance.PlayStreakUp();
                if (RetroAudioManager.Instance != null)
                    RetroAudioManager.Instance.PlayError();
            }
        }
        else
        {
            // Pierde la racha al aceptar oferta mala o trampa
            currentStreak = 0;
            if (streakBadge != null) streakBadge.SetStreakState(0);
        }
        UpdateMusicIntensity();
        CheckEndConditions();
        currentPoints = Mathf.Clamp(currentPoints + points, losePoints, winPoints);
        UpdateScoreUI();
        CheckEndConditions();
    }

    private IEnumerator FreezeTimersRoutine()
    {
        JobApplication.IsGlobalTimeFrozen = true;
        yield return new WaitForSeconds(freezeDurationRankS);
        JobApplication.IsGlobalTimeFrozen = false;
    }

    public void OnJobExpired()
    {
        if (isGameOver) return;
        UpdateMusicIntensity();
        CheckEndConditions();
        activeJobs--;
        CheckEndConditions();
    }

    private void UpdateScoreUI()
    {
        if (scoreBar != null) scoreBar.value = currentPoints;
        if (scoreText != null) scoreText.text = $"{currentPoints} / {winPoints}";
    }

    private void CheckEndConditions()
    {
        if (isGameOver) return;

        if (currentPoints >= winPoints)
        {
            isGameOver = true;

            if (RetroAudioManager.Instance != null)
            {
                RetroAudioManager.Instance.StopMusic(); // Detiene la música de fondo
                RetroAudioManager.Instance.PlayWin();   // Suena la fanfarria de victoria
            }

            StartCoroutine(WinSequenceRoutine());
        }
        else if (currentPoints <= losePoints || activeJobs <= 0)
        {
            isGameOver = true;

            if (RetroAudioManager.Instance != null)
            {
                RetroAudioManager.Instance.StopMusic(); // Detiene la música de fondo
                RetroAudioManager.Instance.PlayLose();  // Suena el efecto de derrota
            }

            if (losePanel != null) losePanel.SetActive(true);
        }
    }


    public void RestartGame()
    {
        Time.timeScale = 1f; // Restaura el tiempo normal antes de recargar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateMusicIntensity()
    {
        if (RetroAudioManager.Instance == null) return;

        bool isDangerZone = currentPoints <= 10;
        bool isRankSStreak = currentStreak >= streakForRankS;

        RetroAudioManager.Instance.SetFranticMusic(isDangerZone || isRankSStreak);
    }
    private IEnumerator WinSequenceRoutine()
    {
        // Activa tu panel o animación de victoria de la computadora
        if (winPanel != null) winPanel.SetActive(true);

        // Espera 3.5 segundos en tiempo real (funciona aunque Time.timeScale sea 0)
        yield return new WaitForSecondsRealtime(delayBeforeCredits);

        // Asegura que el tiempo esté normal y carga los créditos
        Time.timeScale = 1f;
        SceneManager.LoadScene(creditsSceneName);
    }


}