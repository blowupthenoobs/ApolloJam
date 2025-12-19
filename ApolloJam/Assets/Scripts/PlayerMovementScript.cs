using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    private RigidBody rb;
    // Start is called before the first frame update
    void Awake()
    {
        rb = gameObject.GetComponent<RigidBody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
