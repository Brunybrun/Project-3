using UnityEngine;

public class GhostEnemy : Enemy
{
    private float speed = 2.5f;
    private GameObject ghostEnemy;
    private GameObject ghostEnemyRadius;
    private GameObject ghostSpawnpoint;
    private CircleCollider2D ghostEnemyCC;
    private SpriteRenderer ghostEnemySR;
    public GhostEnemyRadius ger;
    public GhostGuy target;
    [SerializeField] float radiusScale;//Allows me to change each enemy's radius

    public override void OnStart()
    {
        base.OnStart();
        if (target == null) target = ghostGuyTarget;//Used to get the position of the player
        //Getting the gameobjects and scripts
        ghostEnemy = transform.GetChild(0).gameObject;//The enemy itself
        ghostEnemyRadius = transform.GetChild(1).gameObject;//The enemy's radius
        ger = transform.GetChild(1).gameObject.GetComponent<GhostEnemyRadius>();
        ghostSpawnpoint = transform.GetChild(2).gameObject;//Their spawnpoint location

        ghostEnemyRadius.transform.localScale = new Vector3(radiusScale, radiusScale, radiusScale);//Sets the radius size to whatever I want

        //Setting the rigidbody and spriterenderer
        ghostEnemyCC = ghostEnemy.GetComponent<CircleCollider2D>();
        ghostEnemySR = ghostEnemy.GetComponent<SpriteRenderer>();

        //The radius and spawnpoint turns invisible when game starts
        ghostEnemyCC.enabled = false;
        ghostEnemySR.enabled = false;
        ghostEnemyRadius.GetComponent<SpriteRenderer>().enabled = false;
        ghostSpawnpoint.GetComponent<SpriteRenderer>().enabled = false;
    }

    void Update()
    {
        ChasePlayer(ghostEnemy, ghostEnemyRadius, ghostSpawnpoint, speed, ger.range, null, target);
    }
}
