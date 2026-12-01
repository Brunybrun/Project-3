using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseScript
{
    //Variables used for the player base script
    private Rigidbody2D RB;
    private SpriteRenderer SR;
    private float Speed = 4f;
    private PlayerState State = PlayerState.Idle;
    private Animator playerAnim;
    public bool hit;

    //Inputs
    private InputAction WalkUpInput;
    private InputAction WalkLeftInput;
    private InputAction WalkDownInput;
    private InputAction WalkRightInput;

    //Note to self, if the parent script (Such as this one) has a start function,
    //and the child also has a start function, the child script will overwrite the
    //parent's start function, so I need to make an OnStart() function so that the
    //child script can let the parent run its start function as well as have its
    //own start function to run script specific code

    void Start()
    {
        WalkUpInput = InputSystem.actions.FindAction("Walk Up");
        WalkLeftInput = InputSystem.actions.FindAction("Walk Left");
        WalkDownInput = InputSystem.actions.FindAction("Walk Down");
        WalkRightInput = InputSystem.actions.FindAction("Walk Right");
    }

    void Update()
    {

    }

    //Player Movement
    public virtual void PlayerMovement()
    {
        PlayerState s = PlayerState.Idle;
        Vector2 vel = Vector2.zero;
        if (WalkUpInput.IsPressed())
        {
            vel.y += Speed;
            s = PlayerState.Moving;
        }
        if (WalkDownInput.IsPressed())
        {
            vel.y -= Speed;
            s = PlayerState.Moving;
        }
        if (WalkRightInput.IsPressed())
        {
            vel.x += Speed;
            SR.flipX = false;
            s = PlayerState.Moving;
        }
        if (WalkLeftInput.IsPressed())
        {
            vel.x -= Speed;
            SR.flipX = true;
            s = PlayerState.Moving;
        }
        SetState(s);
        RB.linearVelocity = vel;
    }

    //This is for when the player gets hit, meaning that they can't move anymore while dead
    public void DeadPlayerMovement()
    {
        PlayerState s = PlayerState.Dead;
        /*
        if (hit == false)
        {
            s = PlayerState.Idle;
            //spawnG = true;
        }
        */
        RB.linearVelocity = Vector2.zero;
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
            playerAnim.Play("Idle");
        }
        if (State == PlayerState.Moving)
        {
            playerAnim.Play("Moving");
        }
        else if (State == PlayerState.Dead)
        {
            playerAnim.Play("Dead");
        }
    }

    //Get functions
    public Rigidbody2D GetRB()
    {
        if (RB == null) RB = GetComponent<Rigidbody2D>();
        return RB;
    }

    public SpriteRenderer GetSR()
    {
        if (SR == null) SR = GetComponent<SpriteRenderer>();
        return SR;
    }

    public Animator GetAnim()
    {
        if (playerAnim == null) playerAnim = GetComponent<Animator>();
        return playerAnim;
    }

    public PlayerState GetState()
    {
        return State;
    }
}
