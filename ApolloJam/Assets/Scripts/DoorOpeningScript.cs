using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpeningScript : MonoBehaviour
{
    void Awake()
    {
        Time.timeScale = 1;
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<PlayerMovementScript>() is PlayerMovementScript player)
        {
            collision.gameObject.transform.position = collision.GetContact(0).point - (collision.GetContact(0).normal * 2);
            GameManagerScript.Instance.OpenEndScreen();
        }
    }
}
