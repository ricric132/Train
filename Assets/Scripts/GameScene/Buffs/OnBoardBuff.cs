using System; 
using System.Collections;
using UnityEngine;

public class OnBoardBuff : TempBuff, IOnBoardEffect
{

    public Predicate<Passenger> checkMethod; 
    public Action<Passenger> actionMethod;

    public OnBoardBuff(Predicate<Passenger> check, Action<Passenger> action, bool persistent, int uses, int triggersNeeded, ITriggerTracker uniqueCondition)
        : base(persistent, uses, triggersNeeded, uniqueCondition)
    {   
        checkMethod = check;
        actionMethod = action;
    }
    
    public bool OnBoardCheckTrigger(Passenger p)
    {
        return checkMethod(p);
    }
    public IEnumerator OnBoardTrigger(Passenger p)
    {
        triggerCounter++;

        if(triggerCounter%triggersNeeded == 0)
        {
            actionMethod(p);
            ConsumeUse(1);
        }

        yield return null;
    }
}
