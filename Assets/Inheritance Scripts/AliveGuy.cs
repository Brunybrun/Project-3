using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AliveGuy : Player
{
    private PlayerState State = PlayerState.Idle;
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
        if (State == PlayerState.Idle || State == PlayerState.Moving)
        {
            PlayerMovement();
        }
        else if (State == PlayerState.Dead)
        {
            NoPlayerMovement();
        }
    }

    //Player Movement
    public void PlayerMovement()
    {
        PlayerState s = PlayerState.Idle;
        Vector2 vel = Vector2.zero;
        if (Inputs[0].IsPressed())
        {
            vel.y += pSpeed;
            s = PlayerState.Moving;
        }
        if (Inputs[2].IsPressed())
        {
            vel.y -= pSpeed;
            s = PlayerState.Moving;
        }
        if (Inputs[3].IsPressed())
        {
            vel.x += pSpeed;
            PSR.flipX = false;
            s = PlayerState.Moving;
        }
        if (Inputs[1].IsPressed())
        {
            vel.x -= pSpeed;
            PSR.flipX = true;
            s = PlayerState.Moving;
        }
        SetState(s);
        PRB.linearVelocity = vel;
    }

    public override void NoPlayerMovement()
    {
        base.NoPlayerMovement();
        PlayerState s = PlayerState.Dead;
        SetState(s);
    }

    //The different player states
    public enum PlayerState
    {
        None = 0,
        Idle = 1,
        Moving = 2,
        Dead = 3
    }

    //Sets the player state
    public void SetState(PlayerState s)
    {
        if (State == s) return;
        State = s;
        if (State == PlayerState.Idle)
        {
            guyAnim.Play("Idle");
        }
        if (State == PlayerState.Moving)
        {
            guyAnim.Play("Moving");
        }
        else if (State == PlayerState.Dead)
        {
            guyAnim.Play("Dead");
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
