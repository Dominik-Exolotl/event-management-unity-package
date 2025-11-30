using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> handled_NPCsL = new List<GameObject>(); //NPCs
    [SerializeField]
    private List<GameObject> handled_NPCsR = new List<GameObject>(); //events
    private Dictionary<GameObject, GameObject> handled_NPCs_Dict = new Dictionary<GameObject, GameObject>();
    //private Dictionary<GameObject, BaseEvent> handled_NPCs = new Dictionary<GameObject, BaseEvent>();
    // I could definitely just fill this dict at start with the values from the lists...

    private List<GameObject> running_events = new List<GameObject>(); // instances of event prefabs
    private List<GameObject> invalid_events = new List<GameObject>(); // invalid instances of event prefabs


    [SerializeField]
    private List<BaseEvent> self_requested_events = new List<BaseEvent>(); // all these could be linked lists, I quess. I don't ever really need to index them, but I do often need to delete from them and insert into them at specific spots
    private List<BaseEvent> event_requests = new List<BaseEvent>(); // can be linked list - insert where the priority fits


    public void Start()
    {
        foreach (GameObject handled_NPC in handled_NPCsL)
        {
            handled_NPC.GetComponent<NPCscript>().setManager(this);
            handled_NPCs_Dict.Add(handled_NPC, null);
        }
    }

    // all of these loops could technically be coroutines and it might be less demanding
    // + the period of the routines could be set by the dev using the addon
    //
    // They are placed as is, but the routines do not need to match their refresh rates - the filtering of running events wouldn't need to happen 
    public void Update()
    {
        checkEndedRunning();
        CheckSelfRequests();
        checkRequests();
        removeInvalidRunning();
        // Debug.Log("Dict check: " + (handled_NPCs_Dict.Keys.SequenceEqual(handled_NPCsL) && handled_NPCs_Dict.Values.SequenceEqual(handled_NPCsR)));
    }

    // check if events should continue running (via end trigger)
    // in the reordering sequence, this should come first
    //
    // This should probably be at the back - we need to check whether any of the higher priority events took an essential NPC of another event
    // I have to do this twice, I think - cause in the first run-through, I leave some NPCs be free
    // check if events should continue running
    // not only checking the end trigger, but also if all essential NPCs are not taken
    // that also means checking against the highest priority event and the essentiality of this NPC in it's event
    private void checkEndedRunning()
    {
        int last_index = running_events.Count - 1;
        for (int i = running_events.Count - 1; i >= 0; i--)
        {
            BaseEvent runningEvent = running_events[i].GetComponent<BaseEvent>();
            if (runningEvent.ShouldEnd())
            {
                Debug.Log(runningEvent.name + " has been ended");
                foreach (GameObject npc in runningEvent.getAssignedNPCs())
                {
                    
                    if (handled_NPCsL.Contains(npc))
                    {
                        handled_NPCs_Dict[npc] = npc.GetComponent<NPCscript>().RemoveBehavior(runningEvent);
                        handled_NPCsR[handled_NPCsL.IndexOf(npc)] = handled_NPCs_Dict[npc]; // yes, this is incredibly ugly now; TODO: fix this - create a SerializableDictionary wrapper
                    }
                }
                Destroy(running_events[i]);
                if (running_events.Count == 1)
                {
                    running_events.Clear();
                }
                else
                {
                    running_events[i] = running_events[last_index--];
                    running_events.RemoveAt(last_index);
                }
            }
        }

    }

    // check if any emergent events (events requested by manager) should be generated
    private void CheckSelfRequests()
    {
        foreach (BaseEvent toRequest in self_requested_events)
        {
            // check if any event should be requested
            if (toRequest.ShouldStart())
            {
                event_requests.Add(toRequest);
            }
        }

    }

    // check which requests should be fulfilled or completely cancelled
    private void checkRequests()
    {
        int last_index = event_requests.Count - 1;
        for (int i = event_requests.Count - 1; i >= 0; i--) // reversed for correct removal, inefficient, tho...
        {
            BaseEvent request = event_requests[i];
            if (!request.ShouldStart())
            {
                if (request.can_be_postponed) continue;
            }
            if (!request.ShouldDeny()) { 
                Debug.Log("Starting event " + request.name);
                InstantiateEvent(request);
            }
            event_requests[i] = event_requests[last_index];
            event_requests.RemoveAt(last_index--);
        }

    }

    private void InstantiateEvent(BaseEvent request)
    {
        request.IncrementInstance();
        GameObject newEventGO = Instantiate(request.Prefab);
        // this currently works wrong, as Start() probably didn't happen for the newEventGO yet
        running_events.Add(newEventGO);
        BaseEvent newEvent = newEventGO.GetComponent<BaseEvent>();
        newEvent.Request = request;
        Debug.Log("Event " + request.name + " generic status: " + request.is_generic + " spawner status: " + request.is_spawner);
        bool genericFound = true;
        if (request.is_generic && request.is_spawner)
        {
            GenericAndSpawnerEvent newSpecialEvent = (GenericAndSpawnerEvent)newEvent;
            newSpecialEvent.SpawnNPCs();
            genericFound = pickNPCs(newSpecialEvent);
        }
        if (request.is_generic) { genericFound = pickNPCs((GenericEvent)newEvent); }
        if (request.is_spawner)
        {
            SpawnerEvent newSpawnerEvent = (SpawnerEvent)newEvent; // request points to the original, newEvent to the running event
            //TODO: solve this issue - the copying of the original leads to Blackboard variables still pointing to the original, uncopied version of the GO
            //      a solution would be to require the usage of npc names - they are always resolved within the event and should be wholy descriptive
            //      returning to prefabs would fix this issue, but break a lot of other stuff
            //      is there a more clever solution?
            //      you could check all the blackboards for a reference to the spawned npcs and replace them with the new ones - computationally expensive,
            //      but not hindering the usage of the package by the user and (most importantly, I quess) actually functional
            newSpawnerEvent.SpawnNPCs();
        }

        if (!genericFound)
        {
            Debug.Log("Starting event " + request.name + " failed!");
            running_events.Remove(newEventGO);
            Destroy(newEventGO);
            return;
        }

        Debug.Log("GOs to be asigned.");
        newEvent.assignGOs();

        foreach (GameObject set_npc in newEvent.getAssignedNPCs())
        {
            if (!handled_NPCs_Dict.ContainsKey(set_npc)) continue;
            if (handled_NPCs_Dict[set_npc] != null)
            {
                handled_NPCs_Dict[set_npc].GetComponent<BaseEvent>().RemoveNPC(set_npc);
            }
            handled_NPCsR[handled_NPCsL.IndexOf(set_npc)] = newEventGO;
            handled_NPCs_Dict[set_npc] = newEventGO;

            Debug.Log("Copying the original of " + set_npc.name);

        }
        newEvent.GiveBehavior();

    }

    private bool pickNPCs(GenericEvent generate_for) {
        Debug.Log("Choosing NPC GOs for " + generate_for.name);
        foreach (string npc_name in generate_for.npc_predicates.Keys)
        {
            if (generate_for.assignedNPCs[npc_name] != null) continue;
            if (generate_for.npc_predicates[npc_name] == null)
            {
                Debug.LogError(npc_name + " from event " + generate_for.name + " doesn't have a predicate or a GameObject");
                return false;
            }

            generate_for.AssignNPC(npc_name, handled_NPCsL //TODO: dictionary
                                                    .Where(npc => generate_for.npc_predicates[npc_name].Evaluate(npc))
                                                    .Where(npc => isNPCValidPick(npc_name, npc, handled_NPCsR[handled_NPCsL.IndexOf(npc)], generate_for))
                                                    .FirstOrDefault());
            if (generate_for.assignedNPCs[npc_name] == null && generate_for.isNPCEssential(npc_name))
            {
                Debug.Log(npc_name + " continued to be null after looking for fitting npc, but " + npc_name + " is essential for " + generate_for.name);
                return false;
            }
        }
        return true;
    }

    private bool isNPCValidPick(string name, GameObject npc, GameObject runningEventGO, BaseEvent requestedEvent)
    {
        if (runningEventGO == null) { return true; }
        BaseEvent runningEvent = runningEventGO.GetComponent<BaseEvent>();
        if (runningEvent.isNPCEssential(name) && !requestedEvent.isNPCEssential(npc)) { return false; }
        if (!runningEvent.isNPCEssential(name) && requestedEvent.isNPCEssential(npc)) { return true; }
        if (runningEvent.isNPCEssential(name) && runningEvent.priority < requestedEvent.priority) { invalid_events.Add(runningEventGO); }
        return runningEvent.priority < requestedEvent.priority; //is essential in both or is not essential in both
    }

    private void removeInvalidRunning()
    {
        foreach (GameObject invalidEventGO in invalid_events)
        {
            BaseEvent invalidEvent = invalidEventGO.GetComponent<BaseEvent>();
            foreach (GameObject npc in invalidEvent.getAssignedNPCs())
            {
                handled_NPCs_Dict[npc] = npc.GetComponent<NPCscript>().RemoveBehavior(invalidEvent);
                handled_NPCsR[handled_NPCsL.IndexOf(npc)] = handled_NPCs_Dict[npc];
            }
            running_events.Remove(invalidEventGO);
            invalidEvent.DecrementInstance();
            Destroy(invalidEventGO);
        }
        invalid_events.Clear();
            // This should probably be at the back - we need to check whether any of the higher priority events took an essential NPC of another event
            // I have to do this twice, I think - cause in the first run-through, I leave some NPCs be free
            // check if events should continue running
            // not only checking the end trigger, but also if all essential NPCs are not taken
            // that also means checking against the highest priority event and the essentiality of this NPC in it's event

    }



    public void Request(BaseEvent request){
        event_requests.Add(request);
    }

}
