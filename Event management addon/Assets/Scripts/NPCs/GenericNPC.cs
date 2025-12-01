using Unity.Behavior;
using UnityEditor;
using UnityEngine;

public class GenericNPC : NPCscript
{
    public float hunger = 0.8f;
    public float eatRate = 0.2f;
    public float wanderSpeed = 2f;
    public float soundDuration = 4f;
    public void printHunger()
    {
        if (blackboard == null)
        {
            Start();
        }
        Debug.Log(blackboard.ToString());
        BlackboardVariable<float> hungerBlackboard;
        blackboard.GetVariable("hunger", out hungerBlackboard);
        float hungerVal;
        if (blackboard.GetVariableValue("hunger", out hungerVal))
        {
            Debug.Log(name + " is this hungry: " + hungerVal + " (retrieved from printHunger())");
        }
    }

    public float changeHunger(float val)
    {
        if (blackboard == null)
        {
            Start();
        }
        hunger += val;
        blackboard.SetVariableValue("hunger", hunger);
        return hunger;
    }

    public bool moveTo(Vector2 pos, float allowed_dist)
    {
        Vector2 curPos = new Vector2 (transform.position.x, transform.position.z);

        changeHunger(-Time.deltaTime * (eatRate * 0.5f));
        //if (name == "Sheep (3)") Debug.Log(Vector2.Distance(curPos, pos) + pos.ToString());
        // Debug.Log(name + Vector2.Distance(curPos, pos));
        if (Vector2.Distance(curPos, pos) <= allowed_dist)
        {
            return true;
        }
        if (gameObject.name.Contains("Ram") || gameObject.name.Contains("Wolf")) Debug.Log(gameObject.name + "'s curent direction: " + (pos.x - curPos.x) + ":" + (pos.y - curPos.y));
        Vector3 direction = new Vector3(pos.x - curPos.x, 0, pos.y - curPos.y).normalized;
        transform.Translate(direction * wanderSpeed * Time.deltaTime);
        return false;

    }


    void Start()
    {
        StartLogic();
        blackboard.SetVariableValue("hunger", hunger);
        blackboard.GetVariableValue("hunger", out float hungerVal);
        //Debug.Log(name + " is this hungry: " + hunger + " while the blackboard displays it as " + hungerVal);

    }
    void Update()
    {
        //Debug.Log(name + " is this hungry: " + hunger + " while the blackboard displays it as " + blackboard.GetVariableValue("hunger", out float shutUp));
        // hunger -= Time.deltaTime * (eatRate / 5f);
        // changeHunger(hunger);
        // blackboard.SetVariableValue("hunger", hunger);
    }
}

