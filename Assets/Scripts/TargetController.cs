using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class TargetController : MonoBehaviour
{
    public GameObject body;
    public List<GameObject> targets = new List<GameObject>();
    public List<float> zAxisOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject target in targets)
        {
            zAxisOffset.Add(target.transform.position.z);
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < 4; i++) 
        {
            if (i % 2 == 1 && body.transform.position.z - zAxisOffset[i] >= 0)
            {
                targets[i].transform.Translate(new Vector3(0, 0, 7f));
                zAxisOffset[i] = targets[i].transform.position.z;
            }
            if (i % 2 == 0 && Math.Abs(zAxisOffset[i] - body.transform.position.z) >= 7f)
            {
                targets[i].transform.Translate(new Vector3(0, 0, 7f));
                zAxisOffset[i] = targets[i].transform.position.z;
            }
        }
    }
}
