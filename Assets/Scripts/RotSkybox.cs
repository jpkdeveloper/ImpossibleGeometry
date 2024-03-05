using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotSkybox : MonoBehaviour
{
    public float RotateSpeed = 1;
    public Vector3 RotationAxisChange;

    public Material material;

    // Update is called once per frame
    void Start()
    {
        material = RenderSettings.skybox;
    }

    private void Update()
    {
        material.SetFloat("_Rotation", Time.time * RotateSpeed);
        //material.SetVector("_RotationAxis", Time.time * RotationAxisChange);
    }
}
