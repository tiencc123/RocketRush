using UnityEngine;
using FMODUnity;

public class WarpPortal : MonoBehaviour
{
    public Transform exitTarget;

    [SerializeField] private ParticleSystem warpVfx;
    [SerializeField] private Color entryVfxColor = new Color(0.2f, 0.88f, 1f, 1f);
    [SerializeField] private Color exitVfxColor = new Color(1f, 0.58f, 0.17f, 1f);
    public EventReference portalPassSound;

    private bool used;

    private void Update() => transform.Rotate(0f, 0f, 90f * Time.deltaTime);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used || exitTarget == null) return;
        Lander ship = other.GetComponentInParent<Lander>();
        if (ship == null || !ship.IsAlive) return;

        used = true;
        OnPortalHit(ship);
    }

    private void OnPortalHit(Lander ship)
    {
        if (!portalPassSound.IsNull)
        {
            RuntimeManager.PlayOneShot(portalPassSound, transform.position);
        }
        SpawnWarpBurst(transform.position, entryVfxColor);
        ship.WarpTo(exitTarget.position);
        SpawnWarpBurst(exitTarget.position, exitVfxColor);
    }

    private void SpawnWarpBurst(Vector3 pos, Color tint)
    {
        if (warpVfx == null) return;
        ParticleSystem fx = Instantiate(warpVfx, pos, Quaternion.identity);
        var main = fx.main;
        main.startColor = tint;
        fx.Play();
    }
}
