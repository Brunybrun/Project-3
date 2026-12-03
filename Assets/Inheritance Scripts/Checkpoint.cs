using UnityEngine;

public class Checkpoint : Player
{
    private Checkpoint checkP;
    private SpriteRenderer checkPSR;
    private Vector3 checkPPosition;

    private void Start()
    {
        checkP = this;
        checkPPosition = checkP.GetComponent<SpriteRenderer>().transform.position;
        checkPSR = checkP.GetComponent<SpriteRenderer>();
        checkPSR.enabled = false;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            checkpointPosition = checkPPosition;
        }
    }
}
