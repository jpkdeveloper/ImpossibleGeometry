using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [SerializeField] PlayerDepthReset player;
    [SerializeField] GameObject newStartPoint;
    [SerializeField] List<GameObject> objectsDisableContainers;
    [SerializeField] GameObject sphereObjectsActivateContainer;
    [SerializeField] List<Renderer> majorObjectsToChange;
    [SerializeField] RotScript majorObjectsToRotate;
    [SerializeField] GameObject masksContainerToActivate;
    [SerializeField] GameObject textToActivate;
    [SerializeField] RotScript bigCubeToActivate;

    [SerializeField] Material skySwapMaterial;
    [SerializeField] RotSkybox skybox;

    [SerializeField] Material northMaterial;
    [SerializeField] Material eastMaterial;
    [SerializeField] Material southMaterial;
    [SerializeField] Material westMaterial;
    [SerializeField] Material upMaterial;

    bool switchFlipped = false;

    public void FlipSwitch()
    {
        if (switchFlipped == true)
        {
            return;
        }

        else switchFlipped = true;

        foreach(GameObject obj in objectsDisableContainers)
        {
            obj.SetActive(false);
        }

        sphereObjectsActivateContainer.SetActive(true);
        majorObjectsToRotate.LookRotation = new Vector3(0, -25, 0);

        foreach (var render in majorObjectsToChange)
        {
            
            if (render.TryGetComponent<RotScript>(out var rot))
            {
                rot.LookRotation = new Vector3(15, 15, 15);
            }

            render.gameObject.layer = LayerMask.NameToLayer("NorthSide");
            render.sharedMaterial = northMaterial;

            var newObject = Instantiate(render, render.gameObject.transform.position, render.gameObject.transform.rotation, render.transform.parent);
            newObject.gameObject.layer = LayerMask.NameToLayer("EastSide");
            newObject.sharedMaterial = eastMaterial;

            newObject = Instantiate(render, render.gameObject.transform.position, render.gameObject.transform.rotation, render.transform.parent);
            newObject.gameObject.layer = LayerMask.NameToLayer("SouthSide");
            newObject.sharedMaterial = southMaterial;

            newObject = Instantiate(render, render.gameObject.transform.position, render.gameObject.transform.rotation, render.transform.parent);
            newObject.gameObject.layer = LayerMask.NameToLayer("WestSide");
            newObject.sharedMaterial = westMaterial;

            newObject = Instantiate(render, render.gameObject.transform.position, render.gameObject.transform.rotation, render.transform.parent);
            newObject.gameObject.layer = LayerMask.NameToLayer("UpSide");
            newObject.sharedMaterial = upMaterial;
        }

        masksContainerToActivate.SetActive(true);

        skybox.material = skySwapMaterial;
        RenderSettings.skybox = skybox.material;
        skybox.RotateSpeed = 0;
        skybox.RotationAxisChange = Vector3.zero;


        textToActivate.SetActive(true);
        bigCubeToActivate.enabled = true;

        player.StartPoint = newStartPoint;
    }
}
