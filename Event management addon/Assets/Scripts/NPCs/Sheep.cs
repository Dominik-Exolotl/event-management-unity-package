using Unity.Behavior;
using UnityEngine;

public class Sheep : GenericNPC
{
    public bool wantsToCourt = false;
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

    private void Update()
    {
        if (wantsToCourt && GetComponent<NPCscript>().IsQueued(courtingEvent))
        {
            Debug.Log("Wants to court being reset");
            wantsToCourt = false;
        }
    }
}
