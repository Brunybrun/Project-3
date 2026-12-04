using UnityEngine;

public class AliveEnemy : Enemy
{
    [SerializeField] float radiusScale;
    private Rigidbody2D ERB; //Enemy Rigidbody
    private Rigidbody2D TRRB; //Target radius Rigidbody
    private Animator enemyAnim;
    private SpriteRenderer SPSR;
    private SpriteRenderer TRSR;
    private GameObject enemy;
    private GameObject spawnpoint;
    private float speed = 3.5f;
    public AliveGuy Target;
    private bool move = true;
    private bool isTrue = true;
    private bool isFalse = false;

    public override void OnStart()
    {
        base.OnStart();
        if (Target == null) Target = aliveGuyTarget;
        spawnpoint = transform.GetChild(1).gameObject;
        ERB = transform.GetChild(0).GetComponent<Rigidbody2D>();
        TRRB = spawnpoint.GetComponent<Rigidbody2D>();
        TRRB = GetRB();
        SPSR = GetSR();
        TRSR = GetSR();
        //enemyAnim = transform.GetChild(0).GetComponent<Animator>();
        //Debug.Log(enemyAnim);
        Debug.Log(TRRB);
    }

    // Update is called once per frame
    void Update()
    {
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        EnemyState es = EnemyState.Looking;
        //Does a check to see if the player is within the radius of the enemy
        if (isTrue)
        {
            //While the player isn't hit, chase the player. If the player is hit, stop chasing and move back to enemy spawnpoint
            if (move)
            {
                if (Target == null) return;
                Vector3 offset = Target.transform.position - transform.GetChild(0).position;
                ERB.linearVelocity = offset.normalized * speed;
                es = EnemyState.Angry;
            }
            else if (move == false)
            {
                ERB.linearVelocity = Vector2.zero;
                TRRB.linearVelocity = Vector2.zero;
                //Keeps both the enemy and the radius to stay put in its spawn location
                //Enemy.transform.position = spawnpoint.transform.position;
            }
        }
        else if (isTrue == false)
        {
            ERB.linearVelocity = Vector2.zero;
            if (PlayerScript.hit == false)
            {
                es = EnemyState.Looking;
            }
            else
            {
                es = EnemyState.Sleeping;
            }
        }
        SetState(es);
        //TargetRadius.transform.position = Enemy.transform.position;
    }

    //Movement checks
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            move = false;
            //Moves the enemy back to its spawnpoint
            //Enemy.transform.position = spawnpoint.transform.position;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            move = true;
        }
    }
}
