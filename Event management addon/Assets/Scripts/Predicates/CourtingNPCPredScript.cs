using Unity.Behavior;
using UnityEngine;

public class CourtingNPCPredScript : NPCPredicateScript
{
    [SerializeField] private GameObject instigator;
    [SerializeField] public float maxDistance;
    public override bool Evaluate(GameObject npc)
    {
        if (npc == null || instigator.layer == npc.layer || !npc.GetComponent<Sheep>())
        {
            return false;
        }
        return !npc.GetComponent<BehaviorGraphAgent>().Graph.name.Contains("Courting") && Vector3.Distance(npc.transform.position, instigator.transform.position) <= maxDistance;
    }
}
