using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileScript : TrippingObstacleScript
{
    private Rigidbody rb;
    private Vector3 oldVelocity;
    [SerializeField] float trippingVelocityThreshold = 2;
    [SerializeField] float forceModifier = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if(rb != null)
            oldVelocity = GetComponent<Rigidbody>().velocity;
    }
    protected override void OnCollisionEnter(Collision collision)
    {
        if(oldVelocity.magnitude < trippingVelocityThreshold)
            base.OnCollisionEnter(collision);

        if(collision.gameObject.GetComponent<PlayerMovementScript>())
            collision.gameObject.GetComponent<Rigidbody>().AddForce(oldVelocity * rb.mass * forceModifier, ForceMode.Impulse);
    }
}
