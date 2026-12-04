using UnityEngine;

public class BaseScript : MonoBehaviour
{
    public int numnum = 1;
    public static AliveGuy aliveGuyTarget;
    private Rigidbody2D RB;
    private SpriteRenderer SR;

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
