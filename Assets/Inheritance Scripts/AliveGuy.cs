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

    

    void Update()
    {
        if (GetState() == PlayerState.Idle || GetState() == PlayerState.Moving)
        {
            PlayerMovement();
        }
        else if (GetState() == PlayerState.Dead)
        {
            DeadPlayerMovement();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            SetState(PlayerState.Dead);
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
