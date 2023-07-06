using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle : MonoBehaviour
{
    [SerializeField] bool isPlayer2;

    [SerializeField] float speed;
    private float moveDirection;

    private Rigidbody2D rb;

    private void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Movement();
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(0, moveDirection * speed);
    }

    private void Movement()
    {
        if (!isPlayer2) moveDirection = Input.GetAxisRaw("Vertical");
        if (isPlayer2) moveDirection = Input.GetAxisRaw("Vertical1");
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        rb.velocity = Vector2.zero;
    }

    public void Reset()
    {
        transform.position = new Vector2(transform.position.x, 0);
    }
}
