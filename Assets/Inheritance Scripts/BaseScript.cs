using UnityEngine;

public class BaseScript : MonoBehaviour
{
    public static AliveGuy aliveGuyTarget;//The variable used to get the script of the alive guy for the enemy
    public static GhostGuy ghostGuyTarget;//The variable used to get the script of the ghost guy for the ghost enemy
    public static bool aliveEnemyMove;//The variable used to check if the enemy has collided with the player
    private Rigidbody2D RB;
    private SpriteRenderer SR;

    //Get functions
    public Rigidbody2D GetRB()
    {
        if (RB == null) RB = GetComponent<Rigidbody2D>();
        return RB;
    }

    public SpriteRenderer GetSR()
    {
        if (SR == null) SR = GetComponent<SpriteRenderer>();
        return SR;
    }
}
