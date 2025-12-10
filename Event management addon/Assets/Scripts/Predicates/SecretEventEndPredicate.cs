
using UnityEngine;

public partial class SecretEventEndPredicate : PredicateScript
{
    [SerializeField]
    private float maxTime;

    private float startTime = -1;

    public override bool Evaluate()
    {
        Debug.Log("Should secret event be ended: " + Time.time + " - " + startTime + " or " + Input.GetKey(KeyCode.K));
        if (startTime == -1)
        {
            startTime = Time.time;
        }
        if (Time.time - startTime >= maxTime) { return true; }
        return Input.GetKey(KeyCode.K);
    }
}
