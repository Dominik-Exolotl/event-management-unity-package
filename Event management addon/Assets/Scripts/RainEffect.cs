using UnityEngine;

public class RainEffect : MonoBehaviour
{
    [SerializeField] private GameObject ground;
    private Color originalColor;

    void OnEnable()
    {
        originalColor = ground.GetComponent<Renderer>().materials[0].color;
        ground.GetComponent<Renderer>().materials[0].color = Color.darkGreen;
    }

    void Update()
    {
    }

    void OnDisable()
    {
        if (originalColor == null || ground == null) return;
        ground.GetComponent<Renderer>().material.color = originalColor;
    }
}
