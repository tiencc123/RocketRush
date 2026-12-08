using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Star : MonoBehaviour
{
    [SerializeField] private int Score;
    [SerializeField] private ParticleSystem PickupVisual;
    public int GetScore()
    {
        Instantiate(PickupVisual, transform.position, Quaternion.identity);
        return Score;
    }
}
