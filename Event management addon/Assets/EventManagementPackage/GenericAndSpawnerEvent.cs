using System.Collections.Generic;
using UnityEngine;

public class GenericAndSpawnerEvent : GenericEvent
{
    public List<GameObject> unspawnedNPCs = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartLogic();
        is_spawner = true;
    }

    private void Awake()
    {
       AwakeLogic();
    }

    // Only to be called on an instance of the event
    public void SpawnNPCs()
    {
        Debug.Log("Spawning " + unspawnedNPCs.Count + " NPCs");
        for (int i = 0; i < unspawnedNPCs.Count; i++)
        {
            unspawnedNPCs[i].SetActive(true);
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject prefabedNPC in unspawnedNPCs)
        {
            prefabedNPC.SetActive(false);

        }

    }

}
