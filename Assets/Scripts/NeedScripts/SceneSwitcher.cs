using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public GameObject goy;
    //public GameObject goyWin;
    bool isGoy;
    //bool isWin;
    public void LoadByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadByIndex(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    public void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isGoy)
            {
                Time.timeScale = 0f;
                goy.SetActive(true);
                isGoy = true;
            } else
            {
                Time.timeScale = 1f;
                goy.SetActive(false);
                isGoy = false;
            }
        }
    }

    public void Win()
    {
        
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        goy.SetActive(false);
        isGoy = false;
    }

    
}
