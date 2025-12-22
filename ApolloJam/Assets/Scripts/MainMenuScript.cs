using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] GameObject levelContainer;
    [SerializeField] GameObject levelPrefab;
    [SerializeField] int levelCount;
    void Start()
    {
        for(int i = 1; i <= levelCount; i++)
        {
            var newLevel = Instantiate(levelPrefab, transform.position, Quaternion.identity);
            newLevel.transform.SetParent(levelContainer.transform);
        }
    }
}
