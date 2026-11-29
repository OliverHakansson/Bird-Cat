using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : MonoBehaviour
{
    public GameObject playerParent;
    public Animator playerAnimator;

    public enum playerStates
    {
        BIRDONCATGROUNDED,
        BIRDONCATAIRBORN,
        CATONBIRDGROUNDED,
        CATONBIRDAIRBORN
    }
    public playerStates playerState = playerStates.BIRDONCATGROUNDED;
    public float playerSpeed = 10;
    public float playerAceration = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        switch (playerState)
        {
            case playerStates.BIRDONCATGROUNDED:
                if (Keyboard.current.dKey.IsPressed())
                {
                    if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX < playerSpeed)
                    {
                        playerParent.GetComponent<Rigidbody2D>().linearVelocityX += playerAceration * Time.deltaTime;
                        if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX > playerSpeed)
                        {
                            playerParent.GetComponent<Rigidbody2D>().linearVelocityX = playerSpeed;
                        }
                    }

                }
                else if (Keyboard.current.aKey.IsPressed())
                {
                    if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX > -playerSpeed)
                    {
                        playerParent.GetComponent<Rigidbody2D>().linearVelocityX -= playerAceration * Time.deltaTime;
                        if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX < -playerSpeed)
                        {
                            playerParent.GetComponent<Rigidbody2D>().linearVelocityX = -playerSpeed;
                        }
                    }
                }
                else
                {
                    if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX < -0.001f)
                    {
                        playerParent.GetComponent<Rigidbody2D>().linearVelocityX += playerAceration * Time.deltaTime;
                        if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX > 0)
                        {
                            playerParent.GetComponent<Rigidbody2D>().linearVelocityX = 0;
                        }
                    }
                    else if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX > 0.001f)
                    {
                        playerParent.GetComponent<Rigidbody2D>().linearVelocityX -= playerAceration * Time.deltaTime;
                        if (playerParent.GetComponent<Rigidbody2D>().linearVelocityX < 0)
                        {
                            playerParent.GetComponent<Rigidbody2D>().linearVelocityX = 0;
                        }
                    }
                }
                break;
        }


    }
}
