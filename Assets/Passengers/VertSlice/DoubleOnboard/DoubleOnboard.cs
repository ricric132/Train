using System.Reflection;
using UnityEngine;

public class DoubleOnboard : Passenger
{
    public override void DoSeatedEffect(Seat _seat, bool canTrigger = true)
    {
        base.DoSeatedEffect(_seat, canTrigger);
        GameManager.Instance.triggerEffectHandler.AddEffect(new OnBoardBuff(Check, Action, false, 1, 1, null));

    }

    bool Check(Passenger p)
    {
        MethodInfo method = p.GetType().GetMethod(
            nameof(DoSeatedEffect),
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        );      

        return method != null && method.DeclaringType != typeof(Passenger);
    }

    void Action(Passenger p)
    {
        Debug.Log("doubleddd");
        p.DoSeatedEffect(p.seat, false);

    }
}
