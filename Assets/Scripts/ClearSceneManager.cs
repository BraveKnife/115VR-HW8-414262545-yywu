using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneManager : MonoBehaviour
{
    public string gameSceneName = "GameScene";

    public void RestartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}