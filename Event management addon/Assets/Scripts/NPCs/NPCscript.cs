using System;
using System.Linq;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Unity.VisualScripting;

public class NPCscript : MonoBehaviour
{
    protected BlackboardReference blackboard;
    [SerializeField] public EventManager eventManager { protected set; get; }
    // [SerializeField] public List<BehaviorGraphAgent> behaviorQueue {  protected set; get; } = new List<BehaviorGraphAgent>();
    // Here for readability in editor

    [SerializeField] private BehaviorGraphAgent initialBehavior;

    [SerializeField] private List<BaseEvent> readEventCalls = new List<BaseEvent>();
    private SortedList<BaseEvent, BehaviorGraphAgent> behaviorQueue = new SortedList<BaseEvent, BehaviorGraphAgent>();
    
    
    protected void StartLogic()
    {
        GameObject initBehaviorHolder = new GameObject("initialBehavior");
        initBehaviorHolder.transform.SetParent(this.transform, false);
        initBehaviorHolder.AddComponent<BehaviorGraphAgent>();
        initBehaviorHolder.GetComponent<BehaviorGraphAgent>().enabled = false;
        initialBehavior = initBehaviorHolder.GetComponent<BehaviorGraphAgent>();
        initialBehavior.Graph = GetComponent<BehaviorGraphAgent>().Graph;
        initialBehavior.Init();
        foreach (var variable in GetComponent<BehaviorGraphAgent>().BlackboardReference.Blackboard.Variables)
        {

            if (variable.Name == "Self")
            {
                continue;
            }

            initialBehavior.BlackboardReference.SetVariableValue(variable.Name, variable.ObjectValue);
        }
        blackboard = GetComponent<BehaviorGraphAgent>().BlackboardReference;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartLogic();
    }

    private void giveSelfBehavior()
    {
        BehaviorGraphAgent givenBehavior;
        if (behaviorQueue.Count <= 0)
        {
            Debug.Log("Giving self initialBehavior");
            givenBehavior = initialBehavior;
        }
        else
        {
            Debug.Log("Giving self behavior from " + behaviorQueue.Keys[^1].name);
            givenBehavior = behaviorQueue[behaviorQueue.Keys[^1]];
        }
        GetComponent<BehaviorGraphAgent>().Graph = givenBehavior.Graph;
        GetComponent<BehaviorGraphAgent>().Init();
        foreach (var variable in givenBehavior.BlackboardReference.Blackboard.Variables)
        {

            if (variable.Name == "Self")
            {
                continue;
            }

            GetComponent<BehaviorGraphAgent>().BlackboardReference.SetVariableValue(variable.Name, variable.ObjectValue);
        }
        Debug.Log("Finished giving self behavior");
    }

    public GameObject RemoveBehavior(BaseEvent behaviorEvent)
    {
        if (behaviorEvent == null || behaviorQueue.Count == 0 || !behaviorQueue.ContainsKey(behaviorEvent)) return null;
        bool wasLast = behaviorQueue.Keys[^1] == behaviorEvent;
        Debug.Log("Removed behavior " + (behaviorQueue.Keys[^1] == behaviorEvent) + " queue now " + behaviorQueue.Count);
        behaviorQueue.Remove(behaviorEvent);
        if (wasLast)
        {
            giveSelfBehavior();
        }
        readEventCalls = behaviorQueue.Keys.ToList();
        return behaviorQueue.Count > 0 ? behaviorQueue.Keys[^1].gameObject : null;

    }

    public bool IsQueued(BaseEvent behaviorEvent)
    {
        return behaviorQueue.ContainsKey(behaviorEvent);
    }

    public void EnqueueBehavior(BehaviorGraphAgent newBehavior, BaseEvent behaviorEvent)
    {
        Debug.Log(newBehavior.name + " is being queued in " + this.name);
        if (behaviorQueue.Count <= 0)
        {
            behaviorQueue.Add(behaviorEvent, newBehavior);
            giveSelfBehavior();
            readEventCalls = behaviorQueue.Keys.ToList();
            return;
        }
        Debug.Log(newBehavior.name + " with priority " + behaviorEvent.priority + " being queued into " + this.name + " while " + behaviorQueue[behaviorQueue.Keys[^1]].name + " is currently at top of queue with priority " + behaviorQueue.Keys[^1].priority);

        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) > 0 && !behaviorEvent.can_queue_behavior)
        {
            return;
        }
        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) <= 0 && !behaviorQueue.Keys[^1].can_queue_behavior)
        {
            behaviorQueue.Remove(behaviorQueue.Keys[^1]);
        }
        behaviorQueue.Add(behaviorEvent, newBehavior);
        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) <= 0)
        {
            giveSelfBehavior();
        }
        readEventCalls = behaviorQueue.Keys.ToList();
    }

    public void setManager(EventManager func_caller)
    {
        this.eventManager = func_caller;
    }

    private void OnDestroy()
    {
        if (eventManager != null) { eventManager.StopHandling(gameObject); }
        
    }
}
