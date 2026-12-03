using UnityEngine;
using System.Collections;

public class Mole : MonoBehaviour
{
    public GameObject moleParent;
    public Collider2D hitboxCollider;
    public Rigidbody2D rigidbody;
    public LayerMask playerLayer;
    public Vector2 topRightAreaBound;
    public Vector2 bottomLeftAreaBound;
    
    [Header("Physics & Bounce Settings")]
    public float horizontalVelocity = -5f;
    public float bounceVelocity = 1f;     
    public float upwardOffset = 2f; 
    public float rotationSpeed = 10f;   
    public float popUpVelocity = 2f;
    public float popUpForce = 5f;
    [HideInInspector] public float popUpHeight;
    public bool fallingFromPopUp = false;
    
    private float targetBottomY;
    private bool hasStopped = false;
    private bool poppedUP = false;

    public enum moleStates
    {
        JUMPYATTACK,
        SIDESWIPE,
        WACKAMOLE,
        POPUP
    }

    private moleStates moleState = moleStates.POPUP;
    private moleStates wantedMoleState = moleStates.POPUP;

    void Start()
    {
        if (rigidbody == null)
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }

        rigidbody.bodyType = RigidbodyType2D.Dynamic;
        playerLayer = LayerMask.GetMask("Player");

        targetBottomY = bottomLeftAreaBound.y - upwardOffset;
        popUpHeight = bottomLeftAreaBound.y + 1f;
        
        setState(moleStates.POPUP);
    }

    void FixedUpdate()
    {
        switch (moleState)
        {
            case moleStates.JUMPYATTACK:
                JumpyAttack();
                if (hasStopped)
                {
                    setState(moleStates.POPUP);
                }
                break;
                
            case moleStates.POPUP:
                if (poppedUP)
                {
                    setState(moleStates.JUMPYATTACK);
                }
                break;
        }
    }

    public void setState(moleStates newState) 
    {
        wantedMoleState = newState;
        moleState = wantedMoleState;

        if (moleState == moleStates.POPUP)
        {
            hasStopped = false;
            StartCoroutine(popup(0));
        }
        else if (moleState == moleStates.JUMPYATTACK)
        {
            rigidbody.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    void JumpyAttack()
    {
        float currentXVelocity = horizontalVelocity;
        float currentYVelocity = rigidbody.linearVelocity.y;

        if (rigidbody.position.y <= targetBottomY && currentYVelocity <= 0f)
        {
            float gravity = Mathf.Abs(Physics2D.gravity.y * rigidbody.gravityScale);
            float timeInAir = (2f * bounceVelocity) / gravity;
            float physicalCycleLength = Mathf.Abs(horizontalVelocity) * timeInAir;

            float distanceToBarrier = 0f;

            if (horizontalVelocity < 0)
            {
                distanceToBarrier = rigidbody.position.x - bottomLeftAreaBound.x;
            }
            else
            {
                distanceToBarrier = topRightAreaBound.x - rigidbody.position.x;
            }

            if (distanceToBarrier < physicalCycleLength)
            {
                currentXVelocity = 0f;
                currentYVelocity = 0f;
                rigidbody.linearVelocity = Vector2.zero;
                rigidbody.bodyType = RigidbodyType2D.Kinematic; 
                rigidbody.MoveRotation(90f);
                hasStopped = true;
            }
            else
            {
                currentYVelocity = bounceVelocity;
            }
        }

        if (horizontalVelocity < 0 && rigidbody.position.x <= bottomLeftAreaBound.x)
        {
            currentXVelocity = 0f;
            currentYVelocity = 0f;
            hasStopped = true;
        }
        else if (horizontalVelocity > 0 && rigidbody.position.x >= topRightAreaBound.x)
        {
            currentXVelocity = 0f;
            currentYVelocity = 0f;
            hasStopped = true;
        }

        rigidbody.linearVelocity = new Vector2(currentXVelocity, currentYVelocity);

        Vector2 velocity = rigidbody.linearVelocity;
        if (velocity.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            targetAngle -= 90f; 
            float smoothedAngle = Mathf.LerpAngle(rigidbody.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);
            rigidbody.MoveRotation(smoothedAngle);
        }
    }

    public IEnumerator popup(float popUpPos)
    {
        poppedUP = false;
        rigidbody.MoveRotation(0);
        rigidbody.MovePosition(new Vector2(popUpPos, rigidbody.position.y));
        yield return new WaitForFixedUpdate();

        rigidbody.bodyType = RigidbodyType2D.Dynamic;
        rigidbody.linearVelocity = new Vector2(0, popUpForce);

        while (rigidbody.position.y < popUpHeight)
        {
            yield return new WaitForFixedUpdate();
        }

        Vector2 targetPos = new Vector2(rigidbody.position.x, bottomLeftAreaBound.y);
        
        rigidbody.linearVelocity = Vector2.zero;
        rigidbody.bodyType = RigidbodyType2D.Kinematic;

        while (Vector2.Distance(rigidbody.position, targetPos) > 0.01f)
        {
            Vector2 newPos = Vector2.MoveTowards(rigidbody.position, targetPos, popUpVelocity * Time.fixedDeltaTime);
            rigidbody.MovePosition(newPos);
            yield return new WaitForFixedUpdate();
        }

        rigidbody.MovePosition(targetPos);
        poppedUP = true;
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