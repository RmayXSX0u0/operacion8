using UnityEngine;

public class PopupAdManager : MonoBehaviour
{
    [Header("Prefab y Área de Aparición")]
    public PopupAdWindow popupPrefab;
    public RectTransform spawnArea; // Un panel invisible del tamaño de la pantalla del monitor
    public Sprite[] adSprites;      // Opcional: distintos diseños de anuncios retro

    [Header("Frecuencia y Límites")]
    public float minSpawnInterval = 9f;
    public float maxSpawnInterval = 16f;
    public int maxSimultaneousAds = 3;

    private float nextSpawnTimer;

    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        if (Time.timeScale == 0f || popupPrefab == null || spawnArea == null) return;

        nextSpawnTimer -= Time.deltaTime;

        if (nextSpawnTimer <= 0f)
        {
            if (spawnArea.childCount < maxSimultaneousAds)
            {
                SpawnPopup();
            }
            ResetTimer();
        }
    }

    private void ResetTimer()
    {
        nextSpawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    public void SpawnPopup()
    {
        PopupAdWindow ad = Instantiate(popupPrefab, spawnArea);
        RectTransform adRect = ad.GetComponent<RectTransform>();

        // Calcula límites para que el pop-up no se salga del monitor
        float halfAreaW = spawnArea.rect.width * 0.5f;
        float halfAreaH = spawnArea.rect.height * 0.5f;
        float halfAdW = adRect.rect.width * 0.5f;
        float halfAdH = adRect.rect.height * 0.5f;

        float maxX = Mathf.Max(0f, halfAreaW - halfAdW);
        float maxY = Mathf.Max(0f, halfAreaH - halfAdH);

        adRect.anchoredPosition = new Vector2(
            Random.Range(-maxX, maxX),
            Random.Range(-maxY, maxY)
        );

        Sprite chosenSprite = (adSprites != null && adSprites.Length > 0)
            ? adSprites[Random.Range(0, adSprites.Length)]
            : null;

        ad.Setup(chosenSprite);
    }
}