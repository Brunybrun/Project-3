using UnityEngine;

public class GhostEnemyRadius : GhostEnemy
{
    public bool range = false;//Used to check if the player is colliding with the enemy radius
    public override void OnStart()
    {
        ger = this;
        range = false;
    }
    //Allows the enemy to start moving
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "GhostPlayer")
        {
            range = true;
        }
    }

    //Stops the enemy from moving
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "GhostPlayer")
        {
            range = false;
        }
    }
}
