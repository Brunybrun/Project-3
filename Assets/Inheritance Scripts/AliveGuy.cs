using UnityEngine;

public class AliveGuy : Player
{
    void Awake()
    {
        GetRB();
        GetSR();
    }

    void Start()
    {

    }

    void Update()
    {
        PlayerMovement();
    }
}
