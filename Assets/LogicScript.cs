using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerscore;
    public Text scoreText;
    public GameObject GameOverScreen;
    public GameObject StartScreen;
    public bool gameStarted = false;

    public void startGame()
    {
        StartScreen.SetActive(false);
        gameStarted = true;

        FindFirstObjectByType<BirdScript>().myRigidbody.simulated = true;
    }

    [ContextMenu("Increase score")]
    public void addScore(int scoreToAdd)
    {
        playerscore += scoreToAdd;
        scoreText.text = playerscore.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        GameOverScreen.SetActive(true);
    }


}
