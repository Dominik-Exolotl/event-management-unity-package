using UnityEngine;

public class WolfAttackSpawnDenialPredicate : PredicateScript
{
    [SerializeField] private BaseEvent WolfAttackEvent;

    public override bool Evaluate()
    {
        return WolfAttackEvent.instanceCnt > 0;
    }
}
