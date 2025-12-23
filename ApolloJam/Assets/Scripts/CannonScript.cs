using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonScript : TrippingObstacleScript
{
    [SerializeField] float shootInterval;
    private float currentCooldown;
    [SerializeField] GameObject[] ammunition;
    [SerializeField] GameObject ShootingPoint;
    [SerializeField] GameObject AngleCalculator;
    private Vector3 ForceDirection;
    [SerializeField] Vector2 firingForceRange;

    void Awake()
    {
        ForceDirection = (ShootingPoint.transform.position - AngleCalculator.transform.position).normalized;
    }

    void Update()
    {
        currentCooldown += Time.deltaTime;

        if(currentCooldown > shootInterval)
        {
            currentCooldown = 0;
            var projectile = Instantiate(ammunition[Random.Range(0, ammunition.Length)], ShootingPoint.transform.position, Quaternion.Euler(Random.Range(-180, 180), Random.Range(-180, 180), Random.Range(-180, 180)));
            projectile.GetComponent<Rigidbody>().AddForce(ForceDirection * Random.Range(firingForceRange.x, firingForceRange.y), ForceMode.Impulse);
        }
    }
}
