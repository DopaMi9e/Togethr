//Level2
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class spikeCollision : MonoBehaviour
{
    public GameObject player;
    public GameObject shadow;

    
    public GameObject canvas;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        canvas.SetActive(true);
        Time.timeScale = 0;
    }
}
