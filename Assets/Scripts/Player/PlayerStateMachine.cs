using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : MonoBehaviour
{
    public GameObject playerParent;
    public bool birdOnBottom = false;

    public SpriteRenderer playerSprite;
    public Sprite birdOnCatSprite;
    public Sprite catOnBirdSprite;
    public enum playerStates
    {
        BIRDONCATGROUNDED,
        BIRDONCATAIRBORN,
        CATONBIRDGROUNDED,
        CATONBIRDAIRBORN
    }
    public playerStates playerState = playerStates.BIRDONCATGROUNDED;
    public float playerSpeed = 3;
    public float flyingMultiplier = 0.85f;
    public float jumps = 0;
    public float CatMaxJumps = 1;
    public float birdMaxJumps = 2;
    public float groundAccel = 80f;
    public float groundDecel = 120f;
    public float airAccel = 30f;
    public float airDecel = 15f;   // lower = floatier in the air

    private Rigidbody2D playerRigidbody;
    private Collider2D playerCollider;
    private LayerMask groundLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = playerParent.GetComponent<Rigidbody2D>();
        playerCollider = playerParent.GetComponent<Collider2D>();
        groundLayer = LayerMask.GetMask("Ground");
        UpdateSprite();
    }

    private void SetState(playerStates newState)
    {
        playerState = newState;
        UpdateSprite();
    }

    private bool IsGrounded(){
        Bounds b = playerCollider.bounds;
        Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, 0.1f);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
    }


    private void move(float maxSpeed, float accel, float decel){
        float input = 0f;
        if (Keyboard.current.dKey.isPressed) input += 1f;
        if (Keyboard.current.aKey.isPressed) input -= 1f;

        if (input != 0f)
        {
            playerSprite.flipX = input < 0f;
        }

        float rate = input == 0f ? decel : accel;
        playerRigidbody.linearVelocityX = Mathf.MoveTowards(
            playerRigidbody.linearVelocityX, input * maxSpeed, rate * Time.deltaTime);
    }

    private void jump(){
        if (Keyboard.current.spaceKey.wasPressedThisFrame){
            playerRigidbody.linearVelocityY = 5;
            if(birdOnBottom){
                SetState(playerStates.CATONBIRDAIRBORN);
            }else{
                SetState(playerStates.BIRDONCATAIRBORN);
            }
            jumps ++;
        }
    }

    private void UpdateSprite()
    {
        switch (playerState)
        {
            case playerStates.BIRDONCATGROUNDED:
            case playerStates.BIRDONCATAIRBORN:
                playerSprite.sprite = birdOnCatSprite;
                birdOnBottom = false;
                break;
            case playerStates.CATONBIRDAIRBORN:
            case playerStates.CATONBIRDGROUNDED:
                playerSprite.sprite = catOnBirdSprite;
                birdOnBottom = true;
                break;
        }
    }

    // Update is called once per frame
   void Update(){
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            switch (playerState)
            {
                case playerStates.BIRDONCATGROUNDED: SetState(playerStates.CATONBIRDGROUNDED); break;
                case playerStates.BIRDONCATAIRBORN:  SetState(playerStates.CATONBIRDAIRBORN);  break;
                case playerStates.CATONBIRDGROUNDED: SetState(playerStates.BIRDONCATGROUNDED); break;
                case playerStates.CATONBIRDAIRBORN:  SetState(playerStates.BIRDONCATAIRBORN);  break;
            }
        }

        switch (playerState)
        {
            case playerStates.BIRDONCATGROUNDED:
            case playerStates.CATONBIRDGROUNDED:
                move(playerSpeed, groundAccel, groundDecel);
                jump();
                if (!IsGrounded())   // walked off a ledge
                {
                    jumps = 1;       // counts as having used the ground jump
                    SetState(playerState == playerStates.BIRDONCATGROUNDED
                        ? playerStates.BIRDONCATAIRBORN
                        : playerStates.CATONBIRDAIRBORN);
                }
                break;

            case playerStates.BIRDONCATAIRBORN:
                move(playerSpeed * flyingMultiplier, airAccel, airDecel);
                if (IsGrounded() && playerRigidbody.linearVelocityY <= 0.01f)
                {
                    jumps = 0;
                    SetState(playerStates.BIRDONCATGROUNDED);
                }
                break;

            case playerStates.CATONBIRDAIRBORN:
                if (jumps < birdMaxJumps) jump();
                move(playerSpeed * flyingMultiplier, airAccel, airDecel);
                if (IsGrounded() && playerRigidbody.linearVelocityY <= 0.01f)
                {
                    jumps = 0;
                    SetState(playerStates.CATONBIRDGROUNDED);
                }
                break;
        }
    }
}
