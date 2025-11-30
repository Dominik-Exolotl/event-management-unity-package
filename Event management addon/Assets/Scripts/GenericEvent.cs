using System;
using System.Collections.Generic;
using UnityEngine;

public class GenericEvent : BaseEvent
{
    [SerializeField]
    private List<NPCPredicateScript> predicates = new List<NPCPredicateScript>();
    public Dictionary<string, NPCPredicateScript> npc_predicates { get; private set; } = new Dictionary<string, NPCPredicateScript>();


    void Start()
    {
        base.StartLogic();
        is_generic = true;
    }

    private void Awake()
    {
        base.AwakeLogic();
        for (int i = 0; i < npcNames.Count; i++)
        {
            npc_predicates.Add(npcNames[i], predicates[i]);
        }
    }

    // Only to be called on an instance of the event
    public void AssignNPC(string assign_to, GameObject assignee)
    {
        if (assignee != null && npc_predicates[assign_to].Evaluate(assignee))
        {
            Debug.Log("Assigning NPC " + assignee.name + " as " + assign_to + " in event " + this.name);
            assignedNPCs[assign_to] = assignee;
            NPCAssignedAs[assignee] = assign_to;
            npcGOs[npcNames.IndexOf(assign_to)] = assignee; // for visibility in editor
        }
    }


}
