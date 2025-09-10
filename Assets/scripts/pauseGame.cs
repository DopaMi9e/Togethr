using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseGame : MonoBehaviour
{
    private int currentScene;
    private gameMaster gm;
    public GameObject player;
    public GameObject shadow;
    private ProgressBarController progressBarController;

    void Start()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
        gm = GameObject.FindGameObjectWithTag("GM").GetComponent<gameMaster>();
        player = GameObject.FindGameObjectWithTag("Player");
        shadow = GameObject.FindGameObjectWithTag("Shadow");
        progressBarController = FindObjectOfType<ProgressBarController>();
        if (progressBarController != null)
            progressBarController.ShowProgressBars(); // Show only on game level start
    }

    public void pause()
    {
        Time.timeScale = 0;
        if (progressBarController != null)
            progressBarController.HideProgressBars(); // Hide on pause
    }
    public void resume()
    {
        Time.timeScale = 1;
        if (progressBarController != null)
            progressBarController.ShowProgressBars(); // Show again on resume
    }
    public void mainMenu()
    {
        Time.timeScale = 1;
        if (progressBarController != null)
            progressBarController.HideProgressBars(); // Hide on menu
        SceneManager.LoadScene("Menu");
    }
    public void replay()
    {
        Time.timeScale = 1;
        if (progressBarController != null)
            progressBarController.HideProgressBars(); // Hide on replay
        SceneManager.LoadScene(currentScene);
        StartCoroutine(MoveToCheckpointNextFrame());
    }

    private IEnumerator MoveToCheckpointNextFrame()
    {
        yield return null; // Wait for scene reload
        player = GameObject.FindGameObjectWithTag("Player");
        shadow = GameObject.FindGameObjectWithTag("Shadow");
        if (gm != null)
        {
            if (player != null)
                player.transform.position = gm.lastCheckPointPos;
            if (shadow != null)
                shadow.transform.position = gm.lastCheckPointPos;
        }
        if (progressBarController != null)
            progressBarController.ShowProgressBars(); // Show again after replay
    }
}