using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trashcan : MonoBehaviour {
    public AudioClip[] hit;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    void OnCollisionEnter(Collision collision)
    {
        AudioSource.PlayClipAtPoint(hit[UnityEngine.Random.Range(0, hit.Length)], transform.position);
    }
}
