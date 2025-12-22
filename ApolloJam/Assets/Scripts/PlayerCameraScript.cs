using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraScript : MonoBehaviour
{
    [SerializeField] PlayerObject playerID;
    
    private bool concussing;
    [SerializeField] float timeToConcuss;

    
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        var mouseMovement = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        var rot = transform.rotation.eulerAngles;


        if(!concussing && !GameManagerScript.Instance.freezeGame)
        {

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

    public IEnumerator ConcussHead()
    {
        concussing = true;
        var rot = transform.rotation.eulerAngles;
        var rotSpeed = (rot.x + 90) / timeToConcuss;
        
        while(((transform.rotation.eulerAngles.x + 90) % 360) > 2)
        {
            rot.x = Mathf.MoveTowards(rot.x, -90, rotSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(rot);
            yield return null;
        }

        concussing = false;
    }
}
