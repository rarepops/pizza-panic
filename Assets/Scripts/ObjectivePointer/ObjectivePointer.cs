using UnityEngine.UI;
using UnityEngine;

public class ObjectivePointer : MonoBehaviour
{
    public AnimationCurve angleTransformationCurve;
    public Transform objective;

    private const float FOV_OFFSET = 10.0f;

    [SerializeField] private Transform _observer;
    [SerializeField] private RectTransform _iconTransform;
    [SerializeField] private Image _icon;

    private Camera _camera;
    private Vector2 _screenCenter;

    private float widthFOVAngle;
    private float aspect;

    void Start()
    {
        _observer = GameObject.FindGameObjectWithTag("MainCamera").transform; // #TODO make this the true camera eye point, not camera position
        _camera = _observer.GetComponent<Camera>();
        _screenCenter = new Vector2(Screen.width / 2, (Screen.height / 2));

        widthFOVAngle = ((_camera.fieldOfView - FOV_OFFSET) * _camera.aspect) / 2;
        aspect = _camera.aspect;
    }


    void Update()
    {
        // If we do not have an objective; return
        if (!objective)
            return;

        Vector3 target = objective.position - _observer.position;
        Vector3 observer = _observer.forward;

        // Dont take height or distance into account
        target.Normalize();
        target.y = 0;
        observer.y = 0;

        Vector2 position = Vector2.zero;

        // #TODO blend between two modes?
        // Inside camera fustrum
        if (Vector3.Dot(target, observer) > Mathf.Cos(widthFOVAngle * Mathf.Deg2Rad))
        {
            _icon.enabled = true;
            position = _camera.WorldToScreenPoint(objective.position);
        }
        // outside camera fustrum
        else
        {
            float angle = Mathf.Rad2Deg * Mathf.Atan2(target.z, target.x);

            position = _screenCenter;

            float t = Mathf.Abs((angle + 90.0f) % 270.0f) / (90.0f + 90.0f - widthFOVAngle);
            float x = target.x * (1.0f + angleTransformationCurve.Evaluate(Mathf.Clamp(t, 0.0f, 1.0f)));

            if (Mathf.Abs(x) / Mathf.Abs(target.z) < aspect)
            {
                position.y += Mathf.Sign(target.z) * ((Screen.height / 2) - (_iconTransform.rect.height / 2));
                position.x += target.x * Screen.width / 2;
            }
            else
            {
                position.y += target.z * Screen.height / 2;
                position.x += Mathf.Sign(target.x) * ((Screen.width / 2) - (_iconTransform.rect.width / 2));
            }
        }

        // Update the position of the icon
        _iconTransform.position = position;
    }


    void OnDrawGizmos()
    {
        // Draw a line between observer and objective
        Debug.DrawLine(_observer.position, objective.position);
    }
}
