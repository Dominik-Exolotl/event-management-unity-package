using System;
using System.Collections.Generic;
using UnityEngine;

public class GenericEvent : BaseEvent
{
    [SerializeField] private List<NPCPredicateScript> predicates = new List<NPCPredicateScript>(); // only used for instantiation
    public Dictionary<string, NPCPredicateScript> npc_predicates { get; private set; } = new Dictionary<string, NPCPredicateScript>();


    void Start()
    {
        StartLogic();
        isGeneric = true;
    }

    private void Awake()
    {
        AwakeLogic();
        for (int i = 0; i < npcNames.Count; i++)
        {
            npc_predicates.Add(npcNames[i], predicates[i]);
        }
    }

    // Adds an NPC fiting assigned-to predicate to the event
    public void AssignNPC(string assign_to, GameObject assignee)
    {
        if (assignee != null && npc_predicates[assign_to].Evaluate(assignee))
        {
            assignedNPCs[assign_to] = assignee;
            NPCAssignedAs[assignee] = assign_to;
        }
    }


}
