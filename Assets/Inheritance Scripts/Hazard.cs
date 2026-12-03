using UnityEngine;

public class Hazard : BaseScript
{
    private AliveGuy Target;
    private EnemyState State = EnemyState.Looking;
    private Animator Anim;
    private Rigidbody2D ERB; //Enemy Rigidbody
    private Rigidbody2D TRRB; //Target radius Rigidbody
    private GameObject Enemy;
    private TargetRadiusScript TargetRadius;
    private GameObject spawnpoint;
    private SpriteRenderer SPSR;
    private SpriteRenderer TRSR;
    [SerializeField] float Scale;
    void Start()
    {
        OnStart();
    }

    public virtual void OnStart()
    {
        if (Target == null) Target = aliveGuyTarget;
    }

    void Update()
    {
        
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
}
