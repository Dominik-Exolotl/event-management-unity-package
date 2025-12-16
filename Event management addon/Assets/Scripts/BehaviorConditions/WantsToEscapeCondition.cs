using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "WantsToEscape", story: "Is [Self] is [Escapee] and odds above [Probability] and 2 sheep [Distance] far", category: "Conditions", id: "e0c5da1c17f894809f1fd718f5030c84")]
public partial class WantsToEscapeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Escapee;
    [SerializeReference] public BlackboardVariable<float> Probability;
    [SerializeReference] public BlackboardVariable<float> Distance;

    public override bool IsTrue()
    {
        return Self.Value == Escapee.Value && UnityEngine.Random.Range(0.0f, 1.0f) > Probability.Value && Physics.OverlapSphere(Self.Value.transform.position, Distance.Value).Length >= 3;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
