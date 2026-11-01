using UnityEngine;

public class CullOnDeathBarrier : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Kill")
        {
            Destroy(gameObject);
        }
    }
}
