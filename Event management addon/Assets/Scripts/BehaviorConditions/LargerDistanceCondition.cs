using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Distance More than", story: "[Self] is more than [Number] from [Destination]", category: "Conditions", id: "e6947c0e776b69466d6143cef2d85394")]
public partial class LargerDistanceCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Number;
    [SerializeReference] public BlackboardVariable<GameObject> Destination;

    public override bool IsTrue()
    {
        if (Self.Value == null || Destination.Value == null)
        {
            return false;
        }
        float distance = Vector3.Distance(Self.Value.GetComponent<Transform>().position, Destination.Value.GetComponent<Transform>().position);
        return distance >= Number.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
