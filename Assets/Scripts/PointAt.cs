// #DATE#
using UnityEngine;

public class PointAt : MonoBehaviour {
	public Transform target;
	private Transform _transform;


	private void Start() {
		_transform = transform;
	}


	private void Update() {
		if(target != null){
			_transform.LookAt(target);
			Vector3 angles = transform.eulerAngles;
			transform.eulerAngles = new Vector3(0, angles.y, 0);
		}
	}

}