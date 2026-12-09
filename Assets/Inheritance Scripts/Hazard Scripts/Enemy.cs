using UnityEngine;

public class Enemy : Hazard
{
    public EnemyState State = EnemyState.Looking;
    public Animator Anim;
    void Start()
    {
        OnStart();
    }
    public override void OnStart()
    {
        Anim = transform.GetChild(0).GetComponent<Animator>();
    }

    //Enemy Movement
    public virtual void ChasePlayer(GameObject Enemy, GameObject EnemyRadius, GameObject Spawnpoint, float Speed, bool InRange, AliveGuy AliveTarget = null, GhostGuy GhostTarget = null)
    {
        if (AliveTarget == null && GhostTarget == null) return;//If there is no player, stops the function
        EnemyState es = EnemyState.Looking;
        if (AliveTarget != null)
        {
            //Does a check to see if the player is within the radius of the enemy
            if (InRange)
            {
                //While the player isn't hit, chase the player. If the player is hit, stop chasing and move back to enemy spawnpoint
                if (aliveEnemyMove)
                {
                    Vector3 offset = AliveTarget.transform.position - Enemy.transform.position;
                    Enemy.GetComponent<Rigidbody2D>().linearVelocity = offset.normalized * Speed;
                    es = EnemyState.Angry;//Becomes angry when chasing the player
                }
                else if (aliveEnemyMove == false)
                {
                    Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    EnemyRadius.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    Enemy.transform.position = Spawnpoint.transform.position;//Keeps both the enemy and the radius to stay put in its spawn location
                    es = EnemyState.Sleeping;//Used for when the player is a ghost
                }
            }
            else if (InRange == false)
            {
                Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                if (aliveEnemyMove)
                {
                    es = EnemyState.Looking;//Uses the looking animation when player is not in range
                }
                else
                {
                    Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    EnemyRadius.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    Enemy.transform.position = Spawnpoint.transform.position;//Keeps both the enemy and the radius to stay put in its spawn location
                    es = EnemyState.Sleeping;//Used for when the player is a ghost
                }
            }
        }
        else if (GhostTarget != null)
        {
            if (aliveEnemyMove)
            {
                Enemy.GetComponent<CircleCollider2D>().enabled = false;
                Enemy.GetComponent<SpriteRenderer>().enabled = false;
            }
            else if (aliveEnemyMove == false)
            {
                Enemy.GetComponent<CircleCollider2D>().enabled = true;
                Enemy.GetComponent<SpriteRenderer>().enabled = true;
            }
            //Does a check to see if the player is within the radius of the enemy
            if (InRange)
            {
                //While the player isn't hit, chase the player. If the player is hit, stop chasing and move back to enemy spawnpoint
                if (aliveEnemyMove == false)
                {
                    Vector3 offset = GhostTarget.transform.position - Enemy.transform.position;
                    Enemy.GetComponent<Rigidbody2D>().linearVelocity = offset.normalized * Speed;
                    es = EnemyState.Angry;//Becomes angry when chasing the player
                }
                else if (aliveEnemyMove)
                {
                    Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    EnemyRadius.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    Enemy.transform.position = Spawnpoint.transform.position;//Keeps both the enemy and the radius to stay put in its spawn location
                    es = EnemyState.Sleeping;//Used for when the player is a ghost
                }
            }
            else if (InRange == false)
            {
                Enemy.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                if (aliveEnemyMove == false)
                {
                    es = EnemyState.Looking;//Uses the looking animation when player is not in range
                }
                else
                {
                    es = EnemyState.Sleeping;//Used for when the player is a ghost
                }
            }

        }
        SetState(es);
        EnemyRadius.transform.position = Enemy.transform.position;//Ensures that the enemy radius is always moving with the enemy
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

    //Get function
    public Animator GetAnim()
    {
        if (Anim == null) Anim = GetComponent<Animator>();
        return Anim;
    }
}
