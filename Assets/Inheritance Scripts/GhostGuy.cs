using UnityEngine;
using static UnityEditor.PlayerSettings;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GhostGuy : Player
{
    private PlayerState State = PlayerState.Normal;
    private Rigidbody2D GRB;
    private SpriteRenderer GSR;
    private Animator ghostAnim;
    private List<InputAction> Inputs = new List<InputAction>();
    private float gSpeed;
    void Start()
    {
        GRB = GetRB();
        GSR = GetSR();
        ghostAnim = GetAnim();
        gSpeed = GetSpeed() - 1f;
        //Gets the inputs from parent class
        GetInputs(Inputs);
    }

    // Update is called once per frame
    void Update()
    {
        if (State == PlayerState.Normal)
        {
            PlayerMovement();
        }
        else if (State == PlayerState.Stunned)
        {
            NoPlayerMovement();
        }
    }

    //Player Movement
    public void PlayerMovement()
    {
        PlayerState s = PlayerState.Normal;
        Vector2 vel = Vector2.zero;
        if (Inputs[0].IsPressed())
        {
            vel.y += gSpeed;
        }
        if (Inputs[2].IsPressed())
        {
            vel.y -= gSpeed;
        }
        if (Inputs[3].IsPressed())
        {
            vel.x += gSpeed;
            GSR.flipX = false;
        }
        if (Inputs[1].IsPressed())
        {
            vel.x -= gSpeed;
            GSR.flipX = true;
        }
        SetState(s);
        GRB.linearVelocity = vel;
    }

    public override void NoPlayerMovement()
    {
        base.NoPlayerMovement();
        PlayerState s = PlayerState.Stunned;
        if (Inputs[3].IsPressed())
        {
            s = PlayerState.Normal;
        }
        SetState(s);
    }

    //The different player states
    public enum PlayerState
    {
        None = 0,
        Normal = 1,
        Stunned = 2
    }

    //Sets the player state
    public void SetState(PlayerState s)
    {
        if (State == s) return;
        State = s;
        if (State == PlayerState.Normal)
        {
            ghostAnim.Play("Normal");
        }
        if (State == PlayerState.Stunned)
        {
            ghostAnim.Play("Stunned");
        }
    }
}
