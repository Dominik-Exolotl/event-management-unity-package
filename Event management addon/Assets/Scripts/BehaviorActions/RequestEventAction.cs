using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Request event", story: "[Self] request [EventRequest]", category: "Action", id: "8119950668fcdf99ae5e3b890617492b")]
public partial class RequestEventAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> EventRequest;

    protected override Status OnStart()
    {
        Debug.Log(EventRequest.Value.name + " has been requested by " + Self.Value.name);
        Self.Value.GetComponent<GenericNPC>().eventManager.Request(EventRequest.Value.GetComponent<BaseEvent>());
        return Status.Success;
    }

}

