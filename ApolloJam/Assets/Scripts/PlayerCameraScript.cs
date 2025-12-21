using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraScript : MonoBehaviour
{
    [SerializeField] PlayerObject playerID;


    
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        var mouseMovement = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        var rot = transform.rotation.eulerAngles;

        rot.x -= mouseMovement.y;
        rot.y += mouseMovement.x;

        if(rot.y < 0)
            rot.y += 360;
        
        // transform.rotation = Quaternion.Euler(rot);
        // playerID.yRotation = rot.y;


        playerID.yRotation = rot.y;

        rot.y = 0;
        transform.localRotation = Quaternion.Euler(rot);
    }
}
