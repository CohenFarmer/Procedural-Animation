using System.Collections.Generic;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class IKManager : MonoBehaviour
{

    private List<GameObject> legRoots = new List<GameObject>();
    private List<GameObject> legEnds = new List<GameObject>();

    private List<Vector3> footTargets = new List<Vector3>();

    //public float thresholdDistanceToTarget = 0.05f;

    private List<Vector3> rotationAxis = new List<Vector3>();
    private List<float> min_angle = new List<float>();
    private List<float> max_angle = new List<float>();
    private List<GameObject> bodySegments = new List<GameObject>();
    private RayCast ray;
    private Vars var;
    private BodyMovement bodyMovement;
    public void RotateJoint(float _angle, int jointIndex, GameObject joint)
    {
        joint.transform.Rotate(rotationAxis[jointIndex] * _angle);
    }

    float CalculateSlope(GameObject joint, int currentLeg, int jointIndex)
    {
        float deltaTheta = 0.1f;
        float distance1 = GetDistance(legEnds[currentLeg].transform.position, footTargets[currentLeg]);

        RotateJoint(deltaTheta, jointIndex, joint);

        float distance2 = GetDistance(legEnds[currentLeg].transform.position, footTargets[currentLeg]);

        //reverse rotation
        RotateJoint(-deltaTheta, jointIndex, joint);

        return (distance2 - distance1) / deltaTheta;
    }

    float GetDistance(Vector3 point1, Vector3 point2)
    {
        // gets the distance between two points
        return Vector3.Distance(point1, point2);
    }

    void Awake()
    {
        var = GetComponent<Vars>();
        bodyMovement = GetComponent<BodyMovement>();
    }

    void setupLegs()
    {
        foreach (GameObject bodySeg in bodySegments)
        {
            foreach (Transform child in bodySeg.transform)
            {
                GameObject currentLeg = child.gameObject;
                GameObject currentJoint = currentLeg.transform.GetChild(0).gameObject;
                legRoots.Add(currentJoint);
                min_angle.Add(var.yRotationMin);
                max_angle.Add(var.yRotationMax);
                rotationAxis.Add(new Vector3(0, 1, 0));
                while (true)
                {
                    currentJoint = currentJoint.transform.GetChild(0).gameObject;
                    //min_angle.Add(-30f);
                    //max_angle.Add(90f);
                    //rotationAxis.Add(new Vector3(0, 0, 1));
                    if (currentJoint.transform.GetChild(0).transform.childCount == 0)
                    {
                        min_angle.Add(var.zRotationMin);
                        max_angle.Add(var.zRotationMax);
                        rotationAxis.Add(new Vector3(0, 0, 1));
                        break;
                    }
                    else
                    {
                        min_angle.Add(var.zRotationMin);
                        max_angle.Add(var.zRotationMax);
                        //min_angle.Add(-30f);
                        //max_angle.Add(90f);
                        rotationAxis.Add(new Vector3(0, 0, 1));
                    }
                }
                currentJoint = currentJoint.transform.GetChild(0).gameObject;
                legEnds.Add(currentJoint);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ray = GetComponent<RayCast>();
        int seg = 0;
        while (GameObject.Find(var.objectName + seg) != null)
        {
            bodySegments.Add(GameObject.Find(var.objectName + seg));
            seg++;
        }

        setupLegs();
    }
    float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }

    Vector3 NormalizeEulerAngles(Vector3 euler)
    {
        euler.x = NormalizeAngle(euler.x);
        euler.y = NormalizeAngle(euler.y);
        euler.z = NormalizeAngle(euler.z);
        return euler;
    }

    float ClampAngle(float angle, float min, float max, bool YAxis, int currentLeg)
    {
        //leg1 left side pos is down
        //45
        //-10, 90

        //-45
        //-90, 10
    angle = NormalizeAngle(angle);

        bool isRightSide = currentLeg % 2 == 1;

    if (!YAxis && isRightSide)
    {
        // For mirrored Z-axis joints
        //float mirroredAngle = -angle;
        float mirroredMin = -max; // Notice flip
        float mirroredMax = -min;
        return Mathf.Clamp(angle, mirroredMin, mirroredMax);
        //return angle;
    }
    else
    {
        return Mathf.Clamp(angle, min, max);
    }
    }

    // Update is called once per frame
    void Update()
    {
        //start by getting target positions of each foot
        footTargets = ray.targetPositions;

        for (int currentLeg = 0; currentLeg < legRoots.Count; currentLeg++)
        {
            int steps = var.steps;
            float rate = var.rate;
            for (int i = 0; i < steps; ++i)
            {
                if (GetDistance(legEnds[currentLeg].transform.position, footTargets[currentLeg]) < var.thresholdDistanceToTarget)
                {
                    break;
                }

                int jointIndex = 0;
                GameObject currentJoint = legRoots[currentLeg];
                while (true)
                {
                    float slope = CalculateSlope(currentJoint, currentLeg, jointIndex);
                    float deltaAngle = -slope * rate;
                    Vector3 localEuler = NormalizeEulerAngles(currentJoint.transform.localEulerAngles);
                    if (jointIndex == 0)
                    {
                        localEuler.y += deltaAngle;
                        localEuler.y = ClampAngle(localEuler.y, min_angle[jointIndex], max_angle[jointIndex], true, currentLeg);
                    }
                    else
                    {
                        localEuler.z += deltaAngle;
                        localEuler.z = ClampAngle(localEuler.z, min_angle[jointIndex], max_angle[jointIndex], false, currentLeg);
                    }
                    Quaternion currentRotation = currentJoint.transform.localRotation;
                    Quaternion targetRotation = Quaternion.Euler(localEuler);
                    currentJoint.transform.localRotation = Quaternion.Lerp(currentRotation, targetRotation, Time.deltaTime * 100f);
                    currentJoint = currentJoint.transform.GetChild(0).gameObject;
                    if (currentJoint.transform.childCount == 0) break;
                    jointIndex += 1;
                }
            }
        }
    }
}
