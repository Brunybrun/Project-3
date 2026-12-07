using UnityEngine;
using UnityEngine.UIElements;

public class AliveEnemy : Enemy
{
    [SerializeField] float radiusScale;//Allows me to change each enemy's radius
    private GameObject enemy;
    private GameObject enemyRadius;
    private GameObject spawnpoint;
    public AliveEnemyRadius aer;
    public AliveGuy target;
    private float speed = 3.5f;

    public override void OnStart()
    {
        base.OnStart();
        if (target == null) target = aliveGuyTarget;//Used to get the position of the player
        //Getting the gameobjects and scripts
        enemy = transform.GetChild(0).gameObject;//The enemy itself
        enemyRadius = transform.GetChild(1).gameObject;//The enemy's radius
        aer = transform.GetChild(1).gameObject.GetComponent<AliveEnemyRadius>();
        spawnpoint = transform.GetChild(2).gameObject;//Their spawnpoint location

        enemyRadius.transform.localScale = new Vector3(radiusScale, radiusScale, radiusScale);//Sets the radius size to whatever I want

        //The radius and spawnpoint turns invisible when game starts
        enemyRadius.GetComponent<SpriteRenderer>().enabled = false;
        spawnpoint.GetComponent<SpriteRenderer>().enabled = false;
    }

    void Update()
    {
        ChasePlayer(target, enemy, enemyRadius, spawnpoint, speed, aer.range);
    }
}
