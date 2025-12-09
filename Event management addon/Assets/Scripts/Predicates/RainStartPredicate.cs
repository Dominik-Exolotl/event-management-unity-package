using UnityEngine;

public class RainStartPredicate : PredicateScript
{
    [SerializeField] private float rainChance = 0.001f;
    public override bool Evaluate()
    {
        return Random.Range(0f, 1f) < rainChance || Input.GetKeyDown(KeyCode.R);
    }
}
