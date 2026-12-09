using UnityEngine;

public class Spike : Hazard
{
    private Rigidbody2D SRB;
    [SerializeField] int Speed;
    [SerializeField] bool vertical;
    [SerializeField] bool stationary;
    [SerializeField] bool startLeft;
    [SerializeField] bool startDown;
    [SerializeField] bool path;
    private string direction;
    [SerializeField] string initalDirection;
    private bool initalMovement;

    public override void OnStart()
    {
        base.OnStart();
        direction = "";
        initalMovement = true;
    }

    void Update()
    {
        SRB = GetRB();
        if (path == false)
        {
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
        else if (path)
        {
            MoveWithPath();
            StartDirection(initalDirection, initalMovement);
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
        SRB.linearVelocity = vel;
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
        SRB.linearVelocity = vel;
    }

    private void StartDirection(string d = "", bool go = true)
    {
        if (go == false || d == "") return;
        Vector2 vel = Vector2.zero;
        if ("Right" == d || "right" == d)
        {
            vel.x += Speed;
        }
        else if ("Left" == d || "left" == d)
        {
            vel.x -= Speed;
        }
        else if ("Up" == d || "up" == d)
        {
            vel.y += Speed;
        }
        else if ("Down" == d || "down" == d)
        {
            vel.y -= Speed;
        }
        else
        {
            Debug.Log("Mistyped Direction");
        }
        SRB.linearVelocity = vel;
    }

    private void MoveWithPath()
    {
        Vector2 vel = Vector2.zero;
        if ("Right" == direction)
        {
            vel.x += Speed;
        }
        else if ("Left" == direction)
        {
            vel.x -= Speed;
        }
        else if ("Up" == direction)
        {
            vel.y += Speed;
        }
        else if ("Down" == direction)
        {
            vel.y -= Speed;
        }
        SRB.linearVelocity = vel;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SpikeTrigger")
        {
            Speed = Speed * -1;
        }
        if (path)
        {
            if (collision.gameObject.tag == "SpikeLeftTrigger")
            {
                initalMovement = false;
                direction = "Left";
            }
            if (collision.gameObject.tag == "SpikeRightTrigger")
            {
                initalMovement = false;
                direction = "Right";
            }
            if (collision.gameObject.tag == "SpikeUpTrigger")
            {
                initalMovement = false;
                direction = "Up";
            }
            if (collision.gameObject.tag == "SpikeDownTrigger")
            {
                initalMovement = false;
                direction = "Down";
            }
        }
    }
}
