using UnityEngine;
using UnityEngine.UI;

public class DropZoneManager : MonoBehaviour
{
    [Header("6 Adet DropZoneArea Script'li Obje")]
    public DropZoneArea[] dropZones;

    [Header("Spawnlanacak Prefab")]
    public Transform spawnPrefab;

    [Header("Skor Sistemi")]
    public int score = 0;
    public Text scoreText;

    private DropZoneArea selectedZone;
    private GameObject currentSpawned;
    private bool isFirstSpawnDone = false;

    void Start()
    {
        if (dropZones == null || dropZones.Length != 6)
        {
            Debug.LogError("DropZones dizisi 6 elemanlý olmalý!");
            return;
        }

        SelectRandomZone();
    }

    public void SelectRandomZone()
    {
        // Önceki alaný pasifleþtir
        if (selectedZone != null)
            selectedZone.IsActive = false;

        // Önceki objeyi yok et
        if (currentSpawned != null)
            Destroy(currentSpawned);

        // Yeni bölgeyi seç
        int idx = Random.Range(0, dropZones.Length);
        selectedZone = dropZones[idx];
        selectedZone.IsActive = true;

        Debug.Log($"Yeni aktif drop zone: {selectedZone.gameObject.name}");

        // Prefabý spawnla
        if (spawnPrefab != null)
        {
            currentSpawned = Instantiate(
                spawnPrefab.gameObject,
                selectedZone.transform.position,
                selectedZone.transform.rotation
            );

            // Ýlk spawn'dan sonrakilere puan ekle
            if (isFirstSpawnDone)
            {
                AddScore(100);
            }
            else
            {
                isFirstSpawnDone = true;
            }
        }
        else
        {
            Debug.LogWarning("Spawn prefab atanmadý!");
        }
    }

    void AddScore(int amount)
    {
        score += amount;

        if (scoreText != null)
        {
            scoreText.text = "Puan: " + score;
        }
        else
        {
            Debug.LogWarning("ScoreText atanmadý!");
        }
    }
}
