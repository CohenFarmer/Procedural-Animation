using UnityEngine;

public class Vars : MonoBehaviour
{
    public string objectName;
    public float updateDelay = 1.5f;
    public Vector3 targetOffsets;
    public float rate = 1f;
    public int steps = 32;
    public float thresholdDistanceToTarget = 0.05f;
    public float speed = 0.01f;
    public float directionChange = 0.05f;
    public float heighChangeSpeed = 5f;
    public LayerMask floorLayer;
    public float rotationSpeed = 5f;
    public Vector3 headPositionFromMainBody;

    public float zRotationMin;
    public float zRotationMax;

    public float yRotationMin;
    public float yRotationMax;
    public float yApex;
    public float interpolationSpeed;
}
