using UnityEngine;

public class TempBuff
{
    public bool stationPersistent = false;
    public int uses = 1;
    public int triggersNeeded = 1;
    public int triggerCounter;

    public ITriggerTracker uniqueCondition; 

    public TempBuff(bool stationPersistent, int uses, int triggersNeeded, ITriggerTracker uniqueCondition)
    {
        this.stationPersistent = stationPersistent;
        this.uses = uses;
        this.triggersNeeded = triggersNeeded;
        this.uniqueCondition = uniqueCondition;
        triggerCounter = 0;
    }

    public void ConsumeUse(int amt)
    {
        uses -= amt;
        if(uses <= 0)
        {
            RemoveBuff();
        }
    }

    public void RemoveBuff()
    {
        GameManager.Instance.triggerEffectHandler.RemoveEffect(this);

    }

}
