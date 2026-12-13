using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestingSpawn : MonoBehaviour
{
    public GameObject Bot;
    public GameObject FlyBot;
    public float delay;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        delay += Time.deltaTime;
        if (Input.GetKeyUp(KeyCode.Alpha1) && delay > 3f)
        {

            Instantiate(Bot, new Vector3(-37, 0, 0), Quaternion.identity);
            delay = 0;
        }

        delay += Time.deltaTime;
        if (Input.GetKeyUp(KeyCode.Alpha2) && delay > 5f)
        {

            Instantiate(FlyBot, new Vector3(-37, 10, 0), Quaternion.identity);
            delay = 0;
        }
    }
}

    
