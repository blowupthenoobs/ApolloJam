using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;
    [SerializeField] GameObject EndScreenContainer;
    [SerializeField] TMP_Text timerDisplay;
    [SerializeField] TMP_Text EndScreenDisplay;
    public float gameTimer = 20;
    public bool freezeGame;

    void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        gameTimer -= Time.deltaTime;
        var displayTime = (int)(gameTimer * 100);
        timerDisplay.text = (((float)displayTime) / 100).ToString();

        if(gameTimer <= 0)
            OpenEndScreen("Out of Time");
    }
    public void BackToMainMenu()
    {
        LevelButtonScript.currentLevel = -1;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene("Level" + LevelButtonScript.currentLevel.ToString());
    }

    public void OpenEndScreen(string finalDisplay = "")
    {
        freezeGame = true;
        EndScreenContainer.SetActive(true);
        Cursor.lockState = CursorLockMode.None;

        if(finalDisplay == "")
        {
            var displayTime = (int)(gameTimer * 100);
            finalDisplay = "Time Left: " + (((float)displayTime) / 100).ToString();
        }
        
        EndScreenDisplay.text = finalDisplay;
        timerDisplay.gameObject.SetActive(false);

        Time.timeScale = 0;
    }


}
