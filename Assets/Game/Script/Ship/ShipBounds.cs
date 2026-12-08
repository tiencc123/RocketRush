using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ShipBounds : MonoBehaviour
{
    [SerializeField] private float minX = -2.5f; // Mép trái
    [SerializeField] private float maxX = 2.5f;  // Mép phải

    void LateUpdate()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);

        transform.position = position;
    }
}
