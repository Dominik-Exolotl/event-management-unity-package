using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEngine;

[Serializable]
public class BaseEvent : MonoBehaviour, IComparable<BaseEvent>
{
    public GameObject Prefab { get; private set; }
    public BaseEvent Request;
    [SerializeField] private string description;
    public int priority;
    public bool canBePostponed = false; // if true, enables denied event requests to return into the event request list
    public bool canQueueBehavior = true; // if true, enables replaced or requested lower priority event behavior queuing
    public bool isGeneric = false;
    public bool isSpawner = false;
    [SerializeField] private int maxConcurent = 1;
    public int instanceCnt = 0;
    private int instanceID;

    [SerializeField] private PredicateScript denialPredicate;
    [SerializeField] private PredicateScript endPredicate;
    [SerializeField] private PredicateScript startPredicate;

    // Assign actuall NPC GOs to their string name within the event.
    [SerializeField] protected List<string> npcNames; // only used for instantiation, 
    [SerializeField] protected List<GameObject> npcGOs; // only used for instantiation
    [SerializeField] private List<BehaviorGraphAgent> npcBehaviorTrees; // only used for instantiation
    public Dictionary<string, GameObject> assignedNPCs { get; protected set; } = new Dictionary<string, GameObject>();
    protected Dictionary<GameObject, string> NPCAssignedAs = new Dictionary<GameObject, string>();

    private Dictionary<string, BehaviorGraphAgent> NPCBehavior = new Dictionary<string, BehaviorGraphAgent>();
    private Dictionary<string, GameObject> overtakenNPCs = new Dictionary<string, GameObject>();

    [SerializeField] private List<string> essentialNPCs = new List<string>(); // NPCs without whom the event should no longer keep running

    [SerializeField] public List<MonoBehaviour> eventEffects = new List<MonoBehaviour>(); // script meant to start running on event instantiation 

    public bool isNPCEssential(string name) {return essentialNPCs.Contains(name); }
    public bool isNPCEssential(GameObject npc) { return essentialNPCs.Contains(NPCAssignedAs.GetValueOrDefault(npc)); }

    protected void StartLogic()
    {
        Prefab = gameObject;
    }

    protected void AwakeLogic()
    {
        for (int i = 0; i < npcNames.Count; i++)
        {
            assignedNPCs.Add(npcNames[i], npcGOs[i]);
            NPCBehavior.Add(npcNames[i], npcBehaviorTrees[i]);
            if (npcGOs[i] == null && !isGeneric)
            {
                Debug.LogError("NPC " + npcNames[i] + " in event " + this.name + " doesn't have an assigned GameObject!");
                continue;
            }
            else if (npcGOs[i] == null)
            {
                continue;
            }
            NPCAssignedAs.Add(npcGOs[i], npcNames[i]);

        }

        DisableEffectScripts();
    }

    void Awake()
    {
        AwakeLogic();
    }

    void Start()
    {
        StartLogic();
    }

    public void SetID()
    {
        this.instanceID = instanceCnt;
    }

    public List<GameObject> getAssignedNPCs()
    {
        return new List<GameObject>(assignedNPCs.Values);
    }

    public List<GameObject> getAssignedAndOvertakenNPCs()
    {
        var allNPCs = new List<GameObject>(assignedNPCs.Values);
        allNPCs.AddRange(new List<GameObject>(overtakenNPCs.Values));
        allNPCs.RemoveAll((GameObject npc) => npc == null);
        return allNPCs;

    }

    public void EnableEffectScripts()
    {
        foreach (MonoBehaviour effectScript in eventEffects)
        {
            effectScript.enabled = true;
        }
    }

    public void DisableEffectScripts()
    {
        foreach (MonoBehaviour effectScript in eventEffects)
        {
            effectScript.enabled = false;
        }
    }

    public bool ShouldDeny()
    {
        if (maxConcurent != -1 && instanceCnt >= maxConcurent) { return true; }
        // All NPCs currently in higher priority events and behavior cannot be queued
        if (!canQueueBehavior && assignedNPCs.Values.FirstOrDefault(npc => npc != null && npc.GetComponent<NPCscript>().GetTopPriority() <= priority) == null) { return true; }
        if (denialPredicate == null) { return false; }
        return denialPredicate.Evaluate();
    } 

    public bool ShouldStart()
    {
        if (startPredicate == null) { return true; }
        return startPredicate.Evaluate();
    }

    public bool ShouldEnd()
    {
        foreach (string npcName in essentialNPCs)
        {
            if (assignedNPCs[npcName] == null)
            {

                return true;
            }
        }
        bool foundBehaving = false;
        foreach (GameObject npcGO in getAssignedAndOvertakenNPCs())
        {
            if (npcGO != null && npcGO.GetComponent<NPCscript>().IsQueued(this))
            {
                foundBehaving = true;
                break;
            }
        }
        if (!foundBehaving) return true;
        if (endPredicate == null) return false;
        return endPredicate.Evaluate();
    }

    public bool GiveBehavior()
    {
        foreach (string npcName in NPCBehavior.Keys)
        {
            BehaviorGraphAgent newBehavior;
            NPCBehavior.TryGetValue(npcName, out newBehavior);
            GameObject behavingNPC;
            assignedNPCs.TryGetValue(npcName, out behavingNPC);
            if (newBehavior == null)
            {
                Debug.LogError(npcName + " wasn't given a Behavior in the " + name + " event!");
                return false;
            }
            if (behavingNPC == null)
            {
                if (essentialNPCs.Contains(npcName))
                {
                    Debug.LogError(npcName + " wasn't given a GameObject in the " + name + " event, but is essential!");
                    return false;
                }
                continue;
            }

            Dictionary<string, GameObject> VariableNameToGO = new Dictionary<string, GameObject>(); // A dictionary of NPC listed by their name in this event and the corresponding assigned GO
            List<string> NotPickedGenericNPCBlackboardNames = new List<string>(); // A list of the blackboard variable of the generic NPC GOs

            // Updating special variables used by generic and spawner events in the blackboard
            foreach (var variable in newBehavior.BlackboardReference.Blackboard.Variables)
            {
                // GO variable found, variable /NPCname/-Name to be used
                if (variable.Type == typeof(GameObject) && ((GameObject)variable.ObjectValue == null))
                {
                    // /NPCname/-Name string variable already found and resolved to assigned GO
                    if (VariableNameToGO.Keys.Contains(variable.Name + "-Name"))
                    {
                        newBehavior.BlackboardReference.SetVariableValue(variable.Name, VariableNameToGO[variable.Name + "-Name"]);
                    }
                    // /NPCname/-Name string variable not yet found, being looked for
                    else
                    {
                        NotPickedGenericNPCBlackboardNames.Add(variable.Name);
                    }
                    continue;
                }

                // string variable holding the event name of an NPC found
                if (variable.Type == typeof(string) && variable.Name.Contains("-Name"))
                {

                    // Invalid npc name and null GO check
                    if ((string)variable.ObjectValue == "") continue;
                    if (!assignedNPCs.ContainsKey((string) variable.ObjectValue))
                    {
                        Debug.LogError("NPC with name " + variable.ObjectValue + " in event " + gameObject.name + " not found in the porting of Blackboard variables!");
                        continue;
                    }
                    GameObject CorrespondingNPC = assignedNPCs[(string)variable.ObjectValue];
                    if (CorrespondingNPC == null)
                    {
                        Debug.LogError("NPC with name " + variable.ObjectValue + " in event " + gameObject.name + " does not have an assigned GameObject during the porting of Blackboard variables!");
                        continue;
                    }

                    // corresponding Blackboard GO variable previously already found
                    if (NotPickedGenericNPCBlackboardNames.Contains(variable.Name.Split("-")[0]))
                    {
                        newBehavior.BlackboardReference.SetVariableValue(variable.Name.Split("-")[0], CorrespondingNPC);
                    }

                    // corresponding Blackboard GO variable not yet found
                    else
                    {
                        VariableNameToGO.Add(variable.Name, CorrespondingNPC);
                    }
                    continue;
                }

                // Replaces the hidden NPCs in the original (request) version of a spawner event with ones actually used by this event
                if (variable.Type == typeof(GameObject) && Request.assignedNPCs.ContainsValue((GameObject) variable.ObjectValue))
                {
                    string newlySpawnedName = Request.NPCAssignedAs[(GameObject)variable.ObjectValue];
                    GameObject newlySpawned = assignedNPCs[newlySpawnedName];
                    newBehavior.BlackboardReference.SetVariableValue(variable.Name, newlySpawned);
                    continue;
                }

            }
            behavingNPC.GetComponent<NPCscript>().EnqueueBehavior(newBehavior, this);
        }
        return true;
    }

    // Unassign NPC from this event, but keep it in overtaken
    public void OvertakeNPC(GameObject npc)
    {
        if (npc == null || !NPCAssignedAs.ContainsKey(npc))
        {
            return;
        }
        if (canQueueBehavior)
        {
            overtakenNPCs.Add(NPCAssignedAs[npc], npc);
        }
        else
        {
            npc.GetComponent<NPCscript>().RemoveBehavior(this);
        }
        assignedNPCs[NPCAssignedAs[npc]] = null;
        npcGOs.Remove(npc);
        NPCAssignedAs.Remove(npc);
    }

    // Reassign a previously overtaken NPC back into assignedNPCs
    public void ReinstateNPC(GameObject npc)
    {
        if (!canQueueBehavior || npc == null || !overtakenNPCs.ContainsValue(npc))
        {
            return;
        }
        string reinstatedName = overtakenNPCs.First(kvp => kvp.Value == npc).Key;
        NPCAssignedAs.Add(npc, reinstatedName);
        assignedNPCs[reinstatedName] = npc;
        npcGOs.Add(npc);

    }

    public void IncrementInstance()
    {
        instanceCnt++;
        return;
    }
    public void DecrementInstance()
    {
        instanceCnt--;
        return;
    }

    public int CompareTo(BaseEvent other)
    {
        if (other == null) return 1;
        if (priority != other.priority) return priority - other.priority;
        if (essentialNPCs.Count != other.essentialNPCs.Count) return other.essentialNPCs.Count - essentialNPCs.Count;
        if (instanceID != other.instanceID) return other.instanceID - instanceID;
        return name.CompareTo(other.name);
    }

    private void OnDestroy()
    {
        if (Request == null) return;
        Request.DecrementInstance();
    }
}
