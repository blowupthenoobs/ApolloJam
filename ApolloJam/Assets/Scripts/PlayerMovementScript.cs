using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class PlayerMovementScript : MonoBehaviour
{
    [SerializeField] PlayerObject playerID;
    [SerializeField] GameObject Camera;
    private Rigidbody rb;
    private CapsuleCollider hitBox;
    private Vector2 moveInputs;
    [SerializeField] InputActionAsset inputs;
    private InputAction movementInputs;
    private InputAction jumpInput;

    [SerializeField] float moveSpeed;
    [SerializeField] float jumpPower;
    private float originalHeight;

    [Header("Tripping Variables")]
    [SerializeField] float trippingSpeedThreshold;
    [SerializeField] float facePlantHeight;

    [Header("Wall Bang Variables")]
    [SerializeField] float wallBumpSpeedThreshold;
    [SerializeField] float wallBumpDistThreshold;
    [SerializeField] float wallBumpForce;

    [Header("Recovery Variables")]
    [SerializeField] float recoveryThreshold;
    [SerializeField] float recoverySpeed;
    private bool tripping;
    
    private Vector3 oldVelocity;
    private List<GameObject> groundsTouched = new List<GameObject>();
    private bool isJumping;


    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        hitBox = gameObject.GetComponent<CapsuleCollider>();

        movementInputs = inputs.FindAction("Move");
        jumpInput = inputs.FindAction("Jump");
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

            if(jumpInput.IsPressed())
                Jump();
        }
        else if(rb.velocity.magnitude < recoveryThreshold)
        {
            RecoverControl();
        }
        
        oldVelocity = rb.velocity;
    }

    private void Jump()
    {
        var raycastOrigin = transform.position + hitBox.center;
        raycastOrigin.y -= hitBox.height * 0.5f;

        if(groundsTouched.Count > 0 && !isJumping)
        {
            isJumping = true;
            rb.AddForce(Vector3.up * jumpPower * (hitBox.height / originalHeight), ForceMode.Impulse);
        }
    }

    public void HeadBonk(Vector3 bonkDirection)
    {
        if(oldVelocity.magnitude > wallBumpSpeedThreshold)
        {
            StartCoroutine(Camera.GetComponent<PlayerCameraScript>().ConcussHead());
            rb.AddForce(bonkDirection * wallBumpForce * oldVelocity.magnitude, ForceMode.Impulse);
            oldVelocity = rb.velocity;
            Trip(true);
        }
        
    }

    public void Trip(bool ignoreThreshold = false)
    {
        if(oldVelocity.magnitude > trippingSpeedThreshold || ignoreThreshold)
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
            if(Physics.Raycast(Camera.transform.position, transform.forward, out hit, wallBumpDistThreshold))
            {
                HeadBonk(collision.GetContact(0).normal);
            }
        }
        else
        {
            groundsTouched.Add(collision.gameObject);
            isJumping = false;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if(groundsTouched.Contains(collision.gameObject))
            groundsTouched.RemoveAt(groundsTouched.IndexOf(collision.gameObject));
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
