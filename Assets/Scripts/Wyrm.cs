using UnityEngine;

public class Wyrm : MonoBehaviour
{
    public GameObject enemyParent;
    public Rigidbody2D wyrmRigidbody;
    public Collider2D wyrmCollider;
    public Collider2D wyrmAttackCollider;
    public PlayerStateMachine player;
    public LayerMask playerLayer;
    public bool playerInRange;
    public Vector3 undergroundPos;
    public Vector3 abovegroundPos;
    public float riseSpeed = 24f;   
    public float sinkSpeed = 2f;
    public float waitBeforeSink = 5f;
    private float timer;    

    void Start()
    {
        wyrmRigidbody = enemyParent.GetComponent<Rigidbody2D>();

        enemyParent.transform.position = undergroundPos;
        playerLayer = LayerMask.GetMask("Player");
    }

    void Update()
    {   
        playerInRange = PlayerInCollider(playerLayer, wyrmCollider);
        if(playerInRange) timer = waitBeforeSink;
        if (!playerInRange){
            if(timer > 0) timer -= Time.deltaTime;
        }

        if(PlayerInCollider(playerLayer, wyrmAttackCollider))
        {
            player.health -= 1;
            Vector2 knockbackDir = (player.playerRigidbody.position - wyrmRigidbody.position).normalized;
            knockbackDir.y = -knockbackDir.y;

            player.KnockBack(knockbackDir * 5f);

                
            Debug.Log("hit");
        }
            
        Vector3 target = playerInRange || timer > 0 ? abovegroundPos : undergroundPos;
        float speed = playerInRange || timer > 0 ? riseSpeed : sinkSpeed;

        enemyParent.transform.position = Vector3.MoveTowards(
            enemyParent.transform.position, target, speed * Time.deltaTime);
    }

    private bool PlayerInCollider(LayerMask layer, Collider2D collider)
    {
        Bounds b = collider.bounds;
        Collider2D hit = Physics2D.OverlapBox(b.center, b.size, 0f, layer);
        return hit != null && hit.GetComponentInParent<PlayerStateMachine>() != null;
    }
}