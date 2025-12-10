using UnityEngine;

public class RainEffect : MonoBehaviour
{
    [SerializeField] private GameObject ground;
    private Color originalColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        Debug.Log("Yep, this got enabled");
        originalColor = ground.GetComponent<Renderer>().materials[0].color;
        ground.GetComponent<Renderer>().materials[0].color = Color.darkGreen;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnDisable()
    {
        Debug.Log("Yep, this got disabled");
        if (originalColor == null) return;
        ground.GetComponent<Renderer>().material.color = originalColor;
    }
}
