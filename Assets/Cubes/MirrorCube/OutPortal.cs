
using UnityEngine;

public class OutPortal : MonoBehaviour
{

    public Camera outPortalCam;

    [SerializeField]
    Transform inPortal;

    [SerializeField] Camera playerCamera;

    [SerializeField]
    RenderTexture renderTexture;

    public bool ChangedToPlayer = false;

    private void Start()
    {
        renderTexture.height = Screen.height;
        renderTexture.width = Screen.width;
    }

    public void SwapCameraToPlayer()
    {
        ChangedToPlayer = true;
    }

    void LateUpdate()
    {
        if(!ChangedToPlayer)
        {
            return;
        }

        var matrix = transform.localToWorldMatrix * inPortal.transform.worldToLocalMatrix * playerCamera.transform.localToWorldMatrix;
        outPortalCam.transform.SetPositionAndRotation(matrix.GetColumn(3), matrix.rotation);
    }
}
