using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;          // Drone
    public Vector3 offset = new Vector3(0, 3, -6);
    public float rotationSpeed = 5f;

    float yaw = 0f;   // Yatay açý (saða-sola)
    float pitch = 10f; // Dikey açý (yukarý-aþaðý)

    void LateUpdate()
    {
        if (target == null) return;

        // Fare ile kamera açýsýný deðiþtir
        yaw += Input.GetAxis("Mouse X") * rotationSpeed;
        pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
        pitch = Mathf.Clamp(pitch, -20f, 80f); // Yukarý/aþaðý sýnýrlama

        // Dönüþ açýsýný hesapla
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = desiredPosition;
        transform.LookAt(target);
    }
}