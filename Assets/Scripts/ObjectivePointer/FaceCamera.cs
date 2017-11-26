using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform _camera;
    private Transform _transform;


    void Start()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera").transform;
        _transform = transform;
    }


    void Update()
    {
        _transform.LookAt(_camera);
    }
}
