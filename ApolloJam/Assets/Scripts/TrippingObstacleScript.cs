using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrippingObstacleScript : MonoBehaviour
{
    protected virtual void OnCollisionEnter(Collision collision)
    {
        if(Mathf.Abs(collision.GetContact(0).normal.y) < .4)
            collision.gameObject.SendMessage("Trip", false, SendMessageOptions.DontRequireReceiver);
    }
}
