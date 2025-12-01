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

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Debug.Log(Self.Value.name + "'s current destination: " + Destination.Name);
        if ( Self.Value.GetComponent<BehaviorGraphAgent>().Graph.name.Contains("Courting") && (Destination == null || Destination.Value == null))
        {
            GameObject actualDestination;
            Self.Value.GetComponent<BehaviorGraphAgent>().BlackboardReference.GetVariableValue("Other", out actualDestination);
            Debug.Log("Funnily enough, I could potentially get it through self: " + actualDestination);
            return Self.Value.GetComponent<GenericNPC>().moveTo(new Vector2(actualDestination.transform.position.x, actualDestination.transform.position.z), Tolerance) ? Status.Success : Status.Running;

        }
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

