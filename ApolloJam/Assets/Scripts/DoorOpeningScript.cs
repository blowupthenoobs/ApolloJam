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
        GameManagerScript.Instance.OpenEndScreen();
        Time.timeScale = 0;
    }
}
