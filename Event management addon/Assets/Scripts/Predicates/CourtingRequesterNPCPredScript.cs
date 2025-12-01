using Unity.Behavior;
using UnityEngine;

public class CourtingRequesterNPCPredScript : NPCPredicateScript
{
    public override bool Evaluate(GameObject npc)
    {
        if (npc == null || !npc.GetComponent<Sheep>())
        {
            return false;
        }
        if (npc.GetComponent<Sheep>().wantsToCourt)
        {
            Debug.Log("Courting requester chosen: " + npc.name);
            this.transform.parent.GetComponentInChildren<CourtingNPCPredScript>().instigator = npc;
            return true;
        }
        return false;
    }
}
