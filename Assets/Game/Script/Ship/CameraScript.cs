using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public static CameraScript Instance;
    [SerializeField] private GameObject Player;
    private Vector3 Distance;
    // Start is called before the first frame update
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        Distance = transform.position - Player.transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 position = transform.position;

        position.y = Player.transform.position.y + Distance.y;

        transform.position = position;
    }
}
