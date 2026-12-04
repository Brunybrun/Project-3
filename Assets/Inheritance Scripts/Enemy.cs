using UnityEngine;

public class Enemy : Hazard
{
    private EnemyState State = EnemyState.Looking;
    public static Animator Anim;
    private TargetRadiusScript TargetRadius;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void OnStart()
    {
        base.OnStart();
        Anim = transform.GetChild(0).GetComponent<Animator>();
        Debug.Log("Enemy here");
    }

    // Update is called once per frame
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

    //Get functions
    public Animator GetAnim()
    {
        if (Anim == null) Anim = GetComponent<Animator>();
        return Anim;
    }
}
