using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerUpCube : MonoBehaviour
{
    public GameObject player;
    public GameObject shadow;

    private Rigidbody2D rigidBody;
    private Rigidbody2D shadowRigidBody;

    public playerMovement pM;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = player.GetComponent<Rigidbody2D>();
        shadowRigidBody = shadow.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //destroy power
        Destroy(gameObject);

        //increase height
        player.transform.localScale = new Vector3(1, 2, 2);
        shadow.transform.localScale = new Vector3(1, 2, 2);

        //increase Jump
        pM.jumpSpeed = 30f;
    }
}
