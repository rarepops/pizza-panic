// #DATE#
using UnityEngine;

public class PointAt : MonoBehaviour {
	public Transform target;
	public Transform parent;
	public float yOffset;
	public float forwardOffset;
	private Transform _transform;


	private void Start() {
		_transform = transform;
	}


	private void Update() {
		if(target != null){
			_transform.position = parent.position;
			_transform.LookAt(target);
			Vector3 angles = transform.eulerAngles;
			_transform.eulerAngles = new Vector3(0, angles.y, 0);
			_transform.position += Vector3.up * yOffset + parent.transform.forward  * forwardOffset;
		}   
	}

}