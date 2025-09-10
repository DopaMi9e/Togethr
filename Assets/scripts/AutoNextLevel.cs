using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoNextLevel : MonoBehaviour
{
    [Tooltip("How many seconds to wait before loading next scene")]
    public float delay = 1f;

    void Start()
    {
        // Load the next scene after a short delay
        Invoke("LoadNextScene", delay);
    }

    void LoadNextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // If we have another scene in Build Settings, load it
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.Log("No more scenes available.");
        }
    }
}
