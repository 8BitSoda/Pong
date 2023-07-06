using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] float speed;

    [SerializeField] TrailRenderer trail;
    [SerializeField] float trailDuration;

    private Rigidbody2D rb;

    private void Start() {
        rb = GetComponent<Rigidbody2D>();
        Launch();
    }

    private void Launch()
    {
        float xDirection = Mathf.Sign(Random.Range(-1f, 1f));
        float yDirection = Mathf.Sign(Random.Range(-1f, 1f));
        rb.velocity = new Vector2(xDirection, yDirection) * speed;
    }

    public void Reset()
    {
        transform.position = Vector2.zero;
        Launch();
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.tag != "Paddle") return;

        StartCoroutine(Trail());
    }

    IEnumerator Trail()
    {
        trail.emitting = true;
        yield return new WaitForSeconds(trailDuration);
        trail.emitting = false;
    }
}
