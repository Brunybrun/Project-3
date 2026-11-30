using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AliveGuy : Player
{
    void Awake()
    {
        GetRB();
        GetSR();
        GetAnim();
    }

    void Start()
    {

    }

    void Update()
    {
        if (State == PlayerState.Idle || State == PlayerState.Moving)
        {
            PlayerMovement();
        }
        else if (State == PlayerState.Dead)
        {
            DeadPlayerMovement();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            SetState(PlayerState.Dead);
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
