using UnityEngine;

public class Buffer : Passenger
{
    public int increaseAmt = 1;
    public override void DoSeatedEffect(Seat _seat, bool canTrigger = true)
    {
        base.DoSeatedEffect(_seat, canTrigger);
        StartCoroutine(trainManager.DoEffectOnNeighbours(IncreaseCoin, seat));
    }

        
    public void IncreaseCoin(Passenger passenger)
    {
        if (passenger == null || passenger == this)
        {
            return;
        }
        passenger.UpdateCoins(increaseAmt);
    }
        

    
}
