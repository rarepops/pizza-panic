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

    private City city;

	// Use this for initialization
	void Start ()
    {
        resourcePool = new List<Resource>();
        StartCoroutine(InitResources(3));

        city = GetComponent<City>();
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
		//        resourcePool.Remove(res);
		//        Destroy(res.gameObject);

		//       resourcePool.Add(Instantiate(resourcePrefab, transform.position, UnityEngine.Random.rotationUniform).GetComponent<Resource>());
		Vector3 randFactoryPosition = city.factoryPosition[UnityEngine.Random.Range(0, city.factoryPosition.Count)];
		Vector3 rndCircle = UnityEngine.Random.onUnitSphere;
		res.transform.parent = null;
		res.GetComponent<Rigidbody>().isKinematic = false;
		res.GetComponent<Rigidbody>().mass = 1;
		rndCircle.y = 0;
		randFactoryPosition += rndCircle * 2;
		res.transform.position = randFactoryPosition;
		res.transform.rotation = UnityEngine.Random.rotationUniform;
	}

    IEnumerator InitResources(int numOfRes)
    {
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < numOfRes; i++)
        {
            Vector3 randFactoryPosition = city.factoryPosition[UnityEngine.Random.Range(0, city.factoryPosition.Count)];
            Vector3 rndCircle = UnityEngine.Random.onUnitSphere;
            rndCircle.y = 0;
            randFactoryPosition += rndCircle * 2;
			Resource resource = Instantiate(resourcePrefab, randFactoryPosition, UnityEngine.Random.rotationUniform).GetComponent<Resource>();
			resource.SetType((ResourceType)i);
			resourcePool.Add(resource);
            yield return new WaitForSeconds(1f);
        }
    }
}
