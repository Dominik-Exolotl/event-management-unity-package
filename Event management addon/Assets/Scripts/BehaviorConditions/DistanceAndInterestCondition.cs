using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Distance Less than", story: "[Self] is less than [Number] from [Destination] and is interested", category: "Conditions", id: "6f9d711afa93d0a2aa4c6ca1b98ec27b")]
public partial class DistanceAndInterestCondition: Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Number;
    [SerializeReference] public BlackboardVariable<GameObject> Destination;

    public override bool IsTrue()
    {
        if (Self.Value == null || Destination.Value == null || Self.Value.GetComponent<Sheep>() == null || !Self.Value.GetComponent<Sheep>().isInterested())
        {
            return false;
        }
        float distance = Vector3.Distance(Self.Value.GetComponent<Transform>().position, Destination.Value.GetComponent<Transform>().position);
        return distance <= Number.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
