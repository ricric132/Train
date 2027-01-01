using System.Collections;
using UnityEngine;

public class OnBoardCounter : IOnBoardEffect
{
    //int attatched 
    int remainingCount;

    public OnBoardCounter(int maxCount)
    {

    }

    public bool OnBoardCheckTrigger(Passenger p)
    {
        return true;
    }

    public IEnumerator OnBoardTrigger(Passenger p)
    {
        remainingCount -= 1;

        if(remainingCount == 0)
        {
            GameManager.Instance.triggerEffectHandler.RemoveEffect(this);
        }

        yield return null;
    }
}
