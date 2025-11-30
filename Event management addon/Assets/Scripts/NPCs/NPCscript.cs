using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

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
        initialBehavior = GetComponent<BehaviorGraphAgent>();
        blackboard = GetComponent<BehaviorGraphAgent>().BlackboardReference;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartLogic();
    }

    // Update is called once per frame
    void Update()
    {
        readEventCalls = (List<BaseEvent>)behaviorQueue.Keys;
    }

    private void giveSelfBehavior()
    {
        BehaviorGraphAgent givenBehavior;
        if (behaviorQueue.Count <= 0)
        { 
            givenBehavior = initialBehavior;
        }
        else
        {
            givenBehavior = behaviorQueue[behaviorQueue.Keys[-1]];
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

    public GameObject RemoveBehavior(BaseEvent behaviorEvent)
    {
        bool wasLast = behaviorQueue.Keys[-1] == behaviorEvent;
        behaviorQueue.Remove(behaviorEvent);
        if (wasLast)
        {
            giveSelfBehavior();
        }
        return behaviorQueue.Count > 0 ? behaviorQueue.Keys[-1].gameObject : null;

    }



    public void EnqueueBehavior(BehaviorGraphAgent newBehavior, BaseEvent behaviorEvent)
    {
        if (behaviorQueue.Keys[-1].CompareTo(behaviorEvent) > 0 && !behaviorEvent.can_queue_behavior)
        {
            return;
        }
        if (behaviorQueue.Keys[-1].CompareTo(behaviorEvent) <= 0 && behaviorQueue.Keys[-1].can_queue_behavior)
        {
            behaviorQueue.Remove(behaviorQueue.Keys[-1]);
        }
        else
        {
            behaviorQueue.Add(behaviorEvent, newBehavior);
        }
        if (behaviorQueue.Count <= 0 || behaviorQueue.Keys[-1].CompareTo(behaviorEvent) <= 0)
        {
            giveSelfBehavior();
        }
    }

    public void setManager(EventManager func_caller)
    {
        this.eventManager = func_caller;
    }
}
