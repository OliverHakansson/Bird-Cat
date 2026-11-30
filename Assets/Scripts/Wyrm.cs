using UnityEngine;

public class Wyrm : MonoBehaviour
{
    public GameObject enemyParent;
    public Rigidbody2D wyrmRigidbody;
    public Collider2D wyrmCollider;
    public Collider2D wyrmAttackCollider;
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
        wyrmCollider = enemyParent.GetComponent<Collider2D>();
        wyrmAttackCollider = enemyParent.GetComponent<Collider2D>();

        enemyParent.transform.position = undergroundPos;   
    }

    void Update()
    {
        if (!playerInRange){
            if(timer > 0) timer -= Time.deltaTime;
        }
        Vector3 target = playerInRange || timer > 0 ? abovegroundPos : undergroundPos;
        float speed = playerInRange || timer > 0 ? riseSpeed : sinkSpeed;

        enemyParent.transform.position = Vector3.MoveTowards(
            enemyParent.transform.position, target, speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerStateMachine>() == null) return;
        playerInRange = true;
        timer = waitBeforeSink;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerStateMachine>() == null) return;
        playerInRange = false;
    }
}