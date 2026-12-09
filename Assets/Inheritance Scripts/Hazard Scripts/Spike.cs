using UnityEngine;

public class Spike : Hazard
{
    public void MoveVertically(Rigidbody2D RB, int Speed, bool StartDown)
    {
        Vector2 vel = Vector2.zero;
        if (StartDown == false)
        {
            vel.y += Speed;
        }
        else if (StartDown)
        {
            vel.y -= Speed;
        }
        RB.linearVelocity = vel;
    }

    public void MoveHorizontally(Rigidbody2D RB, int Speed, bool StartLeft)
    {
        Vector2 vel = Vector2.zero;
        if (StartLeft == false)
        {
            vel.x += Speed;
        }
        else if (StartLeft)
        {
            vel.x -= Speed;
        }
        RB.linearVelocity = vel;
    }

    public void StartDirection(Rigidbody2D RB, int Speed, string d = "", bool go = true)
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
        RB.linearVelocity = vel;
    }

    public void MoveWithPath(Rigidbody2D RB, int Speed, string Direction)
    {
        Vector2 vel = Vector2.zero;
        if ("Right" == Direction)
        {
            vel.x += Speed;
        }
        else if ("Left" == Direction)
        {
            vel.x -= Speed;
        }
        else if ("Up" == Direction)
        {
            vel.y += Speed;
        }
        else if ("Down" == Direction)
        {
            vel.y -= Speed;
        }
        RB.linearVelocity = vel;
    }
}
