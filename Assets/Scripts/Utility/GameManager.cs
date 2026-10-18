using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float scrollSpeed;
    public GameObject platform;
    private float lowerScreenBound = 1;
    private float upperScreenBound = 9;
    private float spawnOffset = 20;
    private GameObject player;

    void Start()
    {
        player = GameObject.Find("Player");
        StartCoroutine(SpawnPlatforms());
    }

    IEnumerator SpawnPlatforms()
    {
        yield return new WaitForSeconds(1);
        float y = Random.Range(lowerScreenBound, upperScreenBound);
        Instantiate(platform, new Vector3(player.transform.position.x + spawnOffset, y, 0), platform.transform.rotation);
        StartCoroutine(SpawnPlatforms());
    }
}
