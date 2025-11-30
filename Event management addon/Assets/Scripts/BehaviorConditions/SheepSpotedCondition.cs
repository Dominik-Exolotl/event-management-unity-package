using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "SheepSpoted", story: "If a sheep is in range of [Self]", category: "Conditions", id: "709ceea223934906f76cc341c54ae087")]
public partial class SheepSpotedCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    public override bool IsTrue()
    {
        Debug.Log(Self.Value.name + "spotted " + Self.Value.GetComponent<Wolf>().sheepInSight + " sheep");
        return Self.Value.GetComponent<Wolf>().sheepInSight > 0;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
