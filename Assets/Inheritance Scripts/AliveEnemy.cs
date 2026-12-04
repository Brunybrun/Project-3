using UnityEngine;
using UnityEngine.UIElements;

public class AliveEnemy : Enemy
{
    [SerializeField] float radiusScale;
    private GameObject enemy;
    private GameObject enemyRadius;
    private GameObject spawnpoint;
    private AliveEnemyRadius er;
    private Animator enemyAnim;
    private SpriteRenderer SPSR;
    private SpriteRenderer TRSR;
    private float speed = 3.5f;
    public bool inRange = true;
    public AliveGuy target;

    public override void OnStart()
    {
        base.OnStart();
        if (target == null) target = aliveGuyTarget;
        enemy = transform.GetChild(0).gameObject;
        enemyRadius = transform.GetChild(1).gameObject;
        er = transform.GetChild(1).gameObject.GetComponent<AliveEnemyRadius>();
        spawnpoint = transform.GetChild(2).gameObject;
        enemyRadius.transform.localScale = new Vector3(radiusScale, radiusScale, radiusScale);
        inRange = true;
    }

    // Update is called once per frame
    void Update()
    {
        ChasePlayer(target, enemy, enemyRadius, spawnpoint, speed, er.range);
    }
}
