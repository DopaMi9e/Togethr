using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    private gameMaster gm;
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GM").GetComponent<gameMaster>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playButton()
    {
        SceneManager.LoadScene("level1");
        gm.lastCheckPointPos = new Vector2(-20, 1);
    }

    public void tutorialButton()
    {
        SceneManager.LoadScene("tutorial");
    }

    public void storyButton()
    {
        SceneManager.LoadScene("story");
    }
    public void creditsButton()
    {
        SceneManager.LoadScene("credits");
    }
}
