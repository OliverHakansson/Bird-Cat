using UnityEngine;

public class Wyrm : MonoBehaviour
{
    public GameObject enemyParent;
    public Rigidbody2D wyrmRigidbody;
    public Collider2D wyrmCollider;
    public Collider2D wyrmAttackCollider;
    // Removed public PlayerStateMachine player; (no longer needed!)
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
        // Check if player is in range (not null = true)
        playerInRange = PlayerInCollider(playerLayer, wyrmCollider) != null;
        
        if (playerInRange) 
        {
            timer = waitBeforeSink;
        }
        else if (timer > 0) 
        {
            timer -= Time.deltaTime;
        }

        // Grab the PlayerStateMachine directly from the attack check
        PlayerStateMachine hitPlayer = PlayerInCollider(playerLayer, wyrmAttackCollider);
        if (hitPlayer != null)
        {
            hitPlayer.health -= 1;
            Vector2 knockbackDir = (hitPlayer.playerRigidbody.position - wyrmRigidbody.position).normalized;
            knockbackDir.y = -knockbackDir.y;

            hitPlayer.KnockBack(knockbackDir * 5f);
                
            Debug.Log("hit");
        }
            
        Vector3 target = playerInRange || timer > 0 ? abovegroundPos : undergroundPos;
        float speed = playerInRange || timer > 0 ? riseSpeed : sinkSpeed;

        enemyParent.transform.position = Vector3.MoveTowards(
            enemyParent.transform.position, target, speed * Time.deltaTime);
    }

    private PlayerStateMachine PlayerInCollider(LayerMask layer, Collider2D collider)
    {
        Bounds b = collider.bounds;
        Collider2D hit = Physics2D.OverlapBox(b.center, b.size, 0f, layer);
        
        if (hit != null)
        {
            return hit.GetComponentInParent<PlayerStateMachine>();
        }
        
        return null;
    }
}
