using UnityEngine;

public class Sheep : GenericNPC
{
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
}
