using UnityEngine;

public class SlidingAirlock : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;
    public float closedCenterGap = 2.6f;
    public float openCenterGap = 9.0f;
    public float cycleSpeed = 2.4f;
    public float phaseOffset = 0f;

    private float leftHalfWidth = 5.5f;
    private float rightHalfWidth = 5.5f;

    private void Awake()
    {
        CacheDoorHalfWidths();
    }

    private void OnValidate()
    {
        CacheDoorHalfWidths();
    }

    private void CacheDoorHalfWidths()
    {
        leftHalfWidth = MeasureDoorHalfWidth(leftDoor);
        rightHalfWidth = MeasureDoorHalfWidth(rightDoor);
    }

    private static float MeasureDoorHalfWidth(Transform door)
    {
        if (door == null) return 5.5f;
        SpriteRenderer sr = door.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            float width = (sr.drawMode != SpriteDrawMode.Simple)
                ? sr.size.x
                : (sr.sprite != null ? sr.sprite.bounds.size.x : 11f);
            return width * Mathf.Abs(door.localScale.x) * 0.5f;
        }
        return 5.5f;
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.time * cycleSpeed + phaseOffset) + 1f) * 0.5f;
        float halfGap = Mathf.Max(0f, Mathf.Lerp(closedCenterGap, openCenterGap, Mathf.SmoothStep(0f, 1f, t)));

        if (leftDoor != null)
            leftDoor.localPosition = new Vector3(-halfGap - leftHalfWidth, 0f, 0f);
        if (rightDoor != null)
            rightDoor.localPosition = new Vector3(halfGap + rightHalfWidth, 0f, 0f);
    }
}
