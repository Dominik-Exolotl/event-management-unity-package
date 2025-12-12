using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerEvent : BaseEvent
{

    public List<GameObject> unspawnedNPCs = new List<GameObject>();


    protected new void StartLogic()
    {
        base.StartLogic();
        isSpawner = true;
    }

    void Start()
    {
        StartLogic();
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

}
