using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn Edilecek Prefab (Tag: Pickup)")]
    [Tooltip("Spawnlamak istediğin prefab’ın Tag’i 'Pickup' olmalı.")]
    public GameObject prefabToSpawn;

    [Header("6 Spawn Noktası")]
    [Tooltip("Sahnedeki 6 noktanın Transform’unu sırayla ata.")]
    public Transform[] spawnPoints = new Transform[6];

    [Header("Silinecek Tag")]
    [Tooltip("Destroy() ile yok edilecek objenin tag’i.")]
    public string boxTag = "Pickup";
    private bool hasSpawnedBox = false;

    // Son instantiate edilen box referansı (isteğe bağlı)
    [HideInInspector]
    public GameObject currentBox;



    private void Update()
    {
        // Eğer sahnede hiç Box tag'li obje yoksa ve hâlâ spawn edilmediyse...
        if (!GameObject.FindGameObjectWithTag(boxTag) && !hasSpawnedBox)
        {
            SpawnBox();
            hasSpawnedBox = true;
        }

        // Eğer sahnede bir Box varsa, yeniden spawn edilmesine izin verme
        if (GameObject.FindGameObjectWithTag(boxTag) && hasSpawnedBox)
        {
            hasSpawnedBox = false;
        }
    }


    private void Start()
    {
        // Oyun başında otomatik spawn
        SpawnBox();
    }

    /// <summary>
    /// Prefab’ı spawnPoints dizisinden rastgele birine instantiate eder.
    /// </summary>
    public void SpawnBox()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogError("SpawnManager: prefabToSpawn atanmamış!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length != 6)
        {
            Debug.LogError("SpawnManager: spawnPoints dizisi 6 elemanlı olmalı!");
            return;
        }

        int idx = Random.Range(0, spawnPoints.Length);
        Transform point = spawnPoints[idx];

        currentBox = Instantiate(
            prefabToSpawn,
            point.position,
            point.rotation
        );
    }

    /// <summary>
    /// Sahnedeki ilk boxTag etiketli objeyi bulup Destroy eder.
    /// </summary>
    public void DestroyTaggedBox()
    {
        GameObject box = GameObject.FindGameObjectWithTag(boxTag);
        if (box != null)
        {

            Destroy(box);
            SpawnBox(); // <-- Yeni box spawn et
        }
        else
        {
            Debug.LogWarning($"SpawnManager: Sahnede '{boxTag}' tag'li obje bulunamadı.");
        }



    }




}