using UnityEngine;

public class FireSpirit : Passenger
{
    public override void DoSeatedEffect(Seat _seat, bool canTrigger = true)
    {
        base.DoSeatedEffect(_seat, canTrigger);
        //StartCoroutine(trainManager.DoEffectOnNeighbours(IncreaseCoin, seat));
        trainManager.GetTrainCar(_seat).UpdateWarmAmt(1);
    }

    /*
    public void IncreaseCoin(Passenger passenger)
    {
        if (passenger == null || passenger == this)
        {
            return;
        }
        passenger.Warm();
    }
    */
    
}
