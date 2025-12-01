
using System;
using Unity.Behavior;
using UnityEngine;
using static UnityEngine.Playables.FrameData;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Supposed to court", story: "[Self] is less than [Distance] from sheep of opposite sex in [Herd] and odds bellow [Chance]", category: "Conditions", id: "3e6c33eaf2b8acafa43e85e8f43d1728")]
public partial class SupposedToCourtCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<GameObject> Herd;
    [SerializeReference] public BlackboardVariable<float> Chance;

    public override bool IsTrue()
    {
        if (UnityEngine.Random.value > Chance)
        {
            return false;
        }
        var herdTransform = Herd.Value.transform;
        for (int i = 0; i < herdTransform.childCount; i++)
        {
            var other = herdTransform.GetChild(i).GetComponent<Sheep>();
            if (other == null || other == Self.Value)
            {
                continue;
            }
            if (Vector3.Distance(other.transform.position, Self.Value.transform.position) <= Distance)
            {
                Self.Value.GetComponent<Sheep>().wantsToCourt = true;
                return true;
            }
        }
        return false;
    }

    public override void OnStart()
    {

    }

    public override void OnEnd()
    {
    }
}
