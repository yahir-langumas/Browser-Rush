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
    public GameObject platform;
    private float lowerScreenBound = 1;
    private float upperScreenBound = 9;
    private float spawnOffset = 20;
    private float scoreSpeed = 10;
    public float score = 0;
    private GameObject player;
    public bool gameOver = false;
    [SerializeField] private UIHandler uIHandler;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private GameObject returnMenuButton;
    private float time = 0;

    void FixedUpdate()
    {
        if (!gameOver)
        {
            time += Time.deltaTime;
            score = Mathf.FloorToInt(time) * scoreSpeed;
            timerText.text = "Score: " + score;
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
            yield return new WaitForSeconds(1f);
            float y = Random.Range(lowerScreenBound, upperScreenBound);
            if (player != null)
            {
                Instantiate(platform, new Vector3(player.transform.position.x + spawnOffset, y, 0), platform.transform.rotation);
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
