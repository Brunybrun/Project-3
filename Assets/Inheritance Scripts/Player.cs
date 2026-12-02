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
    private Rigidbody2D RB;
    private SpriteRenderer SR;
    private Animator playerAnim;
    private float Speed = 4f;
    public static bool startAtSpawn;
    private static bool tutorial;

    private GameObject aliveGuy;
    private GameObject ghostguy;

    //Spawnpoints
    private GameObject guySpawn;
    public Vector3 guySpawnPointPosition;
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
    private SpriteRenderer checkpointSR;

    //Inputs
    private InputAction WalkUpInput;
    private InputAction WalkLeftInput;
    private InputAction WalkDownInput;
    private InputAction WalkRightInput;

    //Note to self, if the parent script (Such as this one) has a start function,
    //and the child also has a start function, the child script will overwrite the
    //parent's start function, so I need to make an OnStart() function so that the
    //child script can let the parent run its start function as well as have its
    //own start function to run script specific code

    void Awake()
    {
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
        checkpointPosition = checkpoint.transform.position;
        checkpointSR = checkpoint.GetComponent<SpriteRenderer>();
        checkpointSR.enabled = false;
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
    public virtual void NoPlayerMovement()
    {
        RB.linearVelocity = Vector2.zero;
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
        ghostguy.transform.position = currentGhostSpawn;
    }

    public void MoveGuy()
    {
        if (startAtSpawn)
        {
            aliveGuy.transform.position = guySpawnPointPosition;
        }
        else if (startAtSpawn == false)
        {
            aliveGuy.transform.position = checkpointPosition;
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
