using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    public GameObject asteroid2Prefab;
    public GameObject asteroid3Prefab;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float speed = Random.Range(1f, 4f);
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
            rb.linearVelocity = direction * speed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnHitByBullet()
    {
        string asteroidName = gameObject.name.Replace("(Clone)", "").Trim();
        if (asteroidName == "Asteroid 1" && asteroid2Prefab != null)
        {
            SplitAsteroid(asteroid2Prefab);
        }
        else if (asteroidName == "Asteroid 2" && asteroid3Prefab != null)
        {
            SplitAsteroid(asteroid3Prefab);
        }
        Destroy(gameObject);
    }

    private void SplitAsteroid(GameObject prefab)
    {
        for (int i = 0; i < 2; i++)
        {
            GameObject newAsteroid = Instantiate(prefab, transform.position, Quaternion.identity);
            Rigidbody2D rb = newAsteroid.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float speed = Random.Range(1f, 4f);
                float angle = Random.Range(0f, 360f);
                Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
                rb.linearVelocity = direction * speed;
            }
        }
    }
}
