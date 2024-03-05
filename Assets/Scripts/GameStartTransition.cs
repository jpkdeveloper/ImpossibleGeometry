using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameStartTransition : MonoBehaviour
{

    public Camera StartRenderCamera;
    public Camera MainCamera;
    public List<OutPortal> Portals;
    public FirstPersonController PlayerInput;
    public float Duration = 8f;

    private float timer = 0f;
    private bool timerExpired = false;


    // Start is called before the first frame update
    void Awake()
    {
        StartRenderCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (!timerExpired)
        {
            timer += Time.deltaTime;

            if (timer >= Duration)
            {

                timerExpired = true;
                HandleTimerExpiration();
            }
        }
    }

    private void HandleTimerExpiration()
    {
        MainCamera = Camera.main;
        PlayerInput.EnableControls();

        foreach (var portal in Portals)
        {
            portal.SwapCameraToPlayer();
            portal.outPortalCam.transform.parent = null;
        }

        gameObject.SetActive(false);
    }
}
