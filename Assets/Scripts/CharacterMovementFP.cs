using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class CharacterMovementFP : MonoBehaviour
{
[SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private LayerMask GroundLayers;

    [SerializeField] private Animator animator;
    
    [SerializeField] private TextMeshProUGUI scoreText;
    
    
    private float CameraRotationX = 0f;
    
    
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
        float mouseSensitivity = 500f;
        
        
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        
        CameraRotationX -= mouseY;
        CameraRotationX = Mathf.Clamp(CameraRotationX, -80f, 80f);
        
        Camera.main.transform.localRotation = Quaternion.Euler(CameraRotationX, 0, 0);
        transform.Rotate(new Vector3(0, mouseX, 0));
        
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movementVector = transform.forward * moveZ + transform.right * moveX;

        float speed = movementVector.magnitude;
        animator.SetFloat("Speed", speed);

        controller.Move(movementVector * movementSpeed * Time.deltaTime);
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
