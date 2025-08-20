using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerVena : MonoBehaviour
{
    public float rotationSpeed = 10000f; // Saniyede dönüþ hýzý

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, 1) * rotationSpeed * Time.deltaTime, Space.Self);

    }
}