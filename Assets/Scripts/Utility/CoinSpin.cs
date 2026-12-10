using UnityEngine;

public class CoinSpin : MonoBehaviour
{
    private float rotationSpeed = 10f;

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(Vector3.forward * rotationSpeed);
    }
}
