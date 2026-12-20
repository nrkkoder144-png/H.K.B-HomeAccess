using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyBotMovement : MonoBehaviour
{
    // Start is called before the first frame update


    public Rigidbody2D rb;
    public GameObject player;
    public GameObject Enemy;
    public float movespeed;
    public LayerMask enemyLayer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics2D.Raycast(transform.position, Vector2.right, 5, enemyLayer)  /*xplayer.transform.position.x > transform.position.x*/)
        {
            rb.velocity = Vector2.zero;
        }
        else
        {
            Vector2 newVelocity = new Vector2(-movespeed * -5f, rb.velocity.y);
            rb.velocity = newVelocity;
        }
    }
}
