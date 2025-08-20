using UnityEngine;

public class DronePickupProximity : MonoBehaviour
{
    public Transform attachPoint;
    public string targetTag = "Pickup";
    public float pickupDistance = 10f;

    private GameObject carriedObject = null;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (carriedObject == null)
            {
                GameObject nearestBox = FindNearestBox();
                if (nearestBox != null)
                {
                    // Rigidbody'yi etkisizleþtir
                    Rigidbody rb = nearestBox.GetComponent<Rigidbody>();
                    if (rb != null)
                        rb.isKinematic = true;

                    // Collider'ý kapat
                    Collider col = nearestBox.GetComponent<Collider>();
                    if (col != null)
                        col.enabled = false;

                    // IÞIK KAPAT
                    Transform lightBeam = nearestBox.transform.Find("LightBeam");
                    if (lightBeam != null)
                        lightBeam.gameObject.SetActive(false);

                    // Kutuyu al
                    nearestBox.transform.SetParent(attachPoint);
                    nearestBox.transform.localPosition = Vector3.zero;

                    carriedObject = nearestBox;
                }
            }
            else
            {
                // Býrak
                carriedObject.transform.SetParent(null);

                Rigidbody rb = carriedObject.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.isKinematic = false;

                Collider col = carriedObject.GetComponent<Collider>();
                if (col != null)
                    col.enabled = true;

                // IÞIK TEKRAR AÇILMASIN (Ýstersen açarýz)

                carriedObject = null;
            }
        }
    }

    GameObject FindNearestBox()
    {
        GameObject[] pickups = GameObject.FindGameObjectsWithTag(targetTag);
        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject obj in pickups)
        {
            float dist = Vector3.Distance(transform.position, obj.transform.position);
            if (dist < pickupDistance && dist < minDist)
            {
                minDist = dist;
                nearest = obj;
            }
        }

        return nearest;
    }
}
