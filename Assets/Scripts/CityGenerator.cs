using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    public Texture2D tex;

    // Use this for initialization
    void Start()
    {
        GenerateCity();
    }

    [ContextMenu("GEN")]
    public void GenerateCity()
    {
        StartCoroutine(TexToTiles(tex));
    }

    IEnumerator TexToTiles(Texture2D tex)
    {
        float t = Time.time;

        Vector3 tilePosition = Vector3.zero;
        Color[] tileColors;
        for (int y = 1; y < tex.height - 1; y++)
        {
            for (int x = 1; x < tex.width - 1; x++)
            {
                tileColors = tex.GetPixels(x - 1, y - 1, 3, 3);
                tilePosition.x = x;
                tilePosition.y = y;

                InstantiateTile(tilePosition, tileColors);
            }
            yield return null;
        }

        Debug.Log("Gen. Time: " + (Time.time - t));
    }

    private void InstantiateTile(Vector3 position, Color[] colors)
    {
        RoadType type = GetRoadType(colors);
        switch (type)
        {
            case RoadType.StraightHorizontal:
                Debug.Log("STRAIGHT");
                break;
            case RoadType.Undefined:
                //Debug.Log("SPOOKY");
                break;
            default:
                Debug.Log("SUPER SPOOKY");
                break;
        }
    }

    private RoadType GetRoadType(Color[] colors)
    {
        float[] fTiles = new float[colors.Length];

        for (int i = 0; i < colors.Length; i++)
        {
            fTiles[i] = colors[i].r;
        }

        if (CheckForSameFloatArray(fTiles, RoadKernels.straightVerticalKernel))
            return RoadType.StraightHorizontal;
        else if (CheckForSameFloatArray(fTiles, RoadKernels.straightHorizontalKernel))
            return RoadType.StraightHorizontal;

        return RoadType.Undefined;
    }

    /*
     * (FRANS)
     * Check was stupid so had to make my own lol 
     * (NOTE) It is like 01:22 so I might just be stupid
     */
    public bool CheckForSameFloatArray(float[] a, float[] b)
    {
        for(int i = 0; i < a.Length;i++)
            if (a[i] != b[i])
                return false;
        return true;
    }
}