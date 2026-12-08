using UnityEngine;

public class PhaseBlinkPair : MonoBehaviour
{
    public SpriteRenderer leftRenderer;
    public Collider2D leftCollider;
    public SpriteRenderer rightRenderer;
    public Collider2D rightCollider;

    [Tooltip("Thoi gian moi nhip dao trang thai Trai / Phai (giay)")]
    public float switchInterval = 1.25f;

    [Tooltip("Do lech pha (giay) de cac hang rao chop lech nhip nhau")]
    public float phaseOffset = 0f;

    [Tooltip("Thoi gian nhay canh bao truoc khi dao ben (giay)")]
    public float warnLeadTime = 0.25f;

    private void Update()
    {
        if (switchInterval <= 0.05f) return;

        float doubleInterval = switchInterval * 2f;
        float t = Mathf.Repeat(Time.time + phaseOffset, doubleInterval);
        bool leftSolid = t < switchInterval;
        float timeUntilFlip = leftSolid ? (switchInterval - t) : (doubleInterval - t);
        bool aboutToFlip = warnLeadTime > 0f && timeUntilFlip <= warnLeadTime;

        SetHalf(leftRenderer, leftCollider, leftSolid, aboutToFlip);
        SetHalf(rightRenderer, rightCollider, !leftSolid, aboutToFlip);
    }

    private static void SetHalf(SpriteRenderer sr, Collider2D col, bool solid, bool aboutToFlip)
    {
        if (col != null) col.enabled = solid;
        if (sr == null) return;

        Color c = sr.color;
        if (solid)
        {
            c.a = 0.96f;
        }
        else if (aboutToFlip)
        {
            // Nhay nhe truoc khi kich hoat de nguoi choi kip ne
            c.a = (Mathf.FloorToInt(Time.time * 24f) % 2 == 0) ? 0.48f : 0.16f;
        }
        else
        {
            c.a = 0.16f;
        }
        sr.color = c;
    }
}
