// #DATE#
using UnityEngine;

public class PointAt : MonoBehaviour {
	public Transform target;
	public float yOffset = 1.0f;
	public float forwardOffset = 1.0f;
	private Transform _transform;


	private void Start() {
		_transform = transform;
	}


	private void Update() {
		if(target != null){
			_transform.LookAt(target);
			Vector3 angles = transform.eulerAngles;

			_transform.position =  _transform.parent.position + Vector3.up * yOffset + _transform.forward  * forwardOffset;
	
			transform.eulerAngles = new Vector3(0, angles.y, 0);
		}
	}

}