using UnityEngine;

public class MoveRight : MonoBehaviour
{
    // Game manager reference
    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!gameManager.gameOver)
        {
            transform.Translate(gameManager.scrollSpeed * Vector3.right * Time.deltaTime);
        }
    }
}
