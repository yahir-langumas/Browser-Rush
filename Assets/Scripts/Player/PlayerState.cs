using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public bool onGround;
    public bool hasFirstJump;
    public bool hasDoubleJump;
    void Start()
    {
        // Initialize  player states
        onGround = false;
        hasFirstJump = false;
        hasDoubleJump = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            onGround = true;
            hasFirstJump = true;
            hasDoubleJump = true;
        }
    }
}
