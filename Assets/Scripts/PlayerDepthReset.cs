using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDepthReset : MonoBehaviour
{
    public GameObject StartPoint;
    public GameObject Player;

    // Update is called once per frame
    void LateUpdate()
    {
        if(Player.transform.position.y < -25)
        {
            Player.transform.SetPositionAndRotation(StartPoint.transform.position, StartPoint.transform.rotation);
        }
    }
}
