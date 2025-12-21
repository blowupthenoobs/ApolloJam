using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrippingObstacleScript : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(Mathf.Abs(collision.GetContact(0).normal.y) < .2)
            collision.gameObject.SendMessage("Trip", false, SendMessageOptions.DontRequireReceiver);
        
        Debug.Log(collision.GetContact(0).normal);
    }
}
