using System.Collections.Generic;
using System.Net.Http.Headers;
using UnityEngine;

public class SkeletonDragon : Passenger
{
    public override void DoSeatedEffect(Seat _seat, bool canTrigger = true)
    {
        base.DoSeatedEffect(_seat, canTrigger);

        TrainCar curCar = trainManager.GetTrainCar(_seat);

        for(int i = 0; i < curCar.GetBoneAmt(); i++)
        {
            TrainCar frontCar = trainManager.GetAheadTrainCar(curCar);
            while (frontCar != null)
            {
                frontCar.UpdateWarmAmt(1);
                frontCar = trainManager.GetAheadTrainCar(frontCar);
            }


            TrainCar backCar = trainManager.GetBehindTrainCar(curCar);
            while (backCar != null)
            {
                backCar.UpdateChillAmt(1);
                backCar = trainManager.GetBehindTrainCar(frontCar);
            }
        }

        curCar.UpdateBoneAmt(-curCar.GetBoneAmt());


        //for(int i = 0; i)
        /*
        int seatNum = trainManager.seats.IndexOf(_seat);
        List<Passenger> ahead = trainManager.GetAllPassengers(0, seatNum);
        List<Passenger> behind = trainManager.GetAllPassengers(start: seatNum + 1);

        for (int i = 0; i < _seat.GetBones(); i++)
        {
            //Debug.Log("Buffed");
            Passenger randAhead = ahead[Random.Range(0, ahead.Count)];
            Passenger randBehind = behind[Random.Range(0, behind.Count)];

            randAhead.Warm();
            randBehind.Chill();
        }
        */
    }
}
