using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseScript
{
    private Rigidbody2D RB;
    private SpriteRenderer SR;
    private float Speed = 4f;
    public PlayerState State = PlayerState.Alive;
    public Animator playerAnim;
    public bool hit;

    void Start()
    {
        
    }

    void Update()
    {

    }

    public void PlayerMovement()
    {
        PlayerState s = PlayerState.Alive;
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.wKey.isPressed)
        {
            vel.y += Speed;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            vel.y -= Speed;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x += Speed;
            SR.flipX = false;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            vel.x -= Speed;
            SR.flipX = true;
        }
        if (hit == true)
        {
            s = PlayerState.Dead;
        }
        SetState(s);
        RB.linearVelocity = vel;
    }

    public enum PlayerState
    {
        None = 0,
        Alive = 1,
        Dead = 2
    }

    public void SetState(PlayerState s)
    {
        if (State == s) return;
        State = s;
        if (State == PlayerState.Alive)
        {
            playerAnim.Play("Alive");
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
}
