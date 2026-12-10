using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class MoveLeft : MonoBehaviour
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
            transform.Translate(gameManager.scrollSpeed * Vector3.left * Time.deltaTime);
        }
    }
}
