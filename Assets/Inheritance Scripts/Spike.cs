using UnityEngine;

public class Spike : Hazard
{
    private Rigidbody2D RB;
    [SerializeField] int Speed;
    [SerializeField] bool vertical;
    [SerializeField] bool stationary;
    [SerializeField] bool startLeft;
    [SerializeField] bool startDown;

    void Update()
    {
        RB = GetComponent<Rigidbody2D>();
        if (stationary == false)
        {
            if (vertical)
            {
                MoveVertically();
            }
            else
            {
                MoveHorizontally();
            }
        }
    }

    private void MoveVertically()
    {
        Vector2 vel = Vector2.zero;
        if (startDown == false)
        {
            vel.y += Speed;
        }
        else if (startDown)
        {
            vel.y -= Speed;
        }
        RB.linearVelocity = vel;
    }

    private void MoveHorizontally()
    {
        Vector2 vel = Vector2.zero;
        if (startLeft == false)
        {
            vel.x += Speed;
        }
        else if (startLeft)
        {
            vel.x -= Speed;
        }
        RB.linearVelocity = vel;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SpikeTrigger")
        {
            Speed = Speed * -1;
        }
    }
}
