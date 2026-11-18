using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseScript
{
    public Rigidbody2D RB;
    public float Speed = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.sKey.isPressed)
        {
            vel.y -= Speed;
        }
        RB.linearVelocity = vel;
    }
}
