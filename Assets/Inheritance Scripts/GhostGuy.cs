using UnityEngine;
using static UnityEditor.PlayerSettings;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GhostGuy : Player
{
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
        if (guyState == GuyState.Dead)
        {
            PlayerMovement();
        }
        else if (ghostState == GhostState.Stunned)
        {
            NoPlayerMovement();
        }
    }

    //Player Movement
    public void PlayerMovement()
    {
        GhostState s = GhostState.Normal;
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
        GhostState s = GhostState.Stunned;
        SetState(s);
    }

    //Sets the player state
    public void SetState(GhostState s)
    {
        if (ghostState == s) return;
        ghostState = s;
        if (ghostState == GhostState.Normal)
        {
            ghostAnim.Play("Normal");
        }
        if (ghostState == GhostState.Stunned)
        {
            ghostAnim.Play("Stunned");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SettingState(GuyState.None, GhostState.Stunned);
            SettingState(GuyState.Moving);
        }
    }
}
