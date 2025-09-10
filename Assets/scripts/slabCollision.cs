using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class slabCollision : MonoBehaviour
{
    public GameObject player;
    public GameObject shadow;

    private Rigidbody2D rigidBody;
    private Rigidbody2D shadowRigidBody;
    public GameObject canvas;

    private int currentScene;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = player.GetComponent<Rigidbody2D>();
        shadowRigidBody = shadow.GetComponent<Rigidbody2D>();
        currentScene = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.name == "player")
        {
            canvas.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
