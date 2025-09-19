using System.Collections.Generic;
using UnityEngine;

public class BodyMovement : MonoBehaviour
{

    private bool _turnRight = false;

    private readonly List<GameObject> _bodySegments = new List<GameObject>();

    private Vars _settings;

    void Awake()
    {
        _settings = GetComponent<Vars>();
    }


    public Transform getFirstBodySegTransform()
    {
        return _bodySegments.Count > 0 ? _bodySegments[0].transform : null;
    }

    void Start()
    {

        int i = 0;
        while (true)
        {
            string segName = _settings.objectName + i;
            GameObject seg = GameObject.Find(segName);
            if (seg == null) break;
            _bodySegments.Add(seg);
            i++;
        }
    }


    private static Vector3 ConstrainDistance(Vector3 point, Vector3 anchor, float distance)
    {
        Vector3 delta = point - anchor;
        float mag = delta.magnitude;
        if (mag < 1e-5f) return anchor + Vector3.forward * distance; 
        return anchor + (delta / mag) * distance;
    }

    void Update()
    {
        if (_bodySegments.Count == 0 || _bodySegments[0] == null || _settings == null)
            return;


    _bodySegments[0].transform.Translate(Vector3.forward * _settings.speed, Space.Self);

        float rotationAmount = _turnRight ? _settings.directionChange : -_settings.directionChange;
        _bodySegments[0].transform.Rotate(0f, rotationAmount, 0f, Space.Self);


        for (int i = 1; i < _bodySegments.Count; i++)
        {
            Transform current = _bodySegments[i].transform;
            Transform previous = _bodySegments[i - 1].transform;

            float desiredDistance = Mathf.Max(_bodySegments[i].transform.localScale.z * 0.5f, 1e-3f);
            current.position = ConstrainDistance(current.position, previous.position, desiredDistance);

            Vector3 directionToLook = previous.position - current.position;
            if (directionToLook.sqrMagnitude > 1e-6f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToLook.normalized, Vector3.up);
                current.rotation = Quaternion.Slerp(current.rotation, targetRotation, Time.deltaTime * _settings.rotationSpeed);
            }
        }

        float flipChancePerSecond = 0.2f;
        float frameFlipThreshold = flipChancePerSecond * Time.deltaTime;
        if (Random.value < frameFlipThreshold)
        {
            _turnRight = !_turnRight;
        }
    }
}
