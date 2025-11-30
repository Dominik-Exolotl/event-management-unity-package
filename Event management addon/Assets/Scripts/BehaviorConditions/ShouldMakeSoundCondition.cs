using System;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "ShouldMakeSound", story: "self should make a sound with [Probability] odds", category: "Conditions", id: "4c3a99223819f7c99b74f3b59f91fe85")]
public partial class ShouldMakeSoundCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Probability;

    public override bool IsTrue()
    {
        float randomNum = UnityEngine.Random.Range(0.0f, 1.0f);
        // Debug.Log(randomNum);
        return randomNum <= Probability.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
