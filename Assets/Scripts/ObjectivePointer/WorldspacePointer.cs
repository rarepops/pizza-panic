using UnityEngine;



public class WorldspacePointer : MonoBehaviour
{
    private Transform _target;
    private Transform _observer;
    private Canvas _canvas;
    private float widthFOVAngle;


    void Start()
    {
        _target = transform;
        _observer = GameObject.FindGameObjectWithTag("MainCamera").transform;
        _canvas = GetComponent<Canvas>();

        Camera camera = _observer.GetComponent<Camera>();
        Debug.Log(camera.fieldOfView);
        widthFOVAngle = ((camera.fieldOfView - 10.0f) * camera.aspect) / 2;
        Debug.Log(widthFOVAngle);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 target = _target.forward;
        Vector3 observer = _observer.forward;

        target.y = 0;
        observer.y = 0;

        // If were not in screen disable this
        if (Vector3.Dot(target, observer) > -Mathf.Cos(widthFOVAngle * Mathf.Deg2Rad))
        {
            _canvas.enabled = false;
        }
        else
        {
            _canvas.enabled = true;
        }
    }
}
