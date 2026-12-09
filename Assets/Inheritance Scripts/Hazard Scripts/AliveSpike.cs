using System.IO;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class AliveSpike : Spike
{
    private Rigidbody2D SRB;
    [SerializeField] int speed;
    [SerializeField] bool vertical;
    [SerializeField] bool stationary;
    [SerializeField] bool startLeft;
    [SerializeField] bool startDown;
    [SerializeField] bool path;
    [SerializeField] string initalDirection;
    private bool initalMovement;
    private string direction;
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
                    MoveVertically(SRB, speed, startDown);
                }
                else
                {
                    MoveHorizontally(SRB, speed, startLeft);
                }
            }
        }
        else if (path)
        {
            MoveWithPath(SRB, speed, direction);
            StartDirection(SRB, speed, initalDirection, initalMovement);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SpikeTrigger")
        {
            speed = speed * -1;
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
