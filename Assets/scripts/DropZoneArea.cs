using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DropZoneArea : MonoBehaviour
{
    [HideInInspector]
    public bool IsActive = false;

    private void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Sadece seçili zone’da çalýþ
        if (!IsActive) return;

        // Obje “Box” tag’li mi?
        if (other.CompareTag("Pickup"))
        {
            Debug.Log($"Pickup '{other.name}' seçili bölgeye býrakýldý. Yok ediliyor.");
            Destroy(other.gameObject);

            // Ýstersen bir sonraki zone’u seç:
            FindObjectOfType<DropZoneManager>()
                .SelectRandomZone();
        }
    }
  
}