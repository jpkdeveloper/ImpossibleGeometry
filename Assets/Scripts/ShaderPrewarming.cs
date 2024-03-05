using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaderPrewarming : MonoBehaviour
{
    [SerializeField] List<Material> materials;

    private void Reset()
    {
        var renders = FindObjectsOfType<Renderer>();

        foreach (var render in renders)
        {
            if(!materials.Contains(render.sharedMaterial))
            {
                materials.Add(render.sharedMaterial);
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        foreach (Material material in materials)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Renderer renderer = obj.GetComponent<Renderer>();
            renderer.material = material;
            renderer.enabled = false; // Hide object from view
        }
    }

}
