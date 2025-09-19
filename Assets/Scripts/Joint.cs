using System.Collections.Generic;
using UnityEngine;

public class Joint : MonoBehaviour
{
    public Joint m_child;
    public Vector3 rotationAxis;

    public Joint GetChild()
    {
        return m_child;
    }

    public void RotateJoint(float _angle)
    {
        transform.Rotate(rotationAxis * _angle);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
