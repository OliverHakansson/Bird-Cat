using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : MonoBehaviour
{
    public GameObject playerParent;
    public bool birdOnBottom = false;
    public bool grounded = false;
    public Collider2D groundColider;
    private float swapCooldown = 0;
    public Animator playerAnimator;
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
    public float airDecel = 15f;
    public float glideFallSpeed = 2.5f;
    public float glideSmoothing = 30f;
    public float wallSlideSpeed = 1f;
    public float wallJumpXSpeed = 4f;
    public float wallJumpYSpeed = 5f;
    public float wallJumpLockTime = 0.15f;
    public float birdBottomSpeedMultiplier = 0.6f;
    public Vector2 spawnPoint = new Vector2(-28.2f, 1.51f);

    private float wallJumpLock;

    private Rigidbody2D playerRigidbody;
    private Collider2D playerCollider;
    private LayerMask groundLayer;
    private LayerMask spikeLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = playerParent.GetComponent<Rigidbody2D>();
        playerCollider = playerParent.GetComponent<Collider2D>();
        groundLayer = LayerMask.GetMask("Ground");
        spikeLayer = LayerMask.GetMask("Spike");
    }

    // Update is called once per frame
    void Update()
    {
        SetGrounded();
        swapCooldown -= Time.deltaTime;

        if (Keyboard.current.kKey.wasPressedThisFrame && swapCooldown < 0)
        {
            birdOnBottom = !birdOnBottom;
            swapCooldown = 0.25f;
        }

        if (IsTouching(spikeLayer))
        {
            playerParent.transform.position = spawnPoint;
            playerRigidbody.linearVelocity = Vector2.zero;
            SetState(playerStates.BIRDONCATGROUNDED);
            jumps = 0;
        }

        handleStateTransitions();
        HandleStates();
    }

    void handleStateTransitions()
    {
        if (birdOnBottom)
        {
            if (grounded)
            {
                if (playerState != playerStates.CATONBIRDGROUNDED)
                    SetState(playerStates.CATONBIRDGROUNDED);
            }
            else
            {
                if (playerState != playerStates.CATONBIRDAIRBORN)
                    SetState(playerStates.CATONBIRDAIRBORN);
            }
        }
        else
        {
            if (grounded)
            {
                if (playerState != playerStates.BIRDONCATGROUNDED)
                    SetState(playerStates.BIRDONCATGROUNDED);
            }
            else
            {
                if (playerState != playerStates.BIRDONCATAIRBORN)
                    SetState(playerStates.BIRDONCATAIRBORN);
            }
        }
    }

    void HandleStates()
    {
        switch (playerState)
        {
            case playerStates.BIRDONCATGROUNDED:
                move(playerSpeed, groundAccel, groundDecel);
                jump();
                if (!IsTouching(groundLayer))   // walked off a ledge
                {
                    jumps = 1;       // counts as having used the ground jump
                    SetState(playerState == playerStates.BIRDONCATGROUNDED
                        ? playerStates.BIRDONCATAIRBORN
                        : playerStates.CATONBIRDAIRBORN);
                }
                break;
            case playerStates.CATONBIRDGROUNDED:
                move(playerSpeed * birdBottomSpeedMultiplier, groundAccel, groundDecel);
                jump();
                if (!IsTouching(groundLayer))   // walked off a ledge
                {
                    jumps = 1;       // counts as having used the ground jump
                    SetState(playerState == playerStates.BIRDONCATGROUNDED
                        ? playerStates.BIRDONCATAIRBORN
                        : playerStates.CATONBIRDAIRBORN);
                }
                break;

            case playerStates.BIRDONCATAIRBORN:
                glide();
                HandleWall();
                move(playerSpeed * flyingMultiplier, airAccel, airDecel);
                if (IsTouching(groundLayer) && playerRigidbody.linearVelocityY <= 0.01f)
                {
                    jumps = 0;
                    SetState(playerStates.BIRDONCATGROUNDED);
                }
                break;

            case playerStates.CATONBIRDAIRBORN:
                if (jumps < birdMaxJumps) jump();
                move(playerSpeed * flyingMultiplier, airAccel, airDecel);
                if (IsTouching(groundLayer) && playerRigidbody.linearVelocityY <= 0.01f)
                {
                    jumps = 0;
                    SetState(playerStates.CATONBIRDGROUNDED);
                }
                break;
        }
    }

    private void SetGrounded()
    {
        grounded = groundColider.IsTouchingLayers(groundLayer);
    }

    private void SetState(playerStates newState)
    {
        playerState = newState;
    }

    private bool IsTouching(LayerMask layer)
    {
        Bounds b = playerCollider.bounds;
        Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, 0.1f);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, layer);
    }

    private void glide()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            playerAnimator.SetBool("Floating", true);
            float vy = playerRigidbody.linearVelocityY;
            if (vy < -glideFallSpeed)
            {
                playerRigidbody.linearVelocityY = Mathf.MoveTowards(
                    vy, -glideFallSpeed, glideSmoothing * Time.deltaTime);
            }
        }
        else
        {
            playerAnimator.SetBool("Floating", false);
        }
    }

    // -1 = left wall 1 = right wall, 0 = no wall
    private int GetWallDir()
    {
        Bounds b = playerCollider.bounds;
        Vector2 size = new Vector2(0.1f, b.size.y * 0.8f);
        Vector2 right = new Vector2(b.max.x + 0.05f, b.center.y);
        Vector2 left = new Vector2(b.min.x - 0.05f, b.center.y);

        if (Physics2D.OverlapBox(right, size, 0f, groundLayer)) return 1;
        if (Physics2D.OverlapBox(left, size, 0f, groundLayer)) return -1;
        return 0;
    }

    // Returns true if a wall jump happened this frame
    private bool HandleWall()
    {
        int dir = GetWallDir();
        float input = 0f;
        if (Keyboard.current.dKey.isPressed) input += 1f;
        if (Keyboard.current.aKey.isPressed) input -= 1f;

        if (!(dir != 0 && input == dir && playerRigidbody.linearVelocityY <= 0.01f && !IsTouching(groundLayer))) return false;

        jumps = 0;   // clinging refreshes your jumps

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            playerRigidbody.linearVelocity = new Vector2(-dir * wallJumpXSpeed, wallJumpYSpeed);
            wallJumpLock = wallJumpLockTime;
            jumps = 1;                      // the wall jump counts as a jump
            return true;
        }

        // slide down slowly
        if (playerRigidbody.linearVelocityY < -wallSlideSpeed)
            playerRigidbody.linearVelocityY = -wallSlideSpeed;
        return false;
    }


    private bool move(float maxSpeed, float accel, float decel)
    {
        float input = 0f;
        if (Keyboard.current.dKey.isPressed && !Keyboard.current.aKey.isPressed)
        {
            input += 1f;
        }
        else if (Keyboard.current.aKey.isPressed && !Keyboard.current.dKey.isPressed)
        {
            input -= 1f;
        }

        float rate = input == 0f ? decel : accel;
        playerRigidbody.linearVelocityX = Mathf.MoveTowards(
            playerRigidbody.linearVelocityX, input * maxSpeed, rate * Time.deltaTime);

        return input != 0f;
    }

    private void jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            playerRigidbody.linearVelocityY = 5;
            if (birdOnBottom)
            {
                SetState(playerStates.CATONBIRDAIRBORN);
            }
            else
            {
                SetState(playerStates.BIRDONCATAIRBORN);
            }
            jumps++;
        }
    }
}
