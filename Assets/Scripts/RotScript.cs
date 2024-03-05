using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotScript : MonoBehaviour
{

    [Header("_Attributes_")]
    public Vector3 LookRotation = Vector3.zero;

    public void Start()
    {
        
    }

    private void Update()
    {

        transform.rotation *= Quaternion.AngleAxis(LookRotation.z * Time.deltaTime, Vector3.forward) *
                      Quaternion.AngleAxis(LookRotation.y * Time.deltaTime, Vector3.up) *
                      Quaternion.AngleAxis(LookRotation.x * Time.deltaTime, Vector3.right);  
    }
}