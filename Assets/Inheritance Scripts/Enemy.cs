using UnityEngine;

public class Enemy : Hazard
{
    public EnemyState State = EnemyState.Looking;
    public static Animator Anim;
    private bool isTrue = true;
    void Start()
    {
        OnStart();
    }
    public override void OnStart()
    {
        Anim = transform.GetChild(0).GetComponent<Animator>();
        Debug.Log("Enemy here");
    }

    //Enemy Movement
    public virtual void ChasePlayer(AliveGuy Target, GameObject Enemy, GameObject EnemyRadius, GameObject Spawnpoint, float Speed, bool InRange)
    {
        if (Target == null) return;
        EnemyState es = EnemyState.Looking;
        //Does a check to see if the player is within the radius of the enemy
        if (InRange)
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
        else if (InRange == false)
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
            Anim.Play("Angry");
        }
        else if (State == EnemyState.Looking)
        {
            Anim.Play("Looking");
        }
        else if (State == EnemyState.Sleeping)
        {
            Anim.Play("Sleeping");
        }
    }

    //Get and Set functions
    public Animator GetAnim()
    {
        if (Anim == null) Anim = GetComponent<Animator>();
        return Anim;
    }
}
