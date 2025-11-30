using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move to player", story: "Sheep moves towards the [player] GO", category: "Action", id: "9eb5e03f9348bb6eb488fb08ff87d77d")]
public partial class MoveToPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> sheepObject;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    private GameObject sheep;
    private Vector3 playerPosition;

    protected override Status OnStart()
    {
        sheep = sheepObject.Value;
        playerPosition = Player.Value.transform.position;
        Debug.Log(sheep.name + " started going towards " + Player.Value.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return sheep.GetComponent<GenericNPC>().moveTo(new Vector2(Player.Value.transform.position.x, Player.Value.transform.position.x), 0.25f) ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

