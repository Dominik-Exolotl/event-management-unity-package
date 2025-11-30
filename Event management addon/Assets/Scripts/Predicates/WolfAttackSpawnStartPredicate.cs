using System.Collections;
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
