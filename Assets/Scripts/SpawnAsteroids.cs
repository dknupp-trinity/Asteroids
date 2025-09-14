using UnityEngine;

public class SpawnAsteroids : MonoBehaviour
{
    public GameObject asteroid1Prefab;
    public GameObject asteroid2Prefab;
    public GameObject asteroid3Prefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SpawnAsteroid(asteroid1Prefab);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SpawnAsteroid(asteroid2Prefab);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SpawnAsteroid(asteroid3Prefab);
        }
    }

    void SpawnAsteroid(GameObject prefab)
    {
        Vector2 pos = GetRandomPosition();
        Instantiate(prefab, pos, Quaternion.identity);
    }

    Vector2 GetRandomPosition()
    {
        float x, y;
        do
        {
            x = Random.Range(-9f, 9f);
            y = Random.Range(-9f, 9f);
        } while (Mathf.Abs(x) < 2f && Mathf.Abs(y) < 2f);
        return new Vector2(x, y);
    }
}
