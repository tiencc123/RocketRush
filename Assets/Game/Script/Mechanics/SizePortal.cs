using UnityEngine;
using FMODUnity;

public class SizePortal : MonoBehaviour
{
    [Tooltip("0.56 = Thu nho Mini | 1.42 = Phong to Giant | 1.0 = Kich thuoc chuan")]
    public float targetShipScale = 0.56f;

    [Header("Hieu ung Particle khi tau bien doi kich thuoc")]
    [SerializeField] private ParticleSystem passThroughVfx;
    [SerializeField] private Color defaultVfxColor = new Color(0.88f, 0.38f, 1f, 1f);
    [Tooltip("Tu dong nhuom mau Particle theo mau SpriteRenderer neu ban doi mau cong")]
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
        ship.SetShipScale(targetShipScale);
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
