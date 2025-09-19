using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CreatureSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 bodyLocalScale;
    public int bodySegments = 3;
    public float headSize = 1;
    public List<Vector3> sizeBodySegments = new List<Vector3>();
    public Vector3 bodyLocalPosition;
    public List<float> lengthLegSegments = new List<float>();
    public List<float> sizeLegSegments = new List<float>();
    public List<float> sizeJoints = new List<float>();
    public int numberLegsEachSide;
    public int numberJointsEachLeg;

    //public static GameObject bodyObject;

    public string objectName;
    private List<GameObject> bodyObjects = new List<GameObject>();
    public List<int> legPositions = new List<int>();
    private GameObject head;


    void Awake()
    {
        for (int bodySegment = 0; bodySegment < bodySegments; bodySegment++)
        {
            GameObject bodyObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bodyObject.name = objectName + bodySegment;
            bodyObject.transform.position = new Vector3(bodyLocalPosition.x, bodyLocalPosition.y, bodyLocalPosition.z - sizeBodySegments[bodySegment].z * 0.8f * bodySegment); ;
            bodyObject.transform.localScale = sizeBodySegments[bodySegment];
            bodyObject.GetComponent<Renderer>().material.color = Color.black;
            bodyObjects.Add(bodyObject);
            //bodyObject
        }
        head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = objectName + "_head";
        head.transform.position = bodyObjects[0].transform.position + new Vector3(0, 0, headSize);
        head.transform.localScale = new Vector3(headSize / 2, headSize, headSize / 3);
        head.GetComponent<Renderer>().material.color = Color.black;

        //bodyObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        //bodyObject.name = objectName;

        //bodyObject.transform.position = bodyLocalPosition;

    
        //bodyObject.transform.localScale = bodyLocalScale;
        //bodyObject.GetComponent<Renderer>().material.color = Color.black;
        //5 and 4 legs
        //5/4 = 1
        //5 % 4 =
        for (int i = 0; i < numberLegsEachSide * 2; i++)
        {
            GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leg.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            if (i < numberLegsEachSide)
            {
                Quaternion rotation = Quaternion.Euler(0, 0, 180);  // rotate 0, 45, 90, 135 degrees
                leg.transform.localRotation = rotation;
            }

            leg.name = "leg" + (i + 1);

            int xDir = 1;
            if (i < numberLegsEachSide) xDir = -1;
    

            leg.transform.position = new Vector3(
            bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform.position.x + xDir * bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform.localScale.x / 3,
            bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform.position.y - bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform.localScale.y * 0.25f,
            bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform.position.z /*+ (zScalePercent / Mathf.Max(numberLegsEachSide - 1, 1) * (i % numberLegsEachSide) - (zScalePercent / 2) * Mathf.Min(numberLegsEachSide - 1, 1))*/
            );

        
            leg.transform.SetParent(bodyObjects[legPositions[i % numberLegsEachSide] - 1].transform);

          
            leg.GetComponent<Renderer>().material.color = Color.black;

            GameObject previousJoint = leg;
            float totalDist = 0;
            for (int j = 0; j < numberJointsEachLeg; j++)
            {
                GameObject joint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                joint.transform.localScale = new Vector3(sizeJoints[j], sizeJoints[j], sizeJoints[j]);

                joint.name = "joint" + (j + 1);

                //joint.transform.SetParent(previousJoint.transform);
                joint.transform.localRotation = leg.transform.localRotation;
                joint.transform.position = new Vector3(
                    leg.transform.position.x + xDir * totalDist,
                    leg.transform.position.y,
                    leg.transform.position.z
                );
                if (j < numberJointsEachLeg - 1) totalDist += lengthLegSegments[j];
                joint.transform.SetParent(previousJoint.transform);

                if (j > 0)
                {
                    GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    limb.transform.localScale = new Vector3(sizeLegSegments[j - 1], lengthLegSegments[j - 1] / 2, sizeLegSegments[j - 1]);
                    limb.transform.localRotation = previousJoint.transform.localRotation;
                    limb.transform.position = new Vector3(
                        previousJoint.transform.position.x + xDir * lengthLegSegments[j - 1] / 2,
                        previousJoint.transform.position.y,
                        previousJoint.transform.position.z
                    );
                    limb.transform.Rotate(new Vector3(0, 0, 90f));
                    limb.transform.SetParent(previousJoint.transform);
                    limb.GetComponent<Renderer>().material.color = Color.black;
                }
                joint.GetComponent<Renderer>().material.color = Color.black;
                //joint.transform.localRotation = leg.transform.localRotation;
                previousJoint = joint;
            }
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
