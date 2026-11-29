using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemymovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject player;
    public float movespeed;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(transform.position, player.transform.position) < 6f  /*xplayer.transform.position.x > transform.position.x*/)
        {
            rb.velocity = Vector2.zero;
        }
        else
        {
            Vector2 newVelocity = new Vector2(-movespeed * 5f, rb.velocity.y);
            rb.velocity = newVelocity;
        }
    }
}
//time.timescale = 0; (For future use.

