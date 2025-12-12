using Unity.Behavior;
using UnityEditor;
using UnityEngine;

public class GenericNPC : NPCscript
{
    public float hunger = 0.8f;
    public float eatRate = 0.2f;
    public float wanderSpeed = 2f;
    public float soundDuration = 4f;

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
        if (Vector2.Distance(curPos, pos) <= allowed_dist)
        {
            return true;
        }
        Vector3 direction = new Vector3(pos.x - curPos.x, 0, pos.y - curPos.y).normalized;
        transform.Translate(direction * wanderSpeed * Time.deltaTime);
        return false;

    }


    void Start()
    {
        StartLogic();
        blackboard.SetVariableValue("hunger", hunger);
        blackboard.GetVariableValue("hunger", out float hungerVal);

    }
}

