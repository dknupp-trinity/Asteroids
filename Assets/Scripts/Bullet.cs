using UnityEngine;

public class Bullet : MonoBehaviour
{
    
    
    public float lifespan = 5f;  //Delete bullet after 5 seconds


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifespan);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Asteroid"))
        {
            AsteroidController asteroid = collision.collider.GetComponent<AsteroidController>();
            if (asteroid != null)
            {
                asteroid.OnHitByBullet();
            }
            Destroy(gameObject);
        }
    }

}
