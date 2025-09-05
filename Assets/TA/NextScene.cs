using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Chuyển sang màn tiếp theo
        SceneManager.LoadSceneAsync(currentSceneIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
