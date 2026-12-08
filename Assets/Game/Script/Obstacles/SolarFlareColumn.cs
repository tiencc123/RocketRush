using UnityEngine;

public class SolarFlareColumn : MonoBehaviour
{
    public SpriteRenderer flareRenderer;
    public Collider2D flareCollider;

    [Tooltip("Tong chu ky 1 dot (giay): 0..0.75 canh bao | 0.75..1.75 bung lua | con lai tat")]
    public float cycle = 2.5f;

    [Tooltip("Do lech pha (giay) de cac cot lua bung lech nhip nhau")]
    public float phaseOffset = 0f;

    private void Update()
    {
        if (cycle <= 0.05f) return;

        float t = Mathf.Repeat(Time.time + phaseOffset, cycle);
        bool warn = t < 0.75f;
        bool fire = t >= 0.75f && t < 1.75f;

        if (flareCollider != null) flareCollider.enabled = fire;
        if (flareRenderer == null) return;

        if (fire)
        {
            flareRenderer.enabled = true;
            flareRenderer.color = Color.white;
        }
        else if (warn)
        {
            flareRenderer.enabled = Mathf.FloorToInt(Time.time * 22f) % 2 == 0;
            flareRenderer.color = new Color(1f, 0.92f, 0.35f, 0.35f);
        }
        else
        {
            flareRenderer.enabled = false;
        }
    }
}
