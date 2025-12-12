using System.Collections.Generic;
using UnityEngine;

public class GenericAndSpawnerEvent : GenericEvent
{
    public List<GameObject> unspawnedNPCs = new List<GameObject>();

    void Start()
    {
        StartLogic();
        isSpawner = true;
    }

    private void Awake()
    {
       AwakeLogic();
    }

    // Unhides all the NPCs marked as unspawned
    public void SpawnNPCs()
    {
        for (int i = 0; i < unspawnedNPCs.Count; i++)
        {
            unspawnedNPCs[i].SetActive(true);
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject prefabedNPC in unspawnedNPCs)
        {
            if (prefabedNPC == null) continue;
            prefabedNPC.SetActive(false);
        }

    }

}
