using UnityEngine;

public class Checkpoint : Player
{
    private Checkpoint checkP;
    private Vector3 checkPPosition;

    private void Start()
    {
        checkP = this;
        checkPPosition = checkP.GetComponent<SpriteRenderer>().transform.position;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            checkpointPosition = checkPPosition;
        }
    }
}
