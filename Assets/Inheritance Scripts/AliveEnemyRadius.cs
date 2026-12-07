using UnityEngine;

public class AliveEnemyRadius : AliveEnemy
{
    public bool range = false;//Used to check if the player is colliding with the enemy radius
    public override void OnStart()
    {
        aer = this;
        range = false;
    }
    //Allows the enemy to start moving
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            range = true;
        }
    }

    //Stops the enemy from moving
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            range = false;
        }
    }
}
