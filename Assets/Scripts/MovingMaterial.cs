using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingMaterial : MonoBehaviour
{
    // Scroll main texture based on time
    [SerializeField] Vector2 scrollSpeed;
    [SerializeField] Renderer render;
    Material material;
    [SerializeField] bool IsSharedMaterial = false;

    void Start()
    {
        if (IsSharedMaterial)
        {
            material = render.sharedMaterial;
        }

        else material = render.material;
    }

    void Update()
    {
        Vector2 offset = Time.time * scrollSpeed;
        material.mainTextureOffset = offset;
    }
}
