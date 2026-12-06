using System;
using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    // Input action references
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private Camera camera;
    [SerializeField] private ScoreBridge sb;

    // Player state reference
    private PlayerState playerState;

    // Movement variables
    private float moveDirection;
    private float speed = 5;
    private float verticalSpeed = 10;
    private float acceleration = 10;

    // Jump variables
    private Rigidbody playerRb;
    private float jumpForce = 250;

    void Start()
    {
        // Get player rigidbody
        playerRb = GetComponent<Rigidbody>();

        // Get player states
        playerState = GetComponent<PlayerState>();
    }

    void Update()
    {
        // Get move direction from input action reference
        moveDirection = move.action.ReadValue<float>();
    }

    void FixedUpdate()
    {
        // Move player on player input
        playerRb.AddForce(moveDirection * acceleration * Vector3.right, ForceMode.Impulse);

        // Bounding Speed
        if (playerRb.linearVelocity.x > speed)
        {
            playerRb.AddForce(acceleration * Vector3.left, ForceMode.Impulse);
        }
        if (playerRb.linearVelocity.x < -speed)
        {
            playerRb.AddForce(acceleration * Vector3.right, ForceMode.Impulse);
        }
        if (playerRb.linearVelocity.y > verticalSpeed)
        {
            playerRb.AddForce(jumpForce * Vector3.down, ForceMode.Impulse);
        }
    }

    void OnEnable()
    {
        jump.action.started += Jump;
    }

    void OnDisable()
    {
        jump.action.started -= Jump;
    }

    // Jump function / behavior
    void Jump(InputAction.CallbackContext obj)
    {
        if (playerState.hasFirstJump && playerState.hasDoubleJump)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerState.hasFirstJump = false;
        }
        else if(playerState.hasDoubleJump)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerState.hasDoubleJump = false; 
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Kill")
        {
            camera.GetComponent<CinemachineBrain>().enabled = false;
            Destroy(cinemachineCamera);
            Destroy(gameObject);
            sb.PublishScore((int)gameManager.score);
            gameManager.gameOver = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Kill")
        {
            camera.GetComponent<CinemachineBrain>().enabled = false;
            Destroy(cinemachineCamera);
            Destroy(gameObject);
        }
    }
}
