using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player_Script : MonoBehaviour
{

    public Rigidbody2D RB;
    public SpriteRenderer SR;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        float yPosition = transform.position.y;
        float xPosition = transform.position.x;
        float yTravelSpeed = 6;
        float xTravelSpeed = 6;
        float threeLives = 3;


        // Allows the player to move up

        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector2.up * yTravelSpeed * Time.deltaTime);

        }

        // Allows the player to move down


        if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector2.down * yTravelSpeed * Time.deltaTime);

        }



        // Allows the player to move up

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector2.left * xTravelSpeed * Time.deltaTime);

        }

        // Allows the player to move down


        if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector2.right * xTravelSpeed * Time.deltaTime);

        }





    }



    //private void OnCollisionEnter2D(Collision2D other)
    //{
    //    //This checks to see if the thing you bumped into had the Hazard tag
    //    //If it does...
    //    if (other.gameObject.CompareTag("Ob1"))
    //    {
           
    //    }


    //}
}


