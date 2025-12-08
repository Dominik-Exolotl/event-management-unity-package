using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "SecretEventCondition", story: "Odds above [Probability] or button press", category: "Conditions", id: "21b1c36aca231c82ca071d8d3ff4c5be")]
public partial class SecretEventCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Probability;

    public override bool IsTrue()
    {
        float randomNum = UnityEngine.Random.Range(0.0f, 1.0f);
        return randomNum <= Probability.Value || Input.GetKey(KeyCode.L);
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
