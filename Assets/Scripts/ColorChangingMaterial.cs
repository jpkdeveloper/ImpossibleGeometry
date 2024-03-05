using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorChangingMaterial : MonoBehaviour
{
    [SerializeField] Renderer render;
    [SerializeField] Gradient gradient;

    [SerializeField] float MaxDuration;

    Material material;

    [SerializeField] bool IsSharedMaterial = false;

    void Start()
    {
        if (IsSharedMaterial)
        {
            material = render.sharedMaterial;
        }

        else material = render.material;


        //material = render.sharedMaterial;
    }

    void Update()
    {
        // Calculate the current time based on ping pong within the specified duration
        float t = Mathf.PingPong(Time.time / MaxDuration, 1f);

        // Calculate the current color from the gradient based on time
        Color currentColor = gradient.Evaluate(t);

        // Set the material color
        material.color = currentColor;
    }
}
