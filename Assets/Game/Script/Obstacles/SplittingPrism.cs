using UnityEngine;

public class SplittingPrism : MonoBehaviour
{
    public Transform leftShard;
    public Transform rightShard;

    [Tooltip("Khoang cach moi manh truot sang 2 ben khi tach doi")]
    public float splitDistance = 2.6f;

    [Tooltip("Khoang cach theo truc Y de kich hoat tach doi khi tau bay toi gan")]
    public float triggerDistanceY = 12f;

    [Tooltip("Toc do tach doi (cang cao tach cang nhanh)")]
    public float splitSpeed = 2.8f;

    [Tooltip("Prefab Particle System no manh bang khi tach doi (tuy chon)")]
    public ParticleSystem splitVfxPrefab;

    private bool splitTriggered;
    private float progress;

    private void Update()
    {
        Lander ship = Lander.Instance;
        if (ship == null || !ship.IsAlive) return;

        float dy = transform.position.y - ship.transform.position.y;
        if (!splitTriggered && dy > -2f && dy <= triggerDistanceY)
        {
            splitTriggered = true;
            if (splitVfxPrefab != null)
            {
                ParticleSystem vfx = Instantiate(splitVfxPrefab, transform.position, Quaternion.identity);
                vfx.Play();
            }
        }

        if (splitTriggered && progress < 1f)
        {
            progress = Mathf.MoveTowards(progress, 1f, splitSpeed * Time.deltaTime);
            float dx = Mathf.SmoothStep(0f, splitDistance, progress);
            if (leftShard != null) leftShard.localPosition = new Vector3(-dx, 0f, 0f);
            if (rightShard != null) rightShard.localPosition = new Vector3(dx, 0f, 0f);
        }
    }
}
