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
    private List<BaseEvent> event_queue = new List<BaseEvent>();


    // Queue could probably be moved into requests -
    // it would be just removed if denyed normally, but instead of pottentially queing it, it can stay here
    // Or a waiting routine could be created that puts it back into requests once it waits

    public List<GameObject> initialGraphsL;
    public List<BehaviorGraphAgent> initialGraphsR;

    //public Dictionary<GameObject, BehaviorGraph> initialGraphs { get; private set; }
    [SerializeField]
    private List<GameObject> resetBehaviorFor = new List<GameObject>();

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
        //checkQueue();
        CheckSelfRequests();
        checkRequests();
        removeInvalidRunning();
        giveInitialGraphs();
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
                resetBehaviorFor.AddRange(runningEvent.getAssignedNPCs());
                foreach (GameObject npc in runningEvent.getAssignedNPCs())
                {
                    if (handled_NPCsL.Contains(npc))
                    {
                        handled_NPCsR[handled_NPCsL.IndexOf(npc)] = null; // yes, this is incredibly ugly now; TODO: fix this - create a SerializableDictionary wrapper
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
        if (request.is_generic && request.is_spawner)
        {
            GenericAndSpawnerEvent newSpecialEvent = (GenericAndSpawnerEvent)newEvent;
            newSpecialEvent.SpawnNPCs();
            pickNPCs(newSpecialEvent);
        }
        if (request.is_generic) { pickNPCs((GenericEvent)newEvent); }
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
        Debug.Log("GOs to be asigned.");
        newEvent.assignGOs();

        foreach (GameObject set_npc in newEvent.getAssignedNPCs())
        {
            if (handled_NPCs_Dict[set_npc] != null)
            {
                handled_NPCs_Dict[set_npc].GetComponent<BaseEvent>().RemoveNPC(set_npc);
            }
            handled_NPCsR[handled_NPCsL.IndexOf(set_npc)] = newEventGO;
            handled_NPCs_Dict[set_npc] = newEventGO;

            Debug.Log("Copying the original of " + set_npc.name);

            if (!initialGraphsL.Contains(set_npc))
            {
                continue;
                // initialGraphsL.Add(set_npc);
                // set_npc.GetComponent<NPCscript>().setManager(this);

            }
            int npcIndex = initialGraphsL.IndexOf(set_npc); //TODO: dictionary
            if (initialGraphsR[npcIndex] != null)
            {
                continue;
            }
            BehaviorGraphAgent agent = set_npc.GetComponent<BehaviorGraphAgent>();
            GameObject behaviorHolder = new GameObject(set_npc.name);
            behaviorHolder.transform.SetParent(this.transform, false);
            behaviorHolder.AddComponent<BehaviorGraphAgent>();
            behaviorHolder.GetComponent<BehaviorGraphAgent>().enabled = false;
            behaviorHolder.GetComponent<BehaviorGraphAgent>().Graph = agent.Graph; //TODO: self contained method
            behaviorHolder.GetComponent<BehaviorGraphAgent>().Init();
            foreach (var variable in agent.BlackboardReference.Blackboard.Variables)
            {
                if (variable.Name == "Self")
                {
                    continue;
                }
                behaviorHolder.GetComponent<BehaviorGraphAgent>().BlackboardReference.SetVariableValue(variable.Name, variable.ObjectValue);
            }
            initialGraphsR[npcIndex] = behaviorHolder.GetComponent<BehaviorGraphAgent>();

            //initialGraphs.Add(set_npc, set_npc.GetComponent<BehaviorGraph>());
        }
        newEvent.GiveBehavior();

    }

    private void pickNPCs(GenericEvent generate_for) {
        foreach (string npc_name in generate_for.npc_predicates.Keys)
        {
            // This doesn't do random nor does it do distance based searching, but oh well, will do for now
            generate_for.AssignNPC(npc_name, handled_NPCsL //TODO: dictionary
                                                    .Where(npc => isNPCValidPick(npc_name, npc, handled_NPCsR[handled_NPCsL.IndexOf(npc)], generate_for))
                                                    .Where(npc => generate_for.npc_predicates[npc_name].Evaluate(npc))
                                                    .First());
        }
    }

    private bool isNPCValidPick(string name, GameObject npc, GameObject runningEventGO, BaseEvent requestedEvent)
    {
        BaseEvent runningEvent = runningEventGO.GetComponent<BaseEvent>();
        if (runningEvent == null) {return true;}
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
                handled_NPCsR[handled_NPCsL.IndexOf(npc)] = null; // TODO: Dictionary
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

    private void giveInitialGraphs()
    {
        foreach (GameObject npc in resetBehaviorFor)
        {
            if (npc == null)
            {
                continue;
            }
            //TODO: reset blackboard as well
            BehaviorGraphAgent ogBehavior = initialGraphsR[initialGraphsL.IndexOf(npc)]; // TODO: Dictionary
            npc.GetComponent<BehaviorGraphAgent>().Graph = ogBehavior.Graph;
            npc.GetComponent<BehaviorGraphAgent>().Init();
            foreach (var variable in ogBehavior.BlackboardReference.Blackboard.Variables)
            {
                if (variable.Name == "Self")
                {
                    continue;
                }
                npc.GetComponent<BehaviorGraphAgent>().BlackboardReference.SetVariableValue(variable.Name, variable.ObjectValue);
            }
        }
        resetBehaviorFor.Clear();
    }


    public void Request(BaseEvent request){
        event_requests.Add(request);
    }

}
