using UnityEngine;
using static UnityEditor.PlayerSettings;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GhostGuy : Player
{
    private Rigidbody2D GRB;
    private SpriteRenderer GSR;
    private Animator ghostAnim;
    private List<InputAction> Inputs = new List<InputAction>();
    private float gSpeed;

    public void Awake()
    {
        ghostGuyTarget = this;
    }

    public override void OnStart()
    {
        base.OnStart();
        GRB = GetRB();
        GSR = GetSR();
        ghostAnim = GetAnim();
        gSpeed = GetSpeed() - 1f;
        //Gets the inputs from parent class
        GetInputs(Inputs);
        GRB.transform.position = currentGhostSpawn;
    }

    // Update is called once per frame
    void Update()
    {
        if (guyState == GuyState.Dead)
        {
            MoveGhost();
            if (moveGhostToPlace == false)
            {
                PlayerMovement();
            }
        }
        else if (ghostState == GhostState.Stunned)
        {
            MoveGhost();
            if (moveGhostToPlace == false && guyState == GuyState.Dead)
            {
                PlayerMovement();
            }
            else
            {
                NoPlayerMovement(GRB);
                MoveGuy();
            }
        }
    }

    //Player Movement
    public void PlayerMovement()
    {
        GhostState s = GhostState.Normal;
        Vector2 vel = Vector2.zero;
        if (Inputs[0].IsPressed())
        {
            vel.y += gSpeed;
        }
        if (Inputs[2].IsPressed())
        {
            vel.y -= gSpeed;
        }
        if (Inputs[3].IsPressed())
        {
            vel.x += gSpeed;
            GSR.flipX = false;
        }
        if (Inputs[1].IsPressed())
        {
            vel.x -= gSpeed;
            GSR.flipX = true;
        }
        SettingState(GuyState.None, s);
        GRB.linearVelocity = vel;
    }

    public override void NoPlayerMovement(Rigidbody2D rb)
    {
        base.NoPlayerMovement(rb);
        GhostState s = GhostState.Stunned;
        SettingState(GuyState.None, s);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SettingState(GuyState.None, GhostState.Stunned);
            SettingState(GuyState.Moving);
            SwitchGhostSpawn();
            TeleportGhost();
            moveGuyToPlace = true;
            aliveEnemyMove = true;
        }

        if (collision.gameObject.tag == "GhostEnemy")
        {
            if (TutorialCheck())
            {
                SettingState(GuyState.None, GhostState.Stunned);
                moveGhostToPlace = true;
            }
            else if (TutorialCheck() == false)
            {
                SceneManager.LoadScene("Level 1");
            }
        }
    }

    //If the ghost gets hit during any level, the game resets back to level 1
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "GhostSpike")
        {
            if (TutorialCheck())
            {
                SettingState(GuyState.None, GhostState.Stunned);
                moveGhostToPlace = true;
            }
            else if (TutorialCheck() == false)
            {
                SceneManager.LoadScene("Level 1");
            }
        }
    }
}
