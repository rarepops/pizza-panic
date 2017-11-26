using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resource : MonoBehaviour {
    public ResourceType type;

    private static Color[] colors = { Color.red, Color.blue, Color.green, Color.yellow };

    void Start()
    {
        type = (ResourceType)Random.Range(0, System.Enum.GetNames(typeof(ResourceType)).Length - 1);

        Color c = GetComponent<MeshRenderer>().material.color;
        
        GetComponent<MeshRenderer>().material.color = Color.Lerp(c, colors[(int)type], 0.5f);

        gameObject.name = "Resource " + type;
    }
}

public enum ResourceType
{
    Red,
    Blue,
    Green,
    Yellow,
    None
}
