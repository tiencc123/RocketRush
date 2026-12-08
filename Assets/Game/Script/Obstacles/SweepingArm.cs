using UnityEngine;

public class SweepingArm : MonoBehaviour
{
    [Tooltip("Goc goc ban dau: 0 = quet sang Phai | 180 = quet sang Trai | -90 = con lac treo doc")]
    public float baseAngle = 0f;

    [Tooltip("Bien do quet toi da moi ben (do)")]
    public float maxAngle = 32f;

    [Tooltip("Toc do quet qua lai")]
    public float sweepSpeed = 2.0f;

    [Tooltip("Do lech pha ban dau (radian)")]
    public float phase = 0f;

    private void OnValidate()
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
    }

    private void Update()
    {
        float ang = baseAngle + Mathf.Sin(Time.time * sweepSpeed + phase) * maxAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, ang);
    }
}
