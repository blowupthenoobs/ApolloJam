using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButtonScript : MonoBehaviour
{
    public static int buttonCount;
    [SerializeField] TMP_Text levelNumber;
    private int heldIndex;
    public static int currentLevel = -1;
    
    void Awake()
    {
        buttonCount++;
        heldIndex = buttonCount;

        levelNumber.text = heldIndex.ToString();
    }

    public void Click()
    {
        buttonCount = 0;
        currentLevel = heldIndex;
        SceneManager.LoadScene("Level" + heldIndex.ToString());
    }
}
