using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class circleScript : MonoBehaviour
{

    public GameObject circleObject;

    public GameObject winUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float speed = 5;
    public Vector2 startPos;

    public Rigidbody2D RB;

    public SpriteRenderer SR;

    //public float speed;

    //public float startingSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        RB = GetComponent<Rigidbody2D>();
        launch();


    }

    void Update()
    {
        
        
    }

    // Update is called once per frame

    //takes the value that is genereated and times that by a predetermined speed value.
    public void launch()
    {
        int x = Random.Range(0, 2);
        int y = Random.Range(0, 2);

        if (x == 0)
        {
            x = -1;
        }

        if (y == 0)
        {
            y = -1;
        }

        RB.linearVelocity = new Vector2(x * speed, y * speed);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Hero"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "Hero")
        {
            Time.timeScale = 0;
            winUI.SetActive(true);
        }

    }

   





}

    



