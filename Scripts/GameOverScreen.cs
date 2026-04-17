using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private GameObject player;
    public GameObject gameOverPanel;
    private iLives iLives;
    private bool CanRespawn = true;
    // Start is called before the first frame update
    public void Setup(int lives)
    {
        gameOverPanel.SetActive(true);
        if (lives <= 0)
        {
            CanRespawn = false;
        }

    }

    public void RespawnButton()
    {
        iLives = player.GetComponent<iLives>();
        if (CanRespawn)
        {
            iLives.Respawn();
            gameOverPanel.SetActive(false);
        }
    }

    public void RestartButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
