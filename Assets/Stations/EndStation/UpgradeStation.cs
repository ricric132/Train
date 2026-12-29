using UnityEngine;
using System.Collections;

public class UpgradeStation : Station
{
    public override void Awake()
    {
        base.Awake();
        numPassengers = 0;
    }

    public override IEnumerator StationEnter()
    {
        yield return null;
    }

    public override void GeneratePassengers()
    {
       

        //UpdateQueueSpots();
    }

    public void ConfirmComplete()
    {
        StartCoroutine(GameManager.Instance.LoopComplete());
    }

}
