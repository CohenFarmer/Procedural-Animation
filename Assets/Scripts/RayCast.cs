using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using System.Security.Cryptography;
using Unity.Collections;


public class RayCast : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Ray ray;
    private bool wasRunning;
    public float delayMagnitude = 5f;
    BodyMovement bodyMovement;
    //public List<GameObject> targets = new List<GameObject>();
    public List<Vector3> targetPositions = new List<Vector3>();
    //public Vector3 targetOffsets;

    private List<Vector3> legStart = new List<Vector3>();

    private List<Vector3> directions = new List<Vector3>();

    //public LayerMask floorLayer;
    private bool first = true;
    //public string objectName;

    private float originalY;

    private List<Vector3> distances = new List<Vector3>();
    private List<Vector3> endPosition = new List<Vector3>();
    private List<Vector3> startPosition = new List<Vector3>();

    //public float updateDelay = 1.5f; // seconds
    //offset of the timers for legs diagonal
    private List<float> legTimers = new List<float>();

    private List<GameObject> bodySegments = new List<GameObject>();

    private List<GameObject> legs = new List<GameObject>();
    private List<GameObject> feet = new List<GameObject>();

    private List<bool> legInMovement = new List<bool>();

    private Vars var;
    private CreatureSpawner creatureSpawner;
    private List<bool> atTargetPosition = new List<bool>();

    void Awake()
    {
        var = GetComponent<Vars>();
        bodyMovement = GetComponent<BodyMovement>();
        creatureSpawner = GetComponent<CreatureSpawner>();
    }

    void Start()
    {
        int seg = 0;
        while (GameObject.Find(var.objectName + seg) != null)
        {
            bodySegments.Add(GameObject.Find(var.objectName + seg));
            seg++;
        }
        originalY = bodySegments[0].transform.position.y;
        //wasRunning = bodyMovement.running;

        //get body seg, 0 - final seg (head to tail)
        //body seg 0 has first left and right so 0 and 3 if 6 legs in total
        foreach (GameObject bodySeg in bodySegments)
        {
            foreach (Transform child in bodySeg.transform)
            {
                legs.Add(child.gameObject);
                legInMovement.Add(false);
                legStart.Add(new Vector3(child.localPosition.x * bodySeg.transform.localScale.x,
                child.localPosition.y * bodySeg.transform.localScale.y,
                child.localPosition.z * bodySeg.transform.localScale.z));

                GameObject currentJoint = child.gameObject;

                while (true)
                {
                    currentJoint = currentJoint.transform.GetChild(0).gameObject;
                    if (currentJoint.transform.childCount == 0)
                    {
                        feet.Add(currentJoint);
                        //Debug.Log($"{currentJoint.name}");
                        atTargetPosition.Add(true);
                        break;
                    }
                }
            }
        }

        int legCount = 0;
        for (int i = 0; i < legs.Count / 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                int index = legs.Count / 2 * j + i;
                int xDir = -1;
                if (j == 1) xDir = 1;
                targetPositions.Add(new Vector3(legs[legCount].transform.position.x + var.targetOffsets.x * xDir, 0f, legs[legCount].transform.position.z + var.targetOffsets.z));

                directions.Add(targetPositions[legCount]);
                directions[legCount] = directions[legCount] - legs[legCount].transform.position;
                endPosition.Add(targetPositions[legCount]);
                startPosition.Add(targetPositions[legCount]);
                //Debug.Log($"{i} {directions[i].normalized}");


                if (index < legs.Count / 2)
                {
                    if (index % 2 == 0) legTimers.Add(0);
                    else legTimers.Add(var.updateDelay / 2);
                }
                else
                {
                    if ((index - legs.Count / 2) % 2 == 0) legTimers.Add(var.updateDelay / 2);
                    else legTimers.Add(0);
                }
                legCount++;
            }
        }
    }

    void adjustDirectionRay(int i, Vector3 hit_point, Vector3 origin, int legIndex)
    {

        Vector3 firstDirectionVector = distances[legIndex];
        Vector3 currentDirectionVector = hit_point - origin;
        float targetMagnitude = firstDirectionVector.magnitude;

        // if there is a large enough difference then do this
        if (Mathf.Abs(targetMagnitude - currentDirectionVector.magnitude) > 0.05f)
        {
            //the new y of the current direction vector (if y is bigger)
            float y_new = currentDirectionVector.y;
            float z_new = firstDirectionVector.z;
            float x_new;
            //if the first measured magnitude of vector was less then 0 it was on left
            if (firstDirectionVector.x < 0)
            {
                x_new = -Mathf.Sqrt(Mathf.Max(targetMagnitude * targetMagnitude - y_new * y_new - z_new * z_new, 0));
            }
            else
            {
                x_new = Mathf.Sqrt(Mathf.Max(targetMagnitude * targetMagnitude - y_new * y_new - z_new * z_new, 0));
            }
            directions[legIndex] = Vector3.Lerp(directions[legIndex], new Vector3(x_new, directions[legIndex].y, directions[legIndex].z), 0.01f);
            //Debug.Log($"{directions[i]}");
        }
    }

    Vector3 linearCurve(Vector3 p0, Vector3 p1, float t) {
        return p0 + t * (p1 - p0);
    }

    float easeOutElastic(float t)
    {
        const float c4 = 2f * Mathf.PI / 3f;
        return t == 0 ? 0 : t == 1 ? 1 : Mathf.Pow(2, -10 * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1;
    }

    float easeInElastic(float t)
    {
        const float c4 = 2f * Mathf.PI / 3f;
        return t == 0 ? 0 : t == 1 ? 1 : -Mathf.Pow(2, 10 * t - 10) * Mathf.Sin((t * 10f - 10.75f) * c4);
    }

    float easeInSine(float t)
    {
        return 1 - Mathf.Cos((t + Mathf.PI) / 2);
    }

    float easeInCirc(float t)
    {
        return 1 - Mathf.Sqrt(1 - Mathf.Pow(t, 2));
    }

    void rayHitGroundLogic(int i, RaycastHit hit, Vector3 origin, int legIndex)
    {
        Vector3 hit_point = hit.point;

        int otherLegInd;
        if (legIndex % 2 == 0) otherLegInd = legIndex + 1;
        else otherLegInd = legIndex - 1;

        if (legTimers[legIndex] > var.updateDelay)
        {
            //targetPositions[legIndex] = hit_point;
            legTimers[legIndex] = 0;
            legInMovement[legIndex] = true;
            startPosition[legIndex] = feet[legIndex].transform.position;
            endPosition[legIndex] = hit_point;
        }
        if (legInMovement[legIndex])
        {
            float apex = 0.5f;
            float yApex = var.yApex;
            float t = legTimers[legIndex] % 1f * var.interpolationSpeed;
            t = Mathf.Min(t, 1f);
            //t = easeOutElastic(t);
            //t = easeInSine(t);
            //t = easeInElastic(t);
            t = easeInCirc(t);
            if (Mathf.Abs(startPosition[legIndex].y - endPosition[legIndex].y) > 0.1f && startPosition[legIndex].y < endPosition[legIndex].y)
            {
                apex = 0.25f;
                yApex = var.yApex * 2f + endPosition[legIndex].y - startPosition[legIndex].y;
            }
            Vector3 p1 = startPosition[legIndex] + (endPosition[legIndex] - startPosition[legIndex]) * apex + new Vector3(0, yApex, 0);
            Vector3 p0 = linearCurve(startPosition[legIndex], p1, t);
            Vector3 p2 = linearCurve(p1, endPosition[legIndex], t);
            targetPositions[legIndex] = linearCurve(p0, p2, t);
            //targetPositions[legIndex] = Vector3.Lerp(Vector3, finalPosition[legIndex], 0.1f);
        }
        if ((targetPositions[legIndex] - endPosition[legIndex]).magnitude <= var.thresholdDistanceToTarget)
        {
            legInMovement[legIndex] = false;
        }
        /*if ((targetPositions[legIndex] - feet[legIndex].transform.position).magnitude > var.thresholdDistanceToTarget * 1.5 && atTargetPosition[otherLegInd])
        {
            targetPositions[legIndex] = Vector3.Lerp(targetPositions[legIndex], hit_point, 0.01f);
            atTargetPosition[legIndex] = false;
        }
        else if ((targetPositions[legIndex] - feet[legIndex].transform.position).magnitude <= var.thresholdDistanceToTarget * 1.5 && !atTargetPosition[legIndex])
        {
            atTargetPosition[legIndex] = true;
        }
        else if ((targetPositions[legIndex] - hit_point).magnitude >= delayMagnitude)
        {
            atTargetPosition[legIndex] = false;
            targetPositions[legIndex] = hit_point;
        }*/

        if (distances.Count < legs.Count)
        {
            distances.Add(hit_point - origin);
        }
        else
        {
            adjustDirectionRay(i, hit_point, origin, legIndex);
        }

    }


    // Update is called once per frame
    void Update()
    {

        int left_count = 0;
        int right_count = 0;

        float front_avg_y = 0f;
        float back_avg_y = 0f;

        int front_count = 0;
        int back_count = 0;

        int legCount = 0;
        List<float> bodySegYPositionLeft = new List<float>();
        List<float> bodySegYPositionRight = new List<float>();

        for (int i = 0; i < bodySegments.Count; i++)
        {
            bodySegYPositionLeft.Add(0f);
            bodySegYPositionRight.Add(0f);
        }

        for (int index = 0; index < legs.Count / 2; index++)
        {

            for (int j = 0; j < 2; j++)
            {
                int i = legs.Count / 2 * j + index;

                legTimers[legCount] += Time.deltaTime;

                float angleY = bodySegments[creatureSpawner.legPositions[index] - 1].transform.eulerAngles.y * Mathf.Deg2Rad;

                float cos = Mathf.Cos(angleY);
                float sin = Mathf.Sin(angleY);

                Vector3 origin = bodySegments[creatureSpawner.legPositions[index] - 1].transform.position + new Vector3(legStart[legCount].x * cos + legStart[legCount].z * sin, legStart[legCount].y, -legStart[legCount].x * sin + legStart[legCount].z * cos);
                float x = directions[legCount].x * cos + directions[legCount].z * sin;
                float z = -directions[legCount].x * sin + directions[legCount].z * cos;
                Vector3 direction = new Vector3(x, directions[legCount].y, z);

                direction = direction.normalized;

                ray = new Ray(origin, direction);

                if (Physics.Raycast(ray, out RaycastHit hit, 20f, var.floorLayer))
                {
                    rayHitGroundLogic(index, hit, origin, legCount);

                    if (i < legs.Count / 2)
                    {
                        bodySegYPositionLeft[creatureSpawner.legPositions[index] - 1] += targetPositions[legCount].y;
                        left_count++;
                    }
                    else
                    {
                        bodySegYPositionRight[creatureSpawner.legPositions[index] - 1] += targetPositions[legCount].y;
                        right_count++;
                    }
                    if ((i >= legs.Count / 4 && i < legs.Count / 2) || (i >= (legs.Count / 4 + legs.Count / 2)))
                    {
                        front_avg_y += targetPositions[legCount].y;
                        front_count++;
                    }
                    else
                    {
                        back_avg_y += targetPositions[legCount].y;
                        back_count++;
                    }
                }
                legCount++;
            }
        }

        float front_y = front_count > 0 && back_count > 0 ? front_avg_y / front_count : 0f;
        float back_y = back_count > 0 && front_count > 0 ? back_avg_y / back_count : 0f;

        float forward_height_diff = front_y - back_y;
        float pitchAngle = Mathf.Clamp(forward_height_diff * 30f, -15f, 15f);

        for (int i = 0; i < bodySegments.Count; i++)
        {
            float left_y = left_count > 0 ? bodySegYPositionLeft[i] : 0f;
            float right_y = right_count > 0 ? bodySegYPositionRight[i] : 0f;
            float side_height_diff = right_y - left_y;
            float new_y = bodySegYPositionLeft[i] + bodySegYPositionRight[i];
            float rollAngle = Mathf.Clamp(side_height_diff * 30f, -15f, 15f);
            if (new_y == 0) continue;
            bodySegments[i].transform.position = Vector3.Lerp(bodySegments[i].transform.position, bodySegments[i].transform.position + new Vector3(0f, new_y / 2 - (bodySegments[i].transform.position.y - originalY), 0f), Time.deltaTime * var.heighChangeSpeed);
            Quaternion targetRotation = Quaternion.Euler(bodySegments[i].transform.eulerAngles.x, bodySegments[i].transform.eulerAngles.y, rollAngle);
            bodySegments[i].transform.rotation = Quaternion.Slerp(bodySegments[i].transform.rotation, targetRotation, Time.deltaTime * var.rotationSpeed);
        }

        Quaternion targetRotation2 = Quaternion.Euler(pitchAngle, bodySegments[0].transform.eulerAngles.y, bodySegments[0].transform.eulerAngles.z);
        bodySegments[0].transform.rotation = Quaternion.Slerp(bodySegments[0].transform.rotation, targetRotation2, Time.deltaTime * var.rotationSpeed);

    }
}
