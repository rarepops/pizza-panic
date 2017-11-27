using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resource : MonoBehaviour {
    public ResourceType type;

    public static Color[] colors = { Color.red, Color.blue, Color.green, Color.yellow };

    void Start()
    {
 //       type = (ResourceType)Random.Range(0, System.Enum.GetNames(typeof(ResourceType)).Length - 1);

        Color c = GetComponent<MeshRenderer>().material.color;
        
        GetComponent<MeshRenderer>().material.color = colors[(int)type];

        gameObject.name = "Resource " + type;
    }

	public void SetType(ResourceType type){
		this.type = type;
		GetComponent<MeshRenderer>().material.color = colors[(int)type];
		gameObject.name = "Resource " + type;
	}
}

public enum ResourceType
{
    Red,
    Green,
    Yellow,
    None
}
