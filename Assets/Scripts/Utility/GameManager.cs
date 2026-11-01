using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float scrollSpeed;
    public GameObject platform;
    private float lowerScreenBound = 1;
    private float upperScreenBound = 9;
    private float spawnOffset = 20;
    private GameObject player;
    [SerializeField] private TextMeshProUGUI timerText;
    private float time = 0;

    void FixedUpdate()
    {
        time += Time.deltaTime;
        timerText.text = "Score: " + Mathf.FloorToInt(time);
    }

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
