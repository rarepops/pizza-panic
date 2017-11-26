using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scaler : MonoBehaviour {

	float time = 1.0f;
	public float AddToScale;
	public float scaleSpeed = 5.0f;
	public float timerOffSet;
	public float xScale;
	public float yScale;

	// Use this for initialization
	void Start () {
		time += timerOffSet;
	}
	
	// Update is called once per frame
	void Update () {
		time += Time.deltaTime * scaleSpeed;

		Mathf.Sin (time);

		transform.localScale = new Vector3 (Mathf.Cos (time) * xScale + AddToScale, Mathf.Sin (time) * yScale + AddToScale, transform.localScale.z );

//
//		if(time > 1.0f){
//			time = 0.0f;
//		}
//


		//transform.localScale 
	}
}
