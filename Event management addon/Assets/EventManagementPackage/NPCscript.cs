using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class NPCscript : MonoBehaviour
{
    protected BlackboardReference blackboard;
    [SerializeField] public EventManager eventManager { protected set; get; }

    [SerializeField] private BehaviorGraphAgent initialBehavior;

    private SortedList<BaseEvent, BehaviorGraphAgent> behaviorQueue = new SortedList<BaseEvent, BehaviorGraphAgent>();
    
    
    protected void StartLogic()
    {
        // copying the initial behavior of the NPC into a hidden child GO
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

    public int GetTopPriority()
    {
        return behaviorQueue.Count > 0 ? behaviorQueue.Keys[^1].priority : -1;
    }

    // Replaces the graph and variables of the behavior graph agent with ones on top of the queue
    private void giveSelfBehavior()
    {
        BehaviorGraphAgent givenBehavior;
        if (behaviorQueue.Count <= 0)
        {
            givenBehavior = initialBehavior;
        }
        else
        {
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
    }

    // Removes the behavior graph and blackboard variables enqueued by given event
    public GameObject RemoveBehavior(BaseEvent behaviorEvent)
    {
        if (behaviorEvent == null || behaviorQueue.Count == 0 || !behaviorQueue.ContainsKey(behaviorEvent)) return null;
        bool wasLast = behaviorQueue.Keys[^1] == behaviorEvent;
        behaviorQueue.Remove(behaviorEvent);
        if (wasLast)
        {
            giveSelfBehavior();
        }
        return behaviorQueue.Count > 0 ? behaviorQueue.Keys[^1].gameObject : null;

    }

    public bool IsQueued(BaseEvent behaviorEvent)
    {
        return behaviorQueue.ContainsKey(behaviorEvent);
    }

    // Adds the given behavior into the behavior queue based on the event queueing the behavior
    public void EnqueueBehavior(BehaviorGraphAgent newBehavior, BaseEvent behaviorEvent)
    {
        if (behaviorQueue.Count <= 0)
        {
            behaviorQueue.Add(behaviorEvent, newBehavior);
            giveSelfBehavior();
            return;
        }

        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) > 0 && !behaviorEvent.canQueueBehavior)
        {
            return;
        }
        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) <= 0 && !behaviorQueue.Keys[^1].canQueueBehavior)
        {
            behaviorQueue.Remove(behaviorQueue.Keys[^1]);
        }
        behaviorQueue.Add(behaviorEvent, newBehavior);
        if (behaviorQueue.Keys[^1].CompareTo(behaviorEvent) <= 0)
        {
            giveSelfBehavior();
        }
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
