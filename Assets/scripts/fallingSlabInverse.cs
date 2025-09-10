using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fallingSlabInverse : MonoBehaviour
{
    public GameObject player;
    public GameObject slab;
    private Rigidbody2D rigidBody;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.x >= slab.transform.position.x - 2)
        {
            rigidBody = GetComponent<Rigidbody2D>();
            rigidBody.mass = 10000;
            rigidBody.gravityScale = -1;
        }
    }
}
