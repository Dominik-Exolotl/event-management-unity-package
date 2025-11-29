using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEditor;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "Wander randomly", category: "Action", id: "21c3682c8ef6762e1d33171f158e03c4")]
public partial class WanderAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> sheepObject;
    //[SerializeField]
    //public float hunger;
    private GameObject sheep;
    public float minWanderRadius = 5f;
    public float maxWanderRadius = 5f;
    public float minTillWander = 3f;
    public float maxTillWander = 5f;
    private float wanderTimer = 0f;
    private Vector2 targetPosition;


    protected override Status OnStart()
    {
        sheep = sheepObject.Value;
        targetPosition = (Vector2)sheep.transform.position + UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(minWanderRadius, maxWanderRadius);
        wanderTimer = UnityEngine.Random.Range(minTillWander, maxTillWander);
        //Debug.Log(sheep.name + " started wandering until " + wanderTimer);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f) return Status.Success;
        return sheep.GetComponent<GenericNPC>().moveTo(targetPosition, 0.1f) ? Status.Success : Status.Running;

    }

    protected override void OnEnd()
    {
    }
}

