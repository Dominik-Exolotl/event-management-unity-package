using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEditor;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Bah", story: "'Baaaah'", category: "Action", id: "b61a98ed874311d295bdd5d74a199fb3")]
public partial class BahAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> sheepObject;
    [SerializeReference]
    public float hunger;
    private GameObject sheep;
    private float bahTimer;
    protected override Status OnStart()
    {
        sheep = sheepObject.Value;

        bahTimer = sheep.GetComponent<GenericNPC>().soundDuration;
        Debug.Log(sheep.name + ": Bah!");
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        sheep.GetComponent<GenericNPC>().changeHunger(-Time.deltaTime * (sheep.GetComponent<GenericNPC>().eatRate * 0.1f));
        //sheep.GetComponent<Sheep>().printHunger();
        //Debug.Log(sheep.name + " is this hungry: " + hunger);
        //hunger -= Time.deltaTime * (sheep.GetComponent<Sheep>().eatRate * 0.1f);
        bahTimer -= Time.deltaTime;
        if (bahTimer < 0)
        {
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

