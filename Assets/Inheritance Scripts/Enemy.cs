using UnityEngine;

public class Enemy : Hazard
{
    private EnemyState State = EnemyState.Looking;
    public static Animator anim;
    private TargetRadiusScript TargetRadius;
    public static bool inRange;
    private bool isTrue = true;

    void Start()
    {
        OnStart();
    }
    public override void OnStart()
    {
        Debug.Log("Enemy here");
    }

    //Enemy Movement
    public void ChasePlayer(AliveGuy Target, GameObject Enemy, GameObject EnemyRadius, GameObject Spawnpoint, float Speed)
    {
        if (Target == null) return;
        EnemyState es = EnemyState.Looking;
        //Does a check to see if the player is within the radius of the enemy
        if (inRange)
        {
            //While the player isn't hit, chase the player. If the player is hit, stop chasing and move back to enemy spawnpoint
            if (enemyMove)
            {
                Vector3 offset = Target.transform.position - Enemy.transform.position;
                Enemy.GetComponent<Rigidbody2D>().linearVelocity = offset.normalized * Speed;
                es = EnemyState.Angry;
            }
            else if (enemyMove == false)
            {
                Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                EnemyRadius.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                //Keeps both the enemy and the radius to stay put in its spawn location
                //Enemy.transform.position = spawnpoint.transform.position;
                es = EnemyState.Sleeping;
            }
        }
        else if (inRange == false)
        {
            Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            if (enemyMove)
            {
                es = EnemyState.Looking;
            }
            else
            {
                es = EnemyState.Sleeping;
            }
        }
        SetState(es);
        EnemyRadius.transform.position = Enemy.transform.position;
    }

    public enum EnemyState
    {
        None = 0,
        Angry = 1,
        Looking = 2,
        Sleeping = 3
    }

    public void SetState(EnemyState s)
    {
        if (State == s) return;
        State = s;
        if (State == EnemyState.Angry)
        {
            anim.Play("Angry");
        }
        else if (State == EnemyState.Looking)
        {
            anim.Play("Looking");
        }
        else if (State == EnemyState.Sleeping)
        {
            anim.Play("Sleeping");
        }
    }

    //Get and Set functions
    public Animator GetAnim()
    {
        if (anim == null) anim = GetComponent<Animator>();
        return anim;
    }

    public void SetInRange(bool InRange)
    {
        inRange = InRange;
    }

    public void SetAnim(Animator Anim)
    {
        anim = Anim;
    }
}
