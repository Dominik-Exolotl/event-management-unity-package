using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "VariableNotNull", story: "[Variable] is not null", category: "Conditions", id: "b5f422ea38409bacfe0d73aa1febbb51")]
public partial class VariableNotNullCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Variable;

    public override bool IsTrue()
    {
        return Variable != null && Variable.Value != null;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
