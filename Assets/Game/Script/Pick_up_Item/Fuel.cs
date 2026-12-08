using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fuel : MonoBehaviour
{
    [SerializeField] private float fuelAmount = 5f;
    [SerializeField] private ParticleSystem PickUpVisual;
    public float Addfuel()
    {
        Instantiate(PickUpVisual, transform.position, Quaternion.identity);
        return fuelAmount;
    }

}
