using UnityEngine;
using System.Collections;

 public class PlayerController : MonoBehaviour
{

    public float rotationSpeed = 180f;  //Degrees per second
    public float thrustSpeed = 5f;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public Transform firePoint;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // --- Rotation ---
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);

        // --- Thrust ---
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            rb.linearVelocity = transform.up * thrustSpeed;
        else
            rb.linearVelocity = Vector2.zero;

        // --- Shooting ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        // --- Manual Respawn ---
        if (Input.GetKeyDown(KeyCode.R))
        {
            RespawnPlayer respawner = Object.FindFirstObjectByType<RespawnPlayer>();
            if (respawner != null)
            {
                respawner.Respawn();
            }
            Destroy(gameObject);
        }
    }
    
    void Shoot()
    {
        // Spawn bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Give bullet velocity
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.linearVelocity = firePoint.up * bulletSpeed;
    }
    
    private bool isInvincible = false;

    public void SetInvincible(bool value)
    {
        isInvincible = value;
        if (isInvincible)
        {
            if (blinkCoroutine == null)
                blinkCoroutine = StartCoroutine(BlinkEffect());
        }
        else
        {
            if (blinkCoroutine != null)
            {
                StopCoroutine(blinkCoroutine);
                blinkCoroutine = null;
            }
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isInvincible) return;
        if (collision.collider.CompareTag("Asteroid"))
        {
            Debug.Log("Hit by asteroid");
            RespawnPlayer respawner = Object.FindFirstObjectByType<RespawnPlayer>();
            if (respawner != null)
            {
                respawner.Respawn();
            }
            Destroy(gameObject);
        }
    }

    private IEnumerator BlinkEffect()
    {
        while (isInvincible)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.15f);
        }
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }
}
