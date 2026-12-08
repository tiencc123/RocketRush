using UnityEngine;

public class OrbitCluster : MonoBehaviour
{
    [Tooltip("Toc do xoay (do/giay). Duong = nguoc chieu kim dong ho, Am = cung chieu kim dong ho")]
    public float angularSpeed = 68f;

    private void Update()
    {
        transform.Rotate(0f, 0f, angularSpeed * Time.deltaTime);
    }
}
