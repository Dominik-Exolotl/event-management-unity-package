using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEditor;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Growl", story: "The wolf growls", category: "Action", id: "9af410bc8ad031a3c074880b5b6ab807")]
public partial class GrowlAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> wolfObject;
    [SerializeReference]
    public float hunger;
    private GameObject wolf;
    private float growlTimer;

    protected override Status OnStart()
    {
        wolf = wolfObject.Value;

        growlTimer = wolf.GetComponent<GenericNPC>().soundDuration;
        Debug.Log(wolf.name + ": Grrrr!");
        return Status.Running;
    }


    protected override Status OnUpdate()
    {
        growlTimer -= Time.deltaTime;
        if (growlTimer < 0)
        {
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

