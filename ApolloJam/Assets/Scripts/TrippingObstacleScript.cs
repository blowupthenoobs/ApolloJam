using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrippingObstacleScript : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        collision.gameObject.SendMessage("Trip", SendMessageOptions.DontRequireReceiver);
    }
}
