using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSplitter : MonoBehaviour
{
    public Camera[] cameras;
    public int cameraAmount = 1;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    [ContextMenu("Set Cameras")]
    internal void UpdateCameras()
    {
        ConfigureCameras(cameraAmount);
    }

    public void ConfigureCameras(int amount)
    {
        cameraAmount = amount;

        for(int i = 0; i < cameras.Length;i++)
        {
            if(i < cameraAmount)
            {
                cameras[i].gameObject.SetActive(true);
                cameras[i].rect = cameraSetups[cameraAmount - 1,i];
            }
            else
            {
                cameras[i].gameObject.SetActive(false);
            }
        }
    }

    private readonly Rect[,] cameraSetups =
    { 
        { new Rect(0,0,1,1), new Rect(0,0,0,0), new Rect(0,0,0,0), new Rect(0,0,0,0) },
        { new Rect(0,0,0.5f,1), new Rect(0.5f,0,0.5f,1), new Rect(0,0,0,0), new Rect(0,0,0,0) },
        { new Rect(0,0,1f/3f,1), new Rect(1f/3f,0,1f/3f,1), new Rect(2f/3f,0,1f/3f,1), new Rect(0,0,0,0) },
        { new Rect(0,0,0.5f,0.5f), new Rect(0.5f,0,0.5f,0.5f), new Rect(0,0.5f,0.5f,0.5f), new Rect(0.5f,0.5f,0.5f,0.5f) }
    };
}
