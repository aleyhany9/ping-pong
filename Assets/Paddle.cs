using System.IO;
using UnityEngine;


public class Paddle : MonoBehaviour
{
   
    public bool isplayer1;
    public float speed;
    public Rigidbody2D rb;
    public Vector3 startPosition;

    private float movement;

    void Start()
    {
        startPosition = transform.position;
    }

    
    [System.Obsolete]
    void Update()
    {
        if (isplayer1)
        {
            movement = Input.GetAxisRaw("Vertical");
        }
        else
        {
            movement = Input.GetAxisRaw("Vertical2");
        }
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, movement * speed);
    }
    public void Reset()
    {
        rb .linearVelocity = Vector2.zero;
        transform.position = startPosition;

    }
}
