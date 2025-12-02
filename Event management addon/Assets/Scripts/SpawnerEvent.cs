using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerEvent : BaseEvent
{

    public List<GameObject> unspawnedNPCs = new List<GameObject>();


    protected new void StartLogic()
    {
        base.StartLogic();
        is_spawner = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartLogic();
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

}
