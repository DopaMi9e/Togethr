//Level 2
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerDownCube : MonoBehaviour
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

        //decrease height
        player.transform.localScale = new Vector3(1, 1, 1);
        shadow.transform.localScale = new Vector3(1, 1, 1);

        //increase Jump
        pM.jumpSpeed = 15f;
    }
}
