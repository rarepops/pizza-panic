using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * Takes care of spawning new Resource, knows which resource there is in the world and needs to be told when an object is delivered
 */
public class ResourceHandler: MonoBehaviour {
    public GameObject resourcePrefab;
    public List<Resource> resourcePool;    // Resource currently spawned

	// Use this for initialization
	void Start ()
    {
        resourcePool = new List<Resource>();
        StartCoroutine(InitResources(4));
	}

    public bool ResourcesAvailable()
    {
        if (resourcePool.Count > 0)
            return true;

        return false;
    }

    public ResourceType RandomResourceTypeInPool()
    {
        if (resourcePool.Count <= 0) return ResourceType.None;
        return resourcePool[UnityEngine.Random.Range(0, resourcePool.Count - 1)].type;
    }

    public void ResourceDelivered(Resource res)
    {
        resourcePool.Remove(res);
        Destroy(res.gameObject);

        resourcePool.Add(Instantiate(resourcePrefab, transform.position, UnityEngine.Random.rotationUniform).GetComponent<Resource>());
    }

    IEnumerator InitResources(int numOfRes)
    {
        yield return new WaitForSeconds(6);

        for (int i = 0; i < numOfRes; i++)
        {
            resourcePool.Add(Instantiate(resourcePrefab, transform.position, UnityEngine.Random.rotationUniform).GetComponent<Resource>());
            yield return new WaitForSeconds(1);
        }
    }
}
