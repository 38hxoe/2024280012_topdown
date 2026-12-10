using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMove : MonoBehaviour
{
    public string sceneName;
    public bool resetData; // 1. 추가된 줄

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { Go(); }
    }

    public void Go()
    {
        if (resetData) { GameData.Reset(); } // 2. 추가된 줄
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
