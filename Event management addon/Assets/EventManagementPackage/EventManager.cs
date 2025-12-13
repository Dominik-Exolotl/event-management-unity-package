using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> handledNPCsL = new List<GameObject>(); //NPCs, gets instantly folded into the Dict version
    [SerializeField]
    private Dictionary<GameObject, GameObject> handledNPCs = new Dictionary<GameObject, GameObject>();
    

    private List<GameObject> runningEvents = new List<GameObject>(); // instances of event prefabs
    private List<GameObject> invalidEvents = new List<GameObject>(); // invalid instances of event prefabs


    [SerializeField]
    private List<BaseEvent> selfRequestedEvents = new List<BaseEvent>(); // all these could be linked lists, I quess. I don't ever really need to index them, but I do often need to delete from them and insert into them at specific spots
    private List<BaseEvent> eventRequests = new List<BaseEvent>(); // can be linked list - insert where the priority fits


    public void Start()
    {
        foreach (GameObject handled_NPC in handledNPCsL)
        {
            handled_NPC.GetComponent<NPCscript>().setManager(this);
            handledNPCs.Add(handled_NPC, null);
        }
    }

    public void Update()
    {
        checkEndedRunning();
        CheckSelfRequests();
        checkRequests();
        RemoveInvalidRunning();
    }

    // Check if events should continue running (via ShouldEnd)
    private void checkEndedRunning()
    {
        int last_index = runningEvents.Count - 1;
        for (int i = runningEvents.Count - 1; i >= 0; i--)
        {
            BaseEvent runningEvent = runningEvents[i].GetComponent<BaseEvent>();
            if (runningEvent.ShouldEnd())
            {
                Debug.Log(runningEvent.name + " has been ended");
                foreach (GameObject npc in runningEvent.getAssignedAndOvertakenNPCs())
                {
                    if (handledNPCs.ContainsKey(npc))
                    {
                        handledNPCs[npc] = npc.GetComponent<NPCscript>().RemoveBehavior(runningEvent);
                    }
                }
                Destroy(runningEvents[i]);
                if (runningEvents.Count == 1)
                {
                    runningEvents.Clear();
                }
                else
                {
                    runningEvents[i] = runningEvents[last_index--];
                    runningEvents.RemoveAt(last_index);
                }
            }
        }

    }

    // Check if any events should requested by the manager
    private void CheckSelfRequests()
    {
        foreach (BaseEvent toRequest in selfRequestedEvents)
        {
            if (toRequest.ShouldStart())
            {
                eventRequests.Add(toRequest);
            }
        }

    }

    // Check which requests should be fulfilled or completely cancelled
    private void checkRequests()
    {
        for (int i = eventRequests.Count - 1; i >= 0; i--)
        {
            BaseEvent request = eventRequests[i];
            if (!request.ShouldStart())
            {
                if (request.canBePostponed) continue;
            }
            if (!request.ShouldDeny()) {
                Debug.Log("Instantiating event " + request.name);
                InstantiateEvent(request);
            }
            eventRequests.Remove(request);
        }

    }

    // Create a copy of a requested event and start it
    private void InstantiateEvent(BaseEvent request)
    {
        request.IncrementInstance();
        GameObject newEventGO = Instantiate(request.Prefab);
        runningEvents.Add(newEventGO);
        BaseEvent newEvent = newEventGO.GetComponent<BaseEvent>();
        newEvent.Request = request;
        newEvent.SetID();
        bool genericFound = true;

        // Generic and spawner pre-run prep
        if (request.isGeneric && request.isSpawner)
        {
            GenericAndSpawnerEvent newSpecialEvent = (GenericAndSpawnerEvent)newEvent;
            newSpecialEvent.SpawnNPCs();
            genericFound = genericFound && pickNPCs(newSpecialEvent);
        }
        if (request.isGeneric) { genericFound = genericFound && pickNPCs((GenericEvent)newEvent); }
        if (request.isSpawner)
        {
            SpawnerEvent newSpawnerEvent = (SpawnerEvent)newEvent;
            newSpawnerEvent.SpawnNPCs();
        }

        // Handle failed resolution of predicates
        if (!genericFound)
        {
            runningEvents.Remove(newEventGO);
            Destroy(newEventGO);
            if (!request.canBePostponed)
            {
                eventRequests.Remove(request);
            }
            return;
        }

        // Update handledNPCs dictionary
        foreach (GameObject set_npc in newEvent.getAssignedNPCs())
        {
            if (!handledNPCs.ContainsKey(set_npc)) continue;
            if (handledNPCs[set_npc] != null && handledNPCs[set_npc].GetComponent<BaseEvent>().CompareTo(newEvent) >= 0)
            {
                continue;
            }
            if (handledNPCs[set_npc] != null)
            {
                handledNPCs[set_npc].GetComponent<BaseEvent>().OvertakeNPC(set_npc);
            }
            handledNPCs[set_npc] = newEventGO;


        }

        // Actual running of the event started here
        Debug.Log("Starting event " + request.name + " with " + string.Join(", ", newEvent.assignedNPCs));
        newEvent.EnableEffectScripts();
        newEvent.GiveBehavior();

    }

    // Find the first NPC fiting IsNPCValidPick from handledNPCs for each predicate in the generic event
    private bool pickNPCs(GenericEvent generate_for) {
        foreach (string npc_name in generate_for.npc_predicates.Keys)
        {
            // Invalid situations
            if (generate_for.assignedNPCs[npc_name] != null) continue;
            if (generate_for.npc_predicates[npc_name] == null)
            {
                Debug.LogError(npc_name + " from event " + generate_for.name + " doesn't have a predicate or a GameObject");
                return false;
            }

            // Grab the first fiting IsNPCValidPick
            generate_for.AssignNPC(npc_name, handledNPCs.Keys
                                                    .Where(npc => generate_for.npc_predicates[npc_name].Evaluate(npc))
                                                    .Where(npc => IsNPCValidPick(npc_name, npc, handledNPCs.GetValueOrDefault(npc), generate_for))
                                                    .FirstOrDefault());

            // Handle not finding a fiting NPC for an essential NPC slot
            if (generate_for.assignedNPCs[npc_name] == null && generate_for.isNPCEssential(npc_name))
            {
                return false;
            }
        }
        return true;
    }

    // Check if an NPC can be picked for a given event
    private bool IsNPCValidPick(string name, GameObject npc, GameObject runningEventGO, BaseEvent requestedEvent)
    {
        if (requestedEvent.getAssignedNPCs().Contains(npc)) return false;
        if (runningEventGO == null) return true;
        Debug.Log(string.Join(", ", requestedEvent.getAssignedNPCs()) +  npc + requestedEvent.getAssignedNPCs().Contains(npc));
        BaseEvent runningEvent = runningEventGO.GetComponent<BaseEvent>();
        if (runningEvent.isNPCEssential(npc) && !requestedEvent.isNPCEssential(name)) return false;
        if (!runningEvent.isNPCEssential(npc) && requestedEvent.isNPCEssential(name)) return true;
        if (runningEvent.isNPCEssential(npc) && runningEvent.priority < requestedEvent.priority)
        {
            invalidEvents.Add(runningEventGO);
            npc.GetComponent<NPCscript>().RemoveBehavior(runningEvent);
        }
        return runningEvent.priority < requestedEvent.priority; //is essential in both or is not essential in both
    }

    // Remove all events invalidated by picking essential NPCs for a different event
    private void RemoveInvalidRunning()
    {
        foreach (GameObject invalidEventGO in invalidEvents)
        {
            BaseEvent invalidEvent = invalidEventGO.GetComponent<BaseEvent>();
            foreach (GameObject npc in invalidEvent.getAssignedAndOvertakenNPCs())
            {
                handledNPCs[npc] = npc.GetComponent<NPCscript>().RemoveBehavior(invalidEvent);
            }
            invalidEvent.DisableEffectScripts();
            runningEvents.Remove(invalidEventGO);
            invalidEvent.DecrementInstance();
            Destroy(invalidEventGO);
        }
        invalidEvents.Clear();

    }

    public void StopHandling(GameObject npc)
    {
        if (npc == null) return;
        handledNPCs.Remove(npc);
    }

    public void Request(BaseEvent request){
        eventRequests.Add(request);
    }

}
