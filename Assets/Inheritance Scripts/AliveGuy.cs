using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AliveGuy : Player
{
    void Awake()
    {
        GetRB();
        GetSR();
    }

    void Start()
    {

    }

    void Update()
    {
        PlayerMovement();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            hit = true;
            Debug.Log("Hit Player");
            /*
            if (spawnG)
            {
                spawnG = false;
                ghost.transform.position = GhostSpawn.spawnPosition;
            }
            */
        }
        if (collision.gameObject.tag == "Flag")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if (collision.gameObject.tag == "Checkpoint")
        {
            GameManager.startAtSpawn = false;
        }
    }
}
