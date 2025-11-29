using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Ishungry", story: "sheep is hungry", category: "Variable Conditions", id: "e8eba1e4d1fc1a354a3e0121f29db7b5")]
public partial class IsHungryCondition : Condition
{
    [SerializeReference]
    public BlackboardVariable<GameObject> sheepObject;

    public float hungerLimit = 0.4f;

    public override bool IsTrue()
    {
        return sheepObject.Value.GetComponent<GenericNPC>().hunger <= hungerLimit;
    }

}
