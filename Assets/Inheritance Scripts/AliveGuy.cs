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
    void Start()
    {
        PRB = GetRB();
        PSR = GetSR();
        guyAnim = GetAnim();
        pSpeed = GetSpeed();
        //Gets the inputs from parent class
        GetInputs(Inputs);
    }

    void Update()
    {
        if (ghostState == GhostState.Stunned)
        {
            PlayerMovement();
        }
        else if (guyState == GuyState.Dead)
        {
            NoPlayerMovement();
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

    public override void NoPlayerMovement()
    {
        base.NoPlayerMovement();
        GuyState s = GuyState.Dead;
        SettingState(s, GhostState.None);
    }

    //The different player states
    

    //Sets the player state
    public void SetState(GuyState s)
    {
        if (guyState == s) return;
        guyState = s;
        if (guyState == GuyState.Idle)
        {
            guyAnim.Play("Idle");
        }
        if (guyState == GuyState.Moving)
        {
            guyAnim.Play("Moving");
        }
        else if (guyState == GuyState.Dead)
        {
            guyAnim.Play("Dead");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            SettingState(GuyState.Dead);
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
