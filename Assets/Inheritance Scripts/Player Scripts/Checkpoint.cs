using UnityEngine;

public class Checkpoint : Player
{
    private Checkpoint checkP;
    private float x1;
    private float y1;
    private Vector3 checkPPosition;

    private void Start()
    {
        checkP = this;
        checkPPosition = checkP.GetComponent<SpriteRenderer>().transform.position;
        x1 = checkPPosition.x;
        y1 = checkPPosition.y;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            checkpointPosition = new Vector3(x1, y1, 0);
        }
    }
}
