using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class shadowMovement : MonoBehaviour
{
    Rigidbody2D rb;

    public float speed = 2f;
    public float jumpSpeed = 8f;
    private float movement = 0f;
    private Rigidbody2D rigidBody;
    private bool IsJump;

    // Start is called before the first frame update
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        rigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        transform.Translate(CrossPlatformInputManager.GetAxis("Horizontal1") * 10f * Time.deltaTime, 0f, 0f);

    }

    void Update()
    {
        movement = CrossPlatformInputManager.GetAxis("Horizontal1");
        if (movement > 0f)
        {
            rigidBody.linearVelocity = new Vector2(movement * speed, rigidBody.linearVelocity.y);
        }
        else if (movement < 0f)
        {
            rigidBody.linearVelocity = new Vector2(movement * speed, rigidBody.linearVelocity.y);
        }
        else
        {
            rigidBody.linearVelocity = new Vector2(0, rigidBody.linearVelocity.y);
        }

        if (CrossPlatformInputManager.GetButtonDown("Jump") && !IsJump)
        {
            IsJump = true;
            //Debug.Log("isjump :: " + IsJump);
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpSpeed);

            StartCoroutine(ResetVariables());
        }


        if (CrossPlatformInputManager.GetButtonUp("Jump"))
        {
            //IsJump = false;
            //Debug.Log("isjump up:: " + IsJump);
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 15);

            //StartCoroutine(ResetVariables());
        }
        /*
        if (IsJump)
        {
            rigidBody.velocity = new Vector2(rigidBody.velocity.x, jumpSpeed);

        }
        */
    }

    IEnumerator ResetVariables()
    {
        yield return new WaitForSeconds(.4f);
        if (IsJump)
        {
            IsJump = false;
        }
    }

}
