using UnityEngine;
using System.Collections;

public class Mole : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rigidbody;
    public enum moleStates
    {
        DIVE,
        WACKAMOLE,
        POPUP,

        IDLE
    }

    public moleStates moleState = moleStates.IDLE;
    public moleStates wantedMoleState = moleStates.POPUP;

    void Start()
    {
        
    }

    void FixedUpdate()
    {
        handleStateTransition();
        handleStates();
    }

    public void handleStateTransition()
    {
        if (moleState == wantedMoleState) return;

        moleState = wantedMoleState;

        // Fire triggers ONCE when entering the state
        switch (moleState)
        {
            case moleStates.IDLE:

                break;
            case moleStates.POPUP:
                animator.SetTrigger("POPUP");
                break;
            case moleStates.WACKAMOLE:
                break;
            case moleStates.DIVE:
                animator.SetTrigger("DIVE");
                break;
        }
    }

    public void handleStates()
    { 
        switch(moleState)
        {
            case moleStates.IDLE:
                break;
            case moleStates.POPUP:
                break;
            case moleStates.WACKAMOLE:
                break;
            case moleStates.DIVE:
                break;
        }
    }

    public void setState(moleStates newState) 
    {
        wantedMoleState = newState;
    }

    public void OnAnimationEnd(moleStates finishedState)
    {
        switch (finishedState)
        {
            case moleStates.POPUP:
                Debug.Log("PopUp finished!");
                setState(moleStates.IDLE);
                break;

            case moleStates.DIVE:
                setState(moleStates.IDLE);
                break;

            case moleStates.WACKAMOLE:
                setState(moleStates.IDLE);
                break;
        }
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