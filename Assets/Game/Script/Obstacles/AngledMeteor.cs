using UnityEngine;

public class AngledMeteor : MonoBehaviour
{
    [Tooltip("Van toc lao cheo (vd: X=-3.5, Y=-10.5 lao tu tren phai xuong duoi trai; X=+3.5 lao nguoc lai)")]
    public Vector2 velocity = new Vector2(-3.5f, -10.5f);

    [Tooltip("Khoang cach theo truc Y de sao choi bat dau lao xuong khi tau bay toi gan")]
    public float triggerDistY = 22f;

    [Tooltip("Tu dong xoay dau sao choi va duoi lua theo dung huong velocity")]
    public bool alignToVelocity = true;

    private bool active;

    private void Start()
    {
        ApplyVelocityRotation();
    }

    private void OnValidate()
    {
        ApplyVelocityRotation();
    }

    private void Update()
    {
        if (!active)
        {
            Lander ship = Lander.Instance;
            if (ship != null && ship.IsAlive)
            {
                float dy = transform.position.y - ship.transform.position.y;
                if (dy > -2f && dy <= triggerDistY)
                {
                    active = true;
                    ApplyVelocityRotation();
                }
            }
            return;
        }

        transform.position += (Vector3)(velocity * Time.deltaTime);
    }

    private void ApplyVelocityRotation()
    {
        if (alignToVelocity && velocity.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg + 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
