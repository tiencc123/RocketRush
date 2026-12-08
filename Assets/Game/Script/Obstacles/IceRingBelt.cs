using UnityEngine;

public class IceRingBelt : MonoBehaviour
{
    public Transform[] segments;
    [Tooltip("Toc do truot ngang. Duong = truot sang Phai | Am = truot sang Trai")]
    public float slideSpeed = 3.8f;
    [Tooltip("Nua chieu dai vong lap truot (nen lon hon nua man hinh de khong bi nhay hinh)")]
    public float wrapHalfSpan = 8.0f;

    private void Update()
    {
        if (segments == null) return;
        float span = wrapHalfSpan * 2f;
        foreach (Transform seg in segments)
        {
            if (seg == null || !seg.gameObject.activeSelf) continue;
            Vector3 lp = seg.localPosition;
            lp.x += slideSpeed * Time.deltaTime;
            if (slideSpeed > 0f && lp.x > wrapHalfSpan) lp.x -= span;
            else if (slideSpeed < 0f && lp.x < -wrapHalfSpan) lp.x += span;
            seg.localPosition = lp;
        }
    }
}
