using System.Collections.Generic;
using UnityEngine;

public class GenericAndSpawnerEvent : GenericEvent
{
    [SerializeField] private List<GameObject> unspawnedNPCs = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.StartLogic();
        is_spawner = true;
    }

    private void Awake()
    {
        base.AwakeLogic();
    }

    // Only to be called on an instance of the event
    public void SpawnNPCs()
    {
        Debug.Log("Spawning " + unspawnedNPCs.Count + " NPCs");
        for (int i = 0; i < unspawnedNPCs.Count; i++)
        {
            unspawnedNPCs[i].SetActive(true);
            //Debug.Log(prefabedNPCNames[i] + " NPC to be spawned, old GO is: " + prefabs[i].name);
            //GameObject npcGO = Instantiate(prefabs[i], prefabs[i].transform.position, prefabs[i].transform.rotation);
            //newGOs.Add(npcGO);
            //prefabs[i].SetActive(false);
            //npcGOs.Add(npcGO);
            //Debug.Log(prefabedNPCNames[i] + " NPC spawned, new GO is: " + npcGO.name);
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
