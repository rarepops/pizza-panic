using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    public Texture2D tex;
    public GameObject grassPrefab, crossPrefab, straightPrefab, turnPrefab, splitPrefab;

    public GameObject[] houseBottomPrefabs, houseMiddlePrefabs, houseRoofPrefabs;

    public Vector3 tileOffset;

    private City city;

    [ContextMenu("GEN")]
    public void GenerateCity()
    {
        city = gameObject.GetComponent<City>();
        city.ResetPositions();

        if (transform.childCount > 0)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);
        }

        StartCoroutine(TexToTiles(tex));
    }

    IEnumerator TexToTiles(Texture2D tex)
    {
        float t = Time.time;

        Vector3 tilePosition = Vector3.zero;
        Color[] tileColors;
        int i = 0;
        for (int y = -2; y < tex.height + 2; y++)
        {
            for (int x = -2; x < tex.width + 2; x++)
            {
                tilePosition.x = (x - (tex.width / 2)) * tileOffset.x;
                tilePosition.z = (y - (tex.height / 2)) * tileOffset.z;

                GameObject rootGameObject = new GameObject();
                rootGameObject.name = "House";
                rootGameObject.transform.position = tilePosition;
                rootGameObject.transform.parent = transform;

                GameObject childGameObject = null;
                if (x < 1 || y < 1 || x > tex.width-2 || y > tex.height-2)
                {
                    childGameObject = Instantiate(grassPrefab);
                    childGameObject.transform.parent = rootGameObject.transform;
                    childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
                    rootGameObject.name = "House";
                    BoxCollider collider = childGameObject.AddComponent<BoxCollider>();
                    collider.size = new Vector3(3f, 0.5f, 3f);
                    collider.center = new Vector3(-1.5f, 0.3f, -1.5f);

                    InstantiateBuilding(childGameObject, false);
                }
                else
                {
                    Color pixel = tex.GetPixel(x, y);
                    if (pixel.g == 0)
                        city.spawnPositions.Add(rootGameObject.transform.position + (Vector3.up * 1.25f));
                    if (pixel.b == 0)
                        city.factoryPosition.Add(rootGameObject.transform.position + (Vector3.up * 1.25f));


                    tileColors = tex.GetPixels(x - 1, y - 1, 3, 3);

                    InstantiateTile(rootGameObject, tileColors);
                    BoxCollider collider = rootGameObject.AddComponent<BoxCollider>();
                    collider.size = new Vector3(3, 1.3f, 3);
                }
                i++;
            }
        }

        Debug.Log("Tiles: " + i);

        Debug.Log("Gen. Time: " + (Time.time - t));

        yield return null;
    }

    private void InstantiateTile(GameObject rootGameObject, Color[] colors)
    {
        float[] fTiles = new float[colors.Length];

        for (int i = 0; i < colors.Length; i++)
        {
            fTiles[i] = colors[i].r;
        }

        /*
         * Please show mercy
         */
        Quaternion rotation = Quaternion.identity;
        GameObject childGameObject = null;
        if (CheckForSameFloatArray(fTiles, RoadKernels.crossKernel))                                        // Cross
        {
            childGameObject = Instantiate(crossPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Cross";
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.splitNorthEastSouthKernel))                     // 
        {
            childGameObject = Instantiate(splitPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Split North East South";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.splitNorthWestSouthKernel))
        {
            childGameObject = Instantiate(splitPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Split North West South";
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.splitWestNorthEastKernel))
        {
            childGameObject = Instantiate(splitPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Split West North East";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, -90, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.splitWestSouthEastKernel))
        {
            childGameObject = Instantiate(splitPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Split West South East";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.turnNorthEastKernel))
        {
            childGameObject = Instantiate(turnPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Turn North East";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, -90, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.turnNorthWestKernel))
        {
            childGameObject = Instantiate(turnPrefab,rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Turn North West";
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.turnSouthEastKernel))
        {
            childGameObject = Instantiate(turnPrefab,rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Turn South East";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.turnSouthWestKernel))
        {
            childGameObject = Instantiate(turnPrefab,rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Turn South West";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.straightVerticalKernel))
        {
            childGameObject = Instantiate(straightPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Straight Vertical";
            rootGameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
        }
        else if (CheckForSameFloatArray(fTiles, RoadKernels.straightHorizontalKernel))
        {
            childGameObject = Instantiate(straightPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "Straight Horizontal";
        }
        else
        {
            childGameObject = Instantiate(grassPrefab, rootGameObject.transform);
            childGameObject.transform.localPosition = new Vector3(1.5f, 0, 1.5f);
            rootGameObject.name = "House";
            BoxCollider collider = childGameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(3f, 0.5f, 3f);
            collider.center = new Vector3(-1.5f, 0.3f, -1.5f);

            InstantiateBuilding(childGameObject, true);
        }
    }

    void InstantiateBuilding(GameObject root, bool objectiveHouse)
    {
        BoxCollider collider = root.transform.parent.gameObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(2, 10, 2);


        GameObject house = Instantiate(houseBottomPrefabs[UnityEngine.Random.Range(0, houseBottomPrefabs.Length)]);
        house.transform.parent = root.transform;
        house.transform.localPosition = new Vector3(-.5f, 0.5f, -.5f);

        if (objectiveHouse) {
            collider = root.transform.parent.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(3, 10, 3);
            collider.isTrigger = true;
            GetComponent<City>().houses.Add(root.transform.parent.gameObject);
            root.transform.parent.gameObject.tag = "DeliverZone";
        }

        int randomMiddle = UnityEngine.Random.Range(0, 2);
        for(int i = 0; i < randomMiddle; i++)
        {
            GameObject middle = Instantiate(houseMiddlePrefabs[UnityEngine.Random.Range(0, houseMiddlePrefabs.Length)]);
            middle.transform.parent = root.transform;
            middle.transform.localPosition = new Vector3(-.5f, 1.75f * (i + 1), -.5f);

            if(i < randomMiddle)
            {
                GameObject roof = Instantiate(houseRoofPrefabs[UnityEngine.Random.Range(0, houseRoofPrefabs.Length)]);
                roof.transform.parent = root.transform;
                roof.transform.localPosition = new Vector3(-.5f, 1.5f * (i + 2), -.5f);
            }
        }

        if (randomMiddle == 0)
        {
            GameObject roof = Instantiate(houseRoofPrefabs[UnityEngine.Random.Range(0, houseRoofPrefabs.Length)]);
            roof.transform.parent = root.transform;
            roof.transform.localPosition = new Vector3(-.5f, 1.75f, -.5f);
        }

        root.transform.parent.transform.localRotation = Quaternion.Euler(new Vector3(0, UnityEngine.Random.Range(0, 3) * 90, 0));
    }

    /*
     * (FRANS)
     * Check was stupid so had to make my own lol 
     * It is like 01:22 so I might just be stupid
     * (Next day Note): I actually need some specific stuff, so it makes sense now!!!
     */
    public bool CheckForSameFloatArray(float[] a, float[] b)
    {
        for(int i = 0; i < a.Length;i++)
            if (b[i] == 0 && a[i] != b[i])
                return false;
        return true;
    }
}