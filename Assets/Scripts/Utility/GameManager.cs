using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public float scrollSpeed;
    public GameObject[] platform;
    private float lowerScreenBound = 1;
    private float upperScreenBound = 7.5f;
    private float spawnMin = 5;
    private float spawnMax = 15;
    private float scoreSpeed = 0.25f;
    public float score = 0;
    public float additiveScore = 0;
    private GameObject player;
    public bool gameOver = false;
    [SerializeField] private UIHandler uIHandler;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private GameObject returnMenuButton;
    [SerializeField] private GameObject currPlatform;
    private float time = 0;

    void FixedUpdate()
    {
        if (!gameOver)
        {
            time += Time.deltaTime;
            score += Mathf.FloorToInt(time) * scoreSpeed;
            timerText.text = "Score: " + Mathf.FloorToInt(score + additiveScore);
        }
        else
        {
            finalScoreText.text = timerText.text;
            uIHandler.DisableText(timerText);
            gameOverText.enabled = true;
            finalScoreText.enabled = true;
            restartButton.SetActive(true);
            returnMenuButton.SetActive(true);
        }
    }

    void Start()
    {
        player = GameObject.Find("Player");
        StartCoroutine(SpawnPlatforms());
    }

    IEnumerator SpawnPlatforms()
    {
        if (!gameOver)
        {
            int randomIndex = Random.Range(0, platform.Length);
            float platformSpawnTime = Random.Range(0.5f, 2f);
            float spawnOffset = Random.Range(spawnMin, spawnMax);
            yield return new WaitForSeconds(platformSpawnTime);
            float y = Random.Range(lowerScreenBound, upperScreenBound);
            if (player != null)
            {
                currPlatform = Instantiate(platform[randomIndex], new Vector3(currPlatform.transform.position.x + spawnOffset, y, 0), platform[randomIndex].transform.rotation);
                StartCoroutine(SpawnPlatforms());
            }
        }
        
    }

    public void Restart()
    {
        SceneManager.LoadScene("BrowserRush");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
