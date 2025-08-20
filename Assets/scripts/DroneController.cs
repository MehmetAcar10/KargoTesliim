using UnityEngine;

public class DroneController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float verticalSpeed = 3f;
    public float rotationSpeed = 100f;


    void Update()
    {
        // Saða/sola hareket (W/S)
        float sideways = 0f;
        if (Input.GetKey(KeyCode.S))
            sideways = 1f;
        else if (Input.GetKey(KeyCode.W))
            sideways = -1f;

        // Ýleri/geri hareket (Shift/Ctrl)
        float forwardBackward = 0f;
        if (Input.GetKey(KeyCode.LeftShift))
            forwardBackward = 1f;
        else if (Input.GetKey(KeyCode.LeftControl))
            forwardBackward = -1f;

        // Hareket vektörü: X=sideways, Y=0, Z=forwardBackward
        Vector3 move = new Vector3(sideways * moveSpeed, 0, forwardBackward * moveSpeed);
        transform.Translate(move * Time.deltaTime, Space.Self);

        // D/A ile Z ekseninde dönme
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }
}