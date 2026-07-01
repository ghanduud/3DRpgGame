using System;
using TMPro;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private LayerMask GroundLayers;

    [SerializeField] private Animator animator;
    
    [SerializeField] private TextMeshProUGUI scoreText;
    
    
    private CharacterController controller;
    private Vector3 velocity = Vector3.zero;

    private bool isGrounded = true;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        if(scoreText != null)
            scoreText.text = $"Score: {GameManager.Instance.GetScore()}";
    }
    
    void Update()
    {
        HandleMovement();
        HandleJumpAndGravity();
    }


    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");


        Transform cam = Camera.main.transform;


        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 movementVector = camForward * moveZ + camRight * moveX;

        float speed = movementVector.magnitude;
        animator.SetFloat("Speed", speed);

        controller.Move(movementVector * movementSpeed * Time.deltaTime);

        if (movementVector.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementVector);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
    }


    private void HandleJumpAndGravity()
    {
        Vector3 startPosition = transform.position + Vector3.up * 0.5f;

        isGrounded = Physics.Raycast(startPosition, Vector3.down, 0.7f, GroundLayers);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        Vector3 start = transform.position + Vector3.up * 0.5f;
        Vector3 end = start + Vector3.down * 0.7f;

        Gizmos.color = isGrounded ? Color.green : Color.red;

        Gizmos.DrawLine(start, end);
        Gizmos.DrawSphere(end, 0.03f);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Health"))
        {
            Destroy(other.gameObject);
            gameObject.GetComponent<HealthController>().TakeHealth(30f);
        }
        
        
        if (other.gameObject.CompareTag("Score"))
        {
            Destroy(other.gameObject);
            GameManager.Instance.AddScore();
            
            if(scoreText != null)
                scoreText.text = $"Score: {GameManager.Instance.GetScore()}";
        }
    }
}

