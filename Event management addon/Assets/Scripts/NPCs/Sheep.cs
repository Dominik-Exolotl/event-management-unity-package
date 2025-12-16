using Unity.Behavior;
using UnityEngine;

public class Sheep : GenericNPC
{
    public bool wantsToCourt = false;
    [SerializeField] private float disinterest = 50f;
    private float playerMet = 50f;
    public BaseEvent courtingEvent;
    private void OnCollisionEnter(Collision collision)
    {
        if (gameObject.layer == LayerMask.NameToLayer("Ram"))
        {
            return;
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Wolf"))
        {
            Destroy(gameObject);
        }
    }

    public bool isInterested()
    {
        return playerMet >= disinterest;
    }

    private void Update()
    {
        if (gameObject.GetComponent<BehaviorGraphAgent>() != null && gameObject.GetComponent<BehaviorGraphAgent>().Graph.name.Contains("layer")){
            playerMet = 0f;
        }
        else
        {
            playerMet += Time.deltaTime;
        }
        if (wantsToCourt && GetComponent<NPCscript>().IsQueued(courtingEvent))
        {
            wantsToCourt = false;
        }
    }
}
