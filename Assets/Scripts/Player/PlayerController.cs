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
    [SerializeField] private Camera playerCamera;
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
        Vector3 currentSpeed = playerRb.linearVelocity;
        if (playerState.hasFirstJump && playerState.hasDoubleJump)
        {
            if (currentSpeed.y < 0)
            {
                playerRb.linearVelocity = new Vector3(currentSpeed.x, 0, currentSpeed.z);
            }
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerState.hasFirstJump = false;
        }
        else if(playerState.hasDoubleJump)
        {
            if (currentSpeed.y < 0)
            {
                playerRb.linearVelocity = new Vector3(currentSpeed.x, 0, currentSpeed.z);
            }
            playerRb.linearVelocity = new Vector3(currentSpeed.x, 0, currentSpeed.z);
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            playerState.hasDoubleJump = false; 
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Kill")
        {
            playerCamera.GetComponent<CinemachineBrain>().enabled = false;
            Destroy(cinemachineCamera);
            sb.PublishScore((int)gameManager.score);
            gameManager.gameOver = true;
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Kill")
        {
            playerCamera.GetComponent<CinemachineBrain>().enabled = false;
            Destroy(cinemachineCamera);
            Destroy(gameObject);
        }else if(other.tag == "Coin")
        {
            gameManager.additiveScore += 100;
            Destroy(other.gameObject);
        }
    }
}
