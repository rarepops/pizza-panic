using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotater : MonoBehaviour {

	private float rotationRate = 50.0f;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		transform.localRotation *= Quaternion.Euler(0.0f, rotationRate * Time.deltaTime, 0.0f);
	}
}
