using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireBallComing : MonoBehaviour
{
    public GameObject player;
    public GameObject ball;
    public static int movespeed = 1;
    public Vector3 useDirection = Vector3.left;

    public GameObject canvas;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.x >= this.transform.position.x - 8)
        {
            transform.Translate(useDirection * movespeed * Time.deltaTime);
        }

        if(player.transform.position.x >= this.transform.position.x - 1.3f)
        {
            Time.timeScale = 0;
            canvas.SetActive(true);
        }
        if (ball.transform.position.x <= 67)
        {
            Destroy(ball);
        }
    }
   
}
