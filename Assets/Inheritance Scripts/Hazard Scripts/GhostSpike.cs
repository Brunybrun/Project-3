using UnityEngine;

public class GhostSpike : Spike
{
    private Rigidbody2D GSRB;
    private SpriteRenderer GSSR;
    private bool stationary;
    [SerializeField] int speed;
    [SerializeField] bool vertical;
    [SerializeField] bool startLeft;
    [SerializeField] bool startDown;
    [SerializeField] bool path;
    [SerializeField] string initalDirection;
    private bool initalMovement;
    private string direction;
    public override void OnStart()
    {
        base.OnStart();
        GSRB = GetRB();
        GSSR = GetComponent<SpriteRenderer>();
        GSSR.enabled = false;
        initalMovement = true;
        direction = "";
    }

    void Update()
    {
        if (aliveEnemyMove)
        {
            GSSR.enabled = false;
        }
        else if (aliveEnemyMove == false)
        {
            GSSR.enabled = true;
        }
        if (path == false)
        {
            if (stationary == false)
            {
                if (vertical)
                {
                    MoveVertically(GSRB, speed, startDown);
                }
                else
                {
                    MoveHorizontally(GSRB, speed, startLeft);
                }
            }
        }
        else if (path)
        {
            MoveWithPath(GSRB, speed, direction);
            StartDirection(GSRB, speed, initalDirection, initalMovement);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "GhostST")
        {
            speed = speed * -1;
        }
        if (path)
        {
            if (collision.gameObject.tag == "GhostSLT")
            {
                initalMovement = false;
                direction = "Left";
            }
            if (collision.gameObject.tag == "GhostSRT")
            {
                initalMovement = false;
                direction = "Right";
            }
            if (collision.gameObject.tag == "GhostSUT")
            {
                initalMovement = false;
                direction = "Up";
            }
            if (collision.gameObject.tag == "GhostSDT")
            {
                initalMovement = false;
                direction = "Down";
            }
        }
    }
}
