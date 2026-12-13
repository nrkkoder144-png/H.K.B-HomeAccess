using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Botmovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject player;
    public GameObject Enemy;
    public float movespeed;
    public LayerMask enemyLayer;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
       // Debug.Log(Physics2D.Raycast(transform.position, Vector2.right, 500, enemyLayer));
        if(Physics2D.Raycast(transform.position, Vector2.right, 5, enemyLayer)  /*xplayer.transform.position.x > transform.position.x*/)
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
//time.timescale = 0; (For future use.

