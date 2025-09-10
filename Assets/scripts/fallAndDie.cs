using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class fallAndDie : MonoBehaviour
{
    public GameObject player;
    public GameObject shadow;
    public GameObject canvas;

    private int currentScene;

    // Start is called before the first frame update
    void Start()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        if(player.transform.position.y <= -0.2f)
        {
            canvas.SetActive(true);
            Time.timeScale = 0;
        }
        if(shadow.transform.position.y >= 0.3f)
        {
            canvas.SetActive(true);
            Time.timeScale = 0;
        }
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.name == "shadow")
        {
            canvas.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
