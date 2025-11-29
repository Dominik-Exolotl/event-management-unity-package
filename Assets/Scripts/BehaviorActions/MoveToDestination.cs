using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEditor;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move to pasture", story: "Move [self] [tolerance] from [destination]", category: "Action", id: "06b0ec042b8af962f772c033bc9eba3c")]
public partial class MoveToDestination : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Tolerance;
    [SerializeReference] public BlackboardVariable<GameObject> Destination;
    // well this is surprising...
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Destination == null || Destination.Value == null)
        {
            return Status.Failure;
        }
        return Self.Value.GetComponent<GenericNPC>().moveTo(new Vector2(Destination.Value.transform.position.x, Destination.Value.transform.position.z), Tolerance) ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

