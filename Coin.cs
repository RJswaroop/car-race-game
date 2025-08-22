using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    public Text scoreText; // Reference to the UI Text component for displaying the score
    public Text timeText; // Reference to the UI Text component for displaying the time
    private int score = 0; // Variable to store the score
    public float gameTime = 60f; // Total game time in seconds
    private float currentTime; // Current time left in the game
    private bool isGameOver = false; // Flag to track if the game is over

    void Start()
    {
        currentTime = gameTime; // Initialize the current time to the total game time
        UpdateTime(); // Update the time display
    }

    void Update()
    {
        if (!isGameOver)
        {
            currentTime -= Time.deltaTime; // Decrease the current time
            UpdateTime(); // Update the time display

            if (currentTime <= 0f)
            {
                // If time runs out, end the game
                isGameOver = true;
                currentTime = 0f;
                StartCoroutine(RestartGame(3f)); // Restart the game after a delay of 3 seconds
            }
        }

        // Check if Alt key and R key are pressed simultaneously
        if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame(); // Restart the game if Alt+R keys are pressed
        }
    }

    // Called when this object collides with another object
    void OnCollisionEnter(Collision collision)
    {
        if (!isGameOver && collision.gameObject.CompareTag("Coin")) // Check if the colliding object is a coin
        {
            Destroy(collision.gameObject); // Destroy the coin object
            score += 10; // Increment the score by 10
            UpdateScore(); // Update the score display
        }
    }

    // Update the score display on the UI Text component
    void UpdateScore()
    {
        scoreText.text = "Score: " + score; // Update the score text
    }

    // Update the time display on the UI Text component
    void UpdateTime()
    {
        timeText.text = "Time: " + Mathf.Round(currentTime); // Update the time text, rounding to the nearest integer
    }

    // Restart the game after a delay (optional)
    IEnumerator RestartGame(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene
    }

    // Restart the game immediately
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene
    }
}