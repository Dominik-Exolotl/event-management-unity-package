using UnityEngine;

public class WolfAttackEndPredicate : PredicateScript
{

    [SerializeField] private GameObject wolf;

    public override bool Evaluate()
    {
        if (wolf == null || wolf.GetComponent<Wolf>() == null)
        {
            return true;
        }
        return wolf.GetComponent<Wolf>().sheepInSight <= 0;
    }
}
