using System.Collections;
using Unity.Behavior;
using UnityEngine;

public class WolfAttackSpawnStartPredicate : PredicateScript
{
    [SerializeField] private float chance = 0.00002f;
    [SerializeField] private float evaluationTime = 1;
    private Coroutine evaluator;
    private bool lastResult = false;

    private bool EvaluateLogic()
    {
        return Random.value <= chance;
    }

    public override bool Evaluate()
    {
        if (evaluator == null)
        {
            evaluator = StartCoroutine(Evaluator());
        }

        // Fixing of unexpected blackboard behavior
        BlackboardVariable<GameObject> missingWolf;
        BlackboardReference ramBlackboard = transform.parent.GetChild(2).GetComponent<BehaviorGraphAgent>().BlackboardReference;
        transform.parent.GetChild(2).GetComponent<BehaviorGraphAgent>().BlackboardReference.GetVariable("Wolf", out missingWolf);
        if (missingWolf.Value == null)
        {
            ramBlackboard.SetVariableValue("Wolf", transform.parent.GetChild(5).gameObject);
        }

        return Input.GetKey(KeyCode.P) || lastResult;
    }

    private IEnumerator Evaluator()
    {
        while (true){
            lastResult = EvaluateLogic();
            yield return new WaitForSeconds(evaluationTime);
        }
    }
}
