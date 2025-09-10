using System.Collections;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
using UnityEngine.UI;



public class playerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpSpeed = 15f;
    private float movement = 0f;
    private float movement1 = 0f;
    private float playerJump = 0f;
    private Rigidbody2D rigidBody;
    private bool IsJump;

    public GameObject shadow;
    private Rigidbody2D shadowRigidBody;
    public Button jumpplay;

    public AudioClip jumpSound;

    // Start is called before the first frame update
    void Start()
    {
        //soundManagerScript.playSound("contiMusic");
        Time.timeScale = 1;
        rigidBody = GetComponent<Rigidbody2D>();
        shadowRigidBody = shadow.GetComponent<Rigidbody2D>();
    }

   
    void Update () {
        movement = CrossPlatformInputManager.GetAxis ("Horizontal");
        movement1 = CrossPlatformInputManager.GetAxis("Horizontal1");
        playerJump = CrossPlatformInputManager.GetAxis("Vertical");

        //Movement of player and shadow
        if (movement > 0f && movement1 > 0f) 
        {
            rigidBody.linearVelocity = new Vector2 (movement * speed, rigidBody.linearVelocity.y);
            shadowRigidBody.linearVelocity = new Vector2(movement1 * speed, shadowRigidBody.linearVelocity.y);
        }
        else if (movement < 0f && movement1 < 0f) 
        {
            rigidBody.linearVelocity = new Vector2 (movement * speed, rigidBody.linearVelocity.y);
            shadowRigidBody.linearVelocity = new Vector2(movement1 * speed, shadowRigidBody.linearVelocity.y);
        } 
        else 
        {
            rigidBody.linearVelocity = new Vector2 (0,rigidBody.linearVelocity.y);
            shadowRigidBody.linearVelocity = new Vector2(0, shadowRigidBody.linearVelocity.y);
        }


        //Jumping of player and shadow
        if (CrossPlatformInputManager.GetButtonDown("Jump") || CrossPlatformInputManager.GetButtonDown("Jump1"))
        {
            IsJump = true;

            if (IsJump && (CrossPlatformInputManager.GetButton("Jump") && CrossPlatformInputManager.GetButton("Jump1")))
            {
                //soundManagerScript.playSound("playerSound");
                playSound(jumpSound);

                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpSpeed);
                shadowRigidBody.linearVelocity = new Vector2(shadowRigidBody.linearVelocity.x, -jumpSpeed);

                StartCoroutine(ResetVariables());
            }
        }
        
    }
   
    IEnumerator ResetVariables()
    {
        yield return new WaitForSeconds(.3f);
        if (IsJump)
        {
            IsJump = false;
            
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, -jumpSpeed);
            shadowRigidBody.linearVelocity = new Vector2(shadowRigidBody.linearVelocity.x, jumpSpeed);

        }
    }

    private void playSound(AudioClip clip)
    {
        AudioSource.PlayClipAtPoint(clip, transform.position, 1);
    }
}
