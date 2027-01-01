using UnityEngine;

public class SkipDepart : Passenger
{
    public int departThreshold = 2;
    public override void DoSeatedEffect(Seat _seat, bool canTrigger = true)
    {
        base.DoSeatedEffect(_seat, canTrigger);
        StartCoroutine(trainManager.DoEffectOnNeighbours(DepartBelowThreshold, seat));
    }


    public void DepartBelowThreshold(Passenger passenger)
    {
        if (passenger == null || passenger == this)
        {
            return;
        }
        if(passenger.info.stopsRemaining <= departThreshold)
        {
            passenger.info.stopsRemaining = 0;
            passenger.OnDepart();
        }
    }

}
