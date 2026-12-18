using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public GameObject goy;
    bool isGoy;
    // Переход по имени сцены
    public void LoadByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Переход по индексу из списка сборки
    public void LoadByIndex(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    // Следующий уровень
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

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        goy.SetActive(false);
        isGoy = false;
    }
}
