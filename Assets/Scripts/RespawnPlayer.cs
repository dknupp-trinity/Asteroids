using UnityEngine;
using System.Collections;

public class RespawnPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // ...existing code...
    }
        public GameObject playerPrefab;
        private GameObject currentPlayer;

    public void Respawn()
    {
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
        }
        //Spawn at center of screen (0,0)
        currentPlayer = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        //Make player invincible for 3 seconds
        StartCoroutine(InvincibilityCoroutine(currentPlayer));
    }

    private IEnumerator InvincibilityCoroutine(GameObject player)
    {
        Collider2D col = player.GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
        var playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.SetInvincible(true);
        }
        yield return new WaitForSeconds(3f);
        if (col != null)
        {
            col.enabled = true;
        }
        if (playerController != null)
        {
            playerController.SetInvincible(false);
        }
    }
}
