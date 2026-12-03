using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public string firstLevel = "Level1";

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(firstLevel);
    }
}