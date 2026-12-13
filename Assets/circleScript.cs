using UnityEngine;

public class circleScript : MonoBehaviour
{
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






   



}



