using UnityEngine;

public class TimedEndPredicate : PredicateScript
{
    [SerializeField]
    private float maxTime;

    private float startTime = -1;

    public override bool Evaluate()
    {
        if (startTime == -1)
        {
            startTime = Time.time;
        }
        if (Time.time - startTime >= maxTime) { return true; }
        return false;
    }
}
