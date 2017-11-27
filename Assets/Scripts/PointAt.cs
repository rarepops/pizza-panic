// #DATE#
using UnityEngine;

public class PointAt : MonoBehaviour {

	public Transform target;
	public Transform parent;
	public float yOffset;
	public float forwardOffset;
	private Transform _transform;
    public Objective objective;

    private MeshRenderer rend;


	private void Start() {
		_transform = transform;
        rend = GetComponent<MeshRenderer>();
	}


	private void Update() {
        target = objective.objectivePosition;

		if(target != null){
            if (!rend.enabled)
                rend.enabled = true;

            _transform.position = parent.position;
			_transform.LookAt(target);

            rend.material.color = Resource.colors[(int)objective.objectiveType];

			Vector3 angles = transform.eulerAngles;
			_transform.eulerAngles = new Vector3(0, angles.y - 45, 0);
			_transform.position += Vector3.up * yOffset + parent.transform.forward  * forwardOffset;
		}
        else
            rend.enabled = false;
    }

}