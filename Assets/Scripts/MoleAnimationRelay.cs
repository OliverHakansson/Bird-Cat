using UnityEngine;

public class MoleAnimationRelay : MonoBehaviour
{
    public Mole moleScript;

    public void OnAnimationEnd(Mole.moleStates finishedState)
    {
        moleScript.OnAnimationEnd(finishedState);
    }
}
