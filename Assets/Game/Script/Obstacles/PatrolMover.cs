using UnityEngine;

public class PatrolMover : MonoBehaviour
{
    public Vector2 offset = new Vector2(6f, 0f);
    public float speed = 2.2f;
    public float phase = 0f;
    private Vector3 origin;

    private void Start() => origin = transform.position;

    private void Update()
    {
        transform.position = origin + (Vector3)(offset * Mathf.Sin(Time.time * speed + phase));
    }
}
