using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    // Input action references
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;

    // Player state reference
    private PlayerState playerState;

    // Movement variables
    [SerializeField] private float moveDirection;
    private float speed = 5;

    // Jump variables
    private Rigidbody playerRb;
    private float jumpForce = 250;

    void Update()
    {
        // Get move direction from input action reference
        moveDirection = move.action.ReadValue<float>();

        // Get player rigidbody
        playerRb = GetComponent<Rigidbody>();

        // Get player states
        playerState = GetComponent<PlayerState>();
    }

    void FixedUpdate()
    {
        // Move player on player input
        transform.Translate(moveDirection * speed * Time.deltaTime * Vector2.right);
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
}
