using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using FMODUnity;

public class Lander : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float forwardSpeed = 12f;   // Tốc độ tự bay thẳng lên
    [SerializeField] private float strafeSpeed = 16f;    // Tốc độ lách sang 2 bên (A/D)
    [SerializeField] private float maxTiltAngle = 24f;   // Góc nghiêng thân tàu khi lách

    [SerializeField] private float fuel = 10f;
    [SerializeField] private float maxFuel = 45f;
    [SerializeField] private int lives = 3;
    [SerializeField] private GameObject engineVfx;
    [SerializeField] private ParticleSystem vachamPrefabs;
    [SerializeField] private ParticleSystem explosionPrefab;

    public EventReference star_pickEvent;
    public EventReference fuel_pickEvent;
    public EventReference va_chamEvent;
    public EventReference deathEvent;

    [SerializeField]private FMODUnity.StudioEventEmitter engineEmitter;

    private bool wasMoving;
    private float currentTilt;
    private bool isDead;

    public static Lander Instance { get; private set; }
    public bool IsAlive => !isDead && lives > 0;
    public bool IsInvulnerable => invulnTimer > 0f;

    private float speedMultiplier = 1f;
    private float externalVelocityX = 0f;
    private float invulnTimer = 0f;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true; 
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        engineVfx.SetActive(false);
        maxFuel = Mathf.Max(maxFuel, fuel);
    }
    private void Start()
    {
        engineEmitter.Play();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateFuel(fuel, maxFuel);
        }
    }
    // Start is called before the first frame update
    private void FixedUpdate()
    {
        if (isDead || Time.timeScale <= 0f) return;

        if (fuel <= 0f) return;
        ComsumeFuel(0.5f);


        float moveX = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX += 1f;

        float vy = forwardSpeed * speedMultiplier;
        float vx = moveX * strafeSpeed + externalVelocityX;

        externalVelocityX = Mathf.MoveTowards(externalVelocityX, 0f, 38f * Time.fixedDeltaTime);

        Vector2 nextPos = rb.position + new Vector2(vx, vy) * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        // Nghiêng
        float targetTilt = -moveX * maxTiltAngle;
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, 18f * Time.fixedDeltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, currentTilt);
    }
    private void Update()
    {
        bool isMoving = Time.timeScale > 0f && !isDead && lives > 0 && fuel > 0;

        if (isMoving && !wasMoving)
        {
            engineVfx.SetActive(true);
            engineEmitter.Play();
        }
        else if (!isMoving && wasMoving)
        {
            engineEmitter.Stop();
            engineVfx.SetActive(false);
        }

        wasMoving = isMoving;
        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.deltaTime;
            bool visible = (invulnTimer <= 0f) || (Mathf.FloorToInt(Time.time * 22f) % 2 == 0);
            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
            {
                sr.enabled = visible;
            }
        }
        if(fuel <= 0)
        {
            TriggerGameLose();
        }
}

    private void OnDisable()
    {
        if (engineEmitter != null)
        {
            engineEmitter.Stop();
        }

        wasMoving = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out Fuel fuelob))
        {
            RuntimeManager.PlayOneShot(fuel_pickEvent, transform.position);
            fuel = Mathf.Clamp(fuel + fuelob.Addfuel(), 0f, maxFuel);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateFuel(fuel, maxFuel);
            }
            Destroy(other.gameObject);
        }
        if(other.TryGetComponent(out Star star))
        {
            RuntimeManager.PlayOneShot(star_pickEvent, transform.position);
            GameManager.Instance.UpdateScore(star.GetScore());
            Destroy(other.gameObject);
        }
    }


    private void ComsumeFuel(float amount)
    {
        fuel = Mathf.Max(0f, fuel - amount * Time.deltaTime);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateFuel(fuel, maxFuel);
        }
    }
    private void PlayExplosion()
    {
        Instantiate(explosionPrefab,transform.position,Quaternion.identity);
    }

    private void HideShip()
    {
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
        {
            sprite.enabled = false;
        }

        engineVfx.SetActive(false);
    }
    private void TriggerGameLose()
    {
        isDead = true;
        HideShip();
        PlayExplosion();
        RuntimeManager.PlayOneShot(deathEvent, transform.position);
        GameManager.Instance.GameLose();
    }

    public void TakeObstacleHit(GameObject obstacleObj)
    {
        if (!IsAlive || invulnTimer > 0f) return;

        RuntimeManager.PlayOneShot(va_chamEvent, transform.position);
        Instantiate(vachamPrefabs,transform.position,Quaternion.identity);

        if (obstacleObj != null) obstacleObj.SetActive(false);
        lives -= 1;
        GameManager.Instance.UpdateLives(lives);

        if (lives <= 0)
        {
            TriggerGameLose();
        }
        else
        {
            invulnTimer = 1.35f;
        }
    }
      public void SetSpeedMultiplier(float mult)
    {
        speedMultiplier = mult;
    }
    public void SetShipScale(float scale)
    {
        transform.localScale = Vector3.one * scale;
    }
    public void WarpTo(Vector2 targetPos)
    {
        rb.position = targetPos;
        transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
        invulnTimer = Mathf.Max(invulnTimer, 0.4f);
    }
    public void AddForceX(float forceAccX)
    {
        externalVelocityX = Mathf.Clamp(externalVelocityX + forceAccX * Time.deltaTime, -14.5f, 14.5f);
    }
}
