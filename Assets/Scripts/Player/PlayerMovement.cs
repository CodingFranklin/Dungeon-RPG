using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private RogueHAnimator rogueHAnimator;
    private TrailRenderer trailRenderer;
    private Animator animator;

    public float speed = 5f;
    public float rotationSpeed = 720f;

    public float horizontalInput;
    public float verticalInput;
    public Vector3 moveDirection;

    public float dodgeForce = 8f;
    public float dodgeCooldown = 2f;
    public float dodgeTime = 0.3f;
    private bool isDodging = false;
    private bool canDodge = true;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rogueHAnimator = GameObject.Find("RogueHooded").GetComponent<RogueHAnimator>();
        trailRenderer = GameObject.Find("RogueHooded").GetComponent<TrailRenderer>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        
        trailRenderer.emitting = false;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector3(horizontalInput, 0, verticalInput).normalized;
    }
    
    public void Move()
    {
        if (isDodging || animator.GetBool("isAiming")) return;
            
        rb.velocity = new Vector3(moveDirection.x * speed, rb.velocity.y, moveDirection.z * speed);
        
        // Rotation
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }
    
    public void Dodge()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canDodge && !isDodging)
        {
            StartCoroutine(PerformDodge());
        }
    }
    
    private IEnumerator PerformDodge()
    {
        canDodge = false;
        isDodging = true;
        rogueHAnimator.Dodge();
        trailRenderer.emitting = true;

        Vector3 dodgeDir = moveDirection != Vector3.zero ? moveDirection : transform.forward;

        float elapsed = 0f;
        while (elapsed < dodgeTime)
        {
            rb.velocity = dodgeDir * dodgeForce;
            elapsed += Time.deltaTime;
            yield return null;
        }

        isDodging = false;
        rb.velocity = Vector3.zero;
        trailRenderer.emitting = false;

        yield return new WaitForSeconds(dodgeCooldown);
        canDodge = true;
    }

}
