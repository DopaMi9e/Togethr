using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class stopPlayingMusic : MonoBehaviour
{
    public GameObject player;
    GameObject audiogo;
    AudioSource audios;

    private int nextSceneToLoad;


    // Start is called before the first frame update
    void Start()
    {
        nextSceneToLoad = SceneManager.GetActiveScene().buildIndex + 1;
        audiogo = GameObject.FindGameObjectWithTag("music");
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        audios = audiogo.GetComponent<AudioSource>();
        audios.Stop();
        SceneManager.LoadScene(nextSceneToLoad);
    }
}
