using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Graze", story: "Graze", category: "Action", id: "8cbaac744add0f04ab1ef68177bac803")]
public partial class GrazeAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> sheepObject;
    private GameObject sheep;
    private GenericNPC sheepVars;
    protected override Status OnStart()
    {
        sheep = sheepObject.Value;
        sheepVars = sheep.GetComponent<GenericNPC>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        if (sheepVars.hunger >= 1.0 || (sheepVars.hunger >= 0.8 && UnityEngine.Random.Range(0.0f, 1.0f) >= 0.75f))
        {
            // sheepVars.printHunger();
            return Status.Success;
        }
        sheepVars.changeHunger(sheepVars.eatRate * Time.deltaTime);
        //hunger += sheepVars.eatRate * Time.deltaTime;
        //Debug.Log(sheep.name + ": Eating - " + hunger);
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

