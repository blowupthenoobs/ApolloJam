using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    [SerializeField] PlayerObject playerID;
    [SerializeField] GameObject Camera;
    private Rigidbody rb;
    private CapsuleCollider hitBox;
    private Vector2 moveInputs;
    [SerializeField] InputActionAsset inputs;
    private InputAction movementInputs;

    [SerializeField] float moveSpeed;
    private float originalHeight;
    [Header("Tripping Variables")]
    [SerializeField] float trippingSpeedThreshold;
    [SerializeField] float facePlantHeight;
    [SerializeField] float wallBumpThreshold;

    [Header("Recovery Variables")]
    [SerializeField] float recoveryThreshold;
    [SerializeField] float recoverySpeed;
    private bool tripping;
    
    private Vector3 oldVelocity;


    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        hitBox = gameObject.GetComponent<CapsuleCollider>();

        movementInputs = inputs.FindAction("Move");
        originalHeight = hitBox.height;
    }

    // Update is called once per frame
    void Update()
    {
        var rot = transform.rotation.eulerAngles;
        rot.y = playerID.yRotation;
        transform.rotation = Quaternion.Euler(rot);

        moveInputs = movementInputs.ReadValue<Vector2>();

        var moveDirection = new Vector3();
        moveDirection.x = moveInputs.x * Mathf.Sin((playerID.yRotation + 90) * Mathf.Deg2Rad) + moveInputs.y * Mathf.Sin(playerID.yRotation * Mathf.Deg2Rad);
        moveDirection.z = moveInputs.x * Mathf.Cos((playerID.yRotation + 90) * Mathf.Deg2Rad) + moveInputs.y * Mathf.Cos(playerID.yRotation * Mathf.Deg2Rad);

        moveDirection.Normalize();

        if(!tripping)
        {
            rb.AddForce(moveDirection * moveSpeed, ForceMode.Acceleration);

            if(hitBox.height != originalHeight)
            {
                hitBox.height = Mathf.MoveTowards(hitBox.height, originalHeight, recoverySpeed * Time.deltaTime);

                var hitHeight = hitBox.center;
                hitHeight.y = (originalHeight - hitBox.height) / 2;
                hitBox.center = hitHeight;
            }    
        }
        else if(rb.velocity.magnitude < recoveryThreshold)
        {
            RecoverControl();
        }
        
        oldVelocity = rb.velocity;
    }

    public void HeadBonk()
    {
        
    }

    public void Trip()
    {
        if(oldVelocity.magnitude > trippingSpeedThreshold)
        {
            hitBox.height = facePlantHeight;

            var hitHeight = hitBox.center;
            hitHeight.y = (originalHeight - facePlantHeight) / 2;
            hitBox.center = hitHeight;

            tripping =  true;
            rb.velocity = oldVelocity;
        }
        
    }

    public void RecoverControl()
    {
        tripping = false;
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.GetContact(0).normal.y < .2)
        {
            RaycastHit hit;
            if(Physics.Raycast(Camera.transform.position, transform.forward, out hit, wallBumpThreshold))
            {
                Debug.Log("Hit your head");
            }
        }
    }

    public void OnEnable()
    {
        inputs.FindActionMap("SpeedRunner").Enable();
    }

    public void DisableInputSystem()
    {
        inputs.FindActionMap("SpeedRunner").Disable();
    }
}
