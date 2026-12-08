using UnityEngine;
using UnityEngine.Events;

public class ObstacleHazard : MonoBehaviour
{
    public float spinSpeed = 0f; // Dat != 0 neu muon vat can tu xoay (vd: 90)
    public UnityEvent onHit;   
    public bool hideOnHit = true;
    private void Update()
    {
        if (Mathf.Abs(spinSpeed) > 0.1f)
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Lander ship = other.GetComponentInParent<Lander>();
        if (ship != null && ship.IsAlive && !ship.IsInvulnerable)
        {
            onHit?.Invoke();
            ship.TakeObstacleHit(hideOnHit ? gameObject : null);
        }
    }
}