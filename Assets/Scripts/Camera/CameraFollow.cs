using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Reference to player
    [SerializeField] private GameObject player;

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = new Vector3(player.transform.position.x, transform.position.y, transform.position.z);
    }
}
