using UnityEngine;

public class RespawnHere : MonoBehaviour
{
    public Transform player;
    public Transform targetPoint;
    public GameObject gameOverPanel;

    public void Respawn()
    {
        if (player != null && targetPoint != null)
        {
            player.position = targetPoint.position;
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }
}