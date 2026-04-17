using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    // Start is called before the first frame update
    public void Setup()
    {


    }

    public void LoadLevel1()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");
    }
    public void LoadLevel2()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level2");
    }
    public void LoadLevel3()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level3");
    }
    public void LoadLevel4()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level4");
    }
    public void LoadLevel5()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level5");
    }
    public void LoadLevel6()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level6");
    }
    public void LoadLevel7()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level7");
    }
    public void LoadLevel8()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level8");
    }
    public void LoadLevel9()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level9");
    }
    public void LoadLevel10()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level10");
    }
    public void Back()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
