using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;
    [SerializeField] GameObject EndScreenContainer;
    public bool freezeGame;

    void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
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

    public void OpenEndScreen()
    {
        freezeGame = true;
        EndScreenContainer.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }


}
