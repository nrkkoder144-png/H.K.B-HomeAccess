using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float movespeed;
    public float maxVelocity = 1000f;
    float horizontal;



    public float jumpForce;
    private RaycastHit2D hit;
    private bool jumping;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        jumping = false;
    }
   void FixedUpdate()
    {
        

        rb.velocity = Vector2.right * horizontal * movespeed;

        Jump();

       // rb.velocity = Vector2.ClampMagnitude(rb.velocity, maxVelocity);

        if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        {
            if (rb.velocity.y == 0)
            {
                Vector2 newVelocity = new Vector2(rb.velocity.y, rb.velocity.y * 0.4f);
                rb.velocity = newVelocity;
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");


    }
    private void Jump()
    {
        hit = Physics2D.CircleCast(rb.position, 0.25f, Vector2.down, 5f);

        if (hit.collider != null && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("hehe");
            Vector3 velocity = rb.velocity;
            velocity.y = jumpForce;
            rb.velocity = velocity;
            jumping = true;
            Invoke("ResetJumping", 0.5f);
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);

        }
        if (jumping && Input.GetKey(KeyCode.Space))
        {
            Vector3 velocity = rb.velocity;
            velocity.y = jumpForce;
            rb.velocity = velocity;
        }

    }
    private void ResetJumping()
    {
        jumping = false;
    }


}
    

    


