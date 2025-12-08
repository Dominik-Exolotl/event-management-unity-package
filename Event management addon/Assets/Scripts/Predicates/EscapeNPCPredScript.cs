using Unity.Behavior;
using UnityEngine;

public class EscapeNPCPredScript : NPCPredicateScript
{
    public GameObject instigator;
    public float maxDistance;
    public override bool Evaluate(GameObject npc)
    {
        if (npc == null || !npc.GetComponent<Sheep>())
        {
            return false;
        }
        return Vector3.Distance(npc.transform.position, instigator.transform.position) <= maxDistance;
    }
}
