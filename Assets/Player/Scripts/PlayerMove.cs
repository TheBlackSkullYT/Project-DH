using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 8f;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private float moveImput;
    private bool jumpPressed;
    // Update is called once per frame
    void Update()
    {
       moveImput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            jumpPressed = true;
        }
    }
    float x;
    float y;
    
    private void FixedUpdate()
    {
        x = moveImput * speed;
        y = rb.velocity.y;
        if (jumpPressed) 
        {
            y = jumpForce;
            jumpPressed = false;
        }
        rb.velocity = new Vector2(x, y);
    }
}
