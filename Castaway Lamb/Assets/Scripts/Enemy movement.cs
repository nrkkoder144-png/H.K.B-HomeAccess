using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using static UnityEngine.UI.Image;

public class Enemymovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject player;
    public GameObject Bot;
    public float movespeed;
    public LayerMask layerMask;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        Bot = GameObject.FindGameObjectWithTag("Bot");

    }

    // Update is called once per frame
    void Update()
    {



       
        if (Vector3.Distance(transform.position, player.transform.position) < 7f  /*xPlayer.transform.position.x > transform.position.x*/)
        {
            rb.velocity = Vector2.zero;
        }
        else
        {
            Vector2 newVelocity = new Vector2(-movespeed * 7f, rb.velocity.y);
            rb.velocity = newVelocity;
        }

        if (Physics2D.Raycast(transform.position, Vector3.left, 7f,layerMask))
        {
      
            rb.velocity = Vector2.zero;
        }
        /*
        if (Vector3.Distance(transform.position, Bot.transform.position) < 7f  /*xPlayer.transform.position.x > transform.position.x)
        {
            rb.velocity = Vector2.zero;
        }
        */
    }
}
//time.timescale = 0; (For future use.

