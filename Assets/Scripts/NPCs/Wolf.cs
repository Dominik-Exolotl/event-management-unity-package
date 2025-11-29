using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Wolf : GenericNPC
{
    [SerializeField]
    public int sheepInSight { get; private set; } = 0;
    public List<GameObject> sheepGOs = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sheepInSight = sheepGOs.Count;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name.Contains("Sheep"))
        {
            sheepGOs.Add(other.gameObject);
            sheepInSight += 1;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name.Contains("sheep"))
        {
            sheepGOs.Remove(other.gameObject);
            sheepInSight -= 1;
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Sheep"))
        {
            if (collision.gameObject == null)
            {
                sheepGOs.Remove(null);
            }
            else
            {
                sheepGOs.Remove(collision.gameObject);
            }
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ram") || collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Destroy(gameObject);
        }
    }

    public void decrementSheepInSight()
    {
        sheepInSight--;
    }
}
