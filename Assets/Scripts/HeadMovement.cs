using UnityEngine;

public class HeadMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private BodyMovement bodyMovement;
    private Vars var;
    private GameObject head;

    void Awake()
    {
        bodyMovement = GetComponent<BodyMovement>();
        var = GetComponent<Vars>();
    }
    void Start()
    {
        head = GameObject.Find(var.objectName + "_head");
    }

    // Update is called once per frame
    void Update()
    {
        Transform bodyTransform = bodyMovement.getFirstBodySegTransform();
        head.transform.rotation = bodyTransform.rotation;


        Vector3 localOffset = var.headPositionFromMainBody;
        head.transform.position = bodyTransform.TransformPoint(localOffset);
        
    }
}
