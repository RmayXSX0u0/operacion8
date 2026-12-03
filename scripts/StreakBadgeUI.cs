using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class StreakBadgeUI : MonoBehaviour
{
    [Header("Imágenes de Racha (Sprites)")]
    public Sprite spriteRankA;
    public Sprite spriteRankS;
    public bool hideWhenNoStreak = true;

    [Header("Configuración de Sacudida - Rango A")]
    public float shakeSpeedA = 28f;
    public float shakeIntensityA = 5f;
    public float tiltAngleA = 4f;

    [Header("Configuración de Sacudida - Rango S")]
    public float shakeSpeedS = 55f;
    public float shakeIntensityS = 9f;
    public float tiltAngleS = 8f;

    private Image badgeImage;
    private RectTransform rectTransform;
    private Vector2 basePosition;
    private int currentTier = 0;
    private bool isInitialized = false;

    private void EnsureInitialized()
    {
        if (isInitialized) return;

        badgeImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
            basePosition = rectTransform.anchoredPosition;

        isInitialized = true;
    }

    void Awake()
    {
        EnsureInitialized();
    }

    void Start()
    {
        SetStreakState(currentTier);
    }

    void Update()
    {
        if (!isInitialized) return;

        if (currentTier == 0 || Time.timeScale == 0f)
        {
            rectTransform.anchoredPosition = basePosition;
            rectTransform.localRotation = Quaternion.identity;
            return;
        }

        float speed = (currentTier == 2) ? shakeSpeedS : shakeSpeedA;
        float intensity = (currentTier == 2) ? shakeIntensityS : shakeIntensityA;
        float tilt = (currentTier == 2) ? tiltAngleS : tiltAngleA;

        float offsetX = Mathf.Sin(Time.time * speed) * intensity;
        float offsetY = Mathf.Cos(Time.time * speed * 1.3f) * (intensity * 0.7f);
        float rotZ = Mathf.Sin(Time.time * speed * 0.9f) * tilt;

        rectTransform.anchoredPosition = basePosition + new Vector2(offsetX, offsetY);
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
    }

    public void SetStreakState(int tier)
    {
        EnsureInitialized();
        currentTier = tier;

        if (tier == 0)
        {
            rectTransform.anchoredPosition = basePosition;
            rectTransform.localRotation = Quaternion.identity;
            if (hideWhenNoStreak && badgeImage != null)
                badgeImage.enabled = false;
        }
        else if (tier == 1)
        {
            if (badgeImage != null)
            {
                badgeImage.enabled = true;
                if (spriteRankA != null) badgeImage.sprite = spriteRankA;
            }
            rectTransform.localScale = Vector3.one * 1.15f;
        }
        else if (tier >= 2)
        {
            if (badgeImage != null)
            {
                badgeImage.enabled = true;
                if (spriteRankS != null) badgeImage.sprite = spriteRankS;
            }
            rectTransform.localScale = Vector3.one * 1.25f;
        }
    }

    void LateUpdate()
    {
        if (isInitialized && rectTransform.localScale != Vector3.one)
        {
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, Vector3.one, Time.deltaTime * 12f);
        }
    }
}