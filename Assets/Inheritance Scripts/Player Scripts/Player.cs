using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static GhostGuy;

public class Player : BaseScript
{
    //Variables used for the player base script
    public static GuyState guyState = GuyState.Idle;
    public static GhostState ghostState = GhostState.Normal;
    private Animator playerAnim;
    private float Speed = 4f;
    public static bool startAtSpawn;
    private static bool tutorial;
    public static bool moveGhostToPlace;
    public static bool moveGuyToPlace;

    private GameObject aliveGuy;
    private GameObject ghostguy;

    //Spawnpoints
    private GameObject guySpawn;
    public static Vector3 guySpawnPointPosition;
    private SpriteRenderer guySpawnSR;

    private GameObject ghostSpawn1;
    public static Vector3 ghostSpawnPointPosition1;
    private SpriteRenderer ghostSpawnSR1;
    private GameObject ghostSpawn2;
    public static Vector3 ghostSpawnPointPosition2;
    private SpriteRenderer ghostSpawnSR2;
    public static Vector3 currentGhostSpawn;

    private GameObject checkpoint;
    public static Vector3 checkpointPosition;

    //Inputs
    private InputAction WalkUpInput;
    private InputAction WalkLeftInput;
    private InputAction WalkDownInput;
    private InputAction WalkRightInput;

    void Start()
    {
        OnStart();
    }

    public virtual void OnStart()
    {
        aliveEnemyMove = true;
        moveGhostToPlace = false;
        guyState = GuyState.Idle;
        ghostState = GhostState.Stunned;
        WalkUpInput = InputSystem.actions.FindAction("Walk Up");
        WalkLeftInput = InputSystem.actions.FindAction("Walk Left");
        WalkDownInput = InputSystem.actions.FindAction("Walk Down");
        WalkRightInput = InputSystem.actions.FindAction("Walk Right");

        aliveGuy = GameObject.Find("AliveGuy");
        ghostguy = GameObject.Find("GhostGuy");

        startAtSpawn = true;
        guySpawn = GameObject.Find("AliveGuySpawn");
        guySpawnSR = guySpawn.GetComponent<SpriteRenderer>();
        guySpawnSR.enabled = false;
        guySpawnPointPosition = guySpawn.transform.position;

        ghostSpawn1 = GameObject.Find("GhostSpawnPoints/GhostGuySpawn1");
        ghostSpawnPointPosition1 = ghostSpawn1.transform.position;
        ghostSpawnSR1 = ghostSpawn1.GetComponent<SpriteRenderer>();
        ghostSpawnSR1.enabled = false;
        ghostSpawn2 = GameObject.Find("GhostSpawnPoints/GhostGuySpawn2");
        ghostSpawnSR2 = ghostSpawn2.GetComponent<SpriteRenderer>();
        ghostSpawnSR2.enabled = false;
        ghostSpawnPointPosition2 = ghostSpawn2.transform.position;
        currentGhostSpawn = ghostSpawnPointPosition2;

        checkpoint = GameObject.Find("Checkpoint");
        if (checkpoint != null)
        {
            checkpointPosition = checkpoint.transform.position;
        }
    }

    //The different alive guy states
    public enum GuyState
    {
        None = 0,
        Idle = 1,
        Moving = 2,
        Dead = 3
    }

    //The different ghost states
    public enum GhostState
    {
        None = 0,
        Normal = 1,
        Stunned = 2
    }

    //This is for when the player gets hit, meaning that they can't move anymore while dead
    public virtual void NoPlayerMovement(Rigidbody2D rb)
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void NoInput()
    {
        return;
    }

    //Sets states for both the alive guy and ghost guy
    public void SettingState(GuyState As = GuyState.None, GhostState Gs = GhostState.None)
    {
        if (guyState == As) return;
        if (ghostState == Gs) return;
        if (Gs == GhostState.None)
        {
            guyState = As;
            if (guyState == GuyState.Idle)
            {
                playerAnim.Play("Idle");
            }
            if (guyState == GuyState.Moving)
            {
                playerAnim.Play("Moving");
            }
            if (guyState == GuyState.Dead)
            {
                playerAnim.Play("Dead");
            }
        }
        if (As == GuyState.None)
        {
            ghostState = Gs;
            if (ghostState == GhostState.Normal)
            {
                playerAnim.Play("Normal");
            }
            if (ghostState == GhostState.Stunned)
            {
                playerAnim.Play("Stunned");
            }
        }
    }

    //Switch Ghost Spawn
    public void SwitchGhostSpawn()
    {
        if (currentGhostSpawn == ghostSpawnPointPosition2)
        {
            currentGhostSpawn = ghostSpawnPointPosition1;
        }
        else if (currentGhostSpawn == ghostSpawnPointPosition1)
        {
            currentGhostSpawn = ghostSpawnPointPosition2;
        }
    }

    //Move Ghost to Spawn
    public void MoveGhost()
    {
        if (moveGhostToPlace)
        {
            ghostguy.GetComponent<CircleCollider2D>().enabled = false;
            ghostguy.transform.position = Vector3.MoveTowards(ghostguy.transform.position, currentGhostSpawn, 10 * Time.deltaTime);
            if (ghostguy.transform.position == currentGhostSpawn)
            {
                moveGhostToPlace = false;
                return;
            }
        }
        else
        {
            ghostguy.GetComponent<CircleCollider2D>().enabled = true;
        }
    }

    public void TeleportGhost()
    {
        ghostguy.transform.position = currentGhostSpawn;
    }

    //Move Guy to spawn
    public void MoveGuy()
    {
        if (moveGuyToPlace)
        {
            aliveGuy.GetComponent<CircleCollider2D>().enabled = false;
            if (startAtSpawn)
            {
                //aliveGuy.transform.position = guySpawnPointPosition;
                aliveGuy.transform.position = Vector3.MoveTowards(aliveGuy.transform.position, guySpawnPointPosition, 10 * Time.deltaTime);
                if (aliveGuy.transform.position == guySpawnPointPosition)
                {
                    moveGuyToPlace = false;
                    return;
                }
            }
            else if (startAtSpawn == false)
            {
                //aliveGuy.transform.position = checkpointPosition;
                aliveGuy.transform.position = Vector3.MoveTowards(aliveGuy.transform.position, checkpointPosition, 10 * Time.deltaTime);
                if (aliveGuy.transform.position == checkpointPosition)
                {
                    moveGuyToPlace = false;
                    return;
                }
            }
        }
        else
        {
            aliveGuy.GetComponent<CircleCollider2D>().enabled = true;
        }
    }

    //Tutorial check
    public bool TutorialCheck()
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Tutorial2") || 
        SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Tutorial3") || 
        SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Testing"))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    //Get functions
    public Animator GetAnim()
    {
        if (playerAnim == null) playerAnim = GetComponent<Animator>();
        return playerAnim;
    }

    public float GetSpeed()
    {
        return Speed;
    }

    public void GetInputs(List<InputAction> inputs)
    {
        inputs.Add(WalkUpInput);
        inputs.Add(WalkLeftInput);
        inputs.Add(WalkDownInput);
        inputs.Add(WalkRightInput);
    }

    public GuyState GetGuyState()
    {
        return guyState;
    }

    public GhostState GetGhostState()
    {
        return ghostState;
    }

    public Transform GetGuyOrGhostTransform(int choose)
    {
        Transform choosen;
        if (choose == 1)
        {
            choosen = aliveGuy.transform;
            return choosen;
        }
        else
        {
            choosen = ghostguy.transform;
            return choosen;
        }
    }
}
