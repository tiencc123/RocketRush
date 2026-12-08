using UnityEngine;
using FMODUnity;

public class SpeedPortal : MonoBehaviour
{
    public float targetSpeedMultiplier = 1.35f;

    [SerializeField] private ParticleSystem passThroughVfx;
    [SerializeField] private Color defaultVfxColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private bool matchPortalColor = true;
    public EventReference portalPassSound;

    private bool used;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        Lander ship = other.GetComponentInParent<Lander>();
        if (ship == null || !ship.IsAlive) return;

        used = true;
        OnPortalHit(ship);
    }

    private void OnPortalHit(Lander ship)
    {
        ship.SetSpeedMultiplier(targetSpeedMultiplier);
        SpawnPassVfx(ship.transform.position);
        if (!portalPassSound.IsNull)
        {
            RuntimeManager.PlayOneShot(portalPassSound, ship.transform.position);
        }
    }

    private void SpawnPassVfx(Vector3 spawnPos)
    {
        if (passThroughVfx == null) return;

        ParticleSystem fx = Instantiate(passThroughVfx, spawnPos, Quaternion.identity);
        var main = fx.main;
        Color chosen = defaultVfxColor;
        if (matchPortalColor)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.color != Color.white)
            {
                chosen = sr.color;
            }
        }
        main.startColor = chosen;
        fx.Play();
    }
}
