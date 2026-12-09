using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AliveGuy : Player
{
    private Rigidbody2D PRB;
    private SpriteRenderer PSR;
    private Animator guyAnim;
    private List<InputAction> Inputs = new List<InputAction>();
    private float pSpeed;

    public void Awake()
    {
        aliveGuyTarget = this;
    }

    public override void OnStart()
    {
        base.OnStart();
        PRB = GetRB();
        PSR = GetSR();
        guyAnim = GetAnim();
        pSpeed = GetSpeed();
        GetInputs(Inputs); //Gets the inputs from parent class
        PRB.transform.position = guySpawnPointPosition;
    }

    void Update()
    {
        if (guyState != GuyState.Dead)
        {
            PlayerMovement();
        }
        else if (guyState == GuyState.Dead)
        {
            NoPlayerMovement(PRB);
        }

        if (Keyboard.current.digit1Key.isPressed)
        {
            SceneManager.LoadScene("Level 1");
        }
        if (Keyboard.current.digit2Key.isPressed)
        {
            SceneManager.LoadScene("Level 2");
        }
        if (Keyboard.current.digit3Key.isPressed)
        {
            SceneManager.LoadScene("Level 3");
        }
        if (Keyboard.current.digit4Key.isPressed)
        {
            SceneManager.LoadScene("Level 4");
        }
        if (Keyboard.current.digit5Key.isPressed)
        {
            SceneManager.LoadScene("Level 5");
        }
    }

    //Player Movement
    public void PlayerMovement()
    {
        GuyState s = GuyState.Idle;
        Vector2 vel = Vector2.zero;
        if (Inputs[0].IsPressed())
        {
            vel.y += pSpeed;
            s = GuyState.Moving;
        }
        if (Inputs[2].IsPressed())
        {
            vel.y -= pSpeed;
            s = GuyState.Moving;
        }
        if (Inputs[3].IsPressed())
        {
            vel.x += pSpeed;
            PSR.flipX = false;
            s = GuyState.Moving;
        }
        if (Inputs[1].IsPressed())
        {
            vel.x -= pSpeed;
            PSR.flipX = true;
            s = GuyState.Moving;
        }
        SettingState(s);
        PRB.linearVelocity = vel;
    }

    public override void NoPlayerMovement(Rigidbody2D prb)
    {
        base.NoPlayerMovement(prb);
        GuyState s = GuyState.Dead;
        SettingState(s, GhostState.None);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            if (guyState != GuyState.Dead)
            {
                SettingState(GuyState.Dead);
                SwitchGhostSpawn();
                moveGhostToPlace = true;
                aliveEnemyMove = false;
            }
        }
        if (collision.gameObject.tag == "Flag")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if (collision.gameObject.tag == "Checkpoint")
        {
            startAtSpawn = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            if (guyState != GuyState.Dead)
            {
                SettingState(GuyState.Dead);
                SwitchGhostSpawn();
                moveGhostToPlace = true;
                aliveEnemyMove = false;
            }
        }
    }
}
