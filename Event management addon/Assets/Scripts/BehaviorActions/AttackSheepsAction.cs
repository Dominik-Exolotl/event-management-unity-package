using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackSheeps", story: "[Self] attacks sheeps", category: "Action", id: "058ac6268438470fb9e39304ca6825b1")]
public partial class AttackSheepsAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    private GameObject wolfObject;
    private Wolf wolfScript;
    private GameObject CurentTarget;
    private int CurentTargetCtr = 0;

    private GameObject GetTarget()
    {
        return wolfScript.sheepGOs[CurentTargetCtr];
    }

    protected override Status OnStart()
    {

        wolfObject = Self.Value.gameObject;
        wolfScript = wolfObject.GetComponent<Wolf>();
        CurentTarget = GetTarget();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (CurentTarget == null)
        {
            wolfScript.decrementSheepInSight();
            CurentTargetCtr++;
            GetTarget();
            if (CurentTargetCtr >= wolfScript.sheepGOs.Count || wolfScript.sheepInSight == 0)
            {
                return Status.Success;
            }
        }
        return wolfScript.moveTo(new Vector2(CurentTarget.transform.position.x, CurentTarget.transform.position.z), 0.0f) ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

