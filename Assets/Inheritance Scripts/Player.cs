using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseScript
{
    private Rigidbody2D RB;
    private SpriteRenderer SR;
    private float Speed = 4f;
    public PlayerState State = PlayerState.Idle;
    private Animator playerAnim;
    public bool hit;

    //Inputs
    public InputAction WalkInput;

    //Note to self, if the parent script (Such as this one) has a start function,
    //and the child also has a start function, the child script will overwrite the
    //parent's start function, so I need to make an OnStart() function so that the
    //child script can let the parent run its start function as well as have its
    //own start function to run script specific code

    void Start()
    {
        InputSystem.actions.FindActionMap("Top Down").Enable();
        WalkInput = InputSystem.actions.FindAction("Walk");
    }

    void Update()
    {

    }

    public virtual void PlayerMovement()
    {
        PlayerState s = PlayerState.Idle;
        Vector2 vel = Vector2.zero;
        /*
        if (WalkUpInput.IsPressed())
        {
            vel.y += Speed;
            s = PlayerState.Moving;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            vel.y -= Speed;
            s = PlayerState.Moving;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x += Speed;
            SR.flipX = false;
            s = PlayerState.Moving;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            vel.x -= Speed;
            SR.flipX = true;
            s = PlayerState.Moving;
        }
        */
        if (WalkInput.ReadValue<Vector2>() != Vector2.zero)
        {
            s = PlayerState.Moving;
        }
        SetState(s);
        RB.linearVelocity = WalkInput.ReadValue<Vector2>() * Speed;
        Debug.Log(WalkInput.ReadValue<Vector2>());
    }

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

    public enum PlayerState
    {
        None = 0,
        Idle = 1,
        Moving = 2,
        Dead = 3
    }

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
}
