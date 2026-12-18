using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject player;
    public bool enemyDead = false;
    public float speed = 1f;
    public Rigidbody2D rb;
    public BoxCollider2D bc;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        bc.GetComponent<BoxCollider2D>();
        rb.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyDead == false)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
            if (rb.velocity.magnitude > speed)
            {
                rb.velocity = rb.velocity.normalized * speed;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "wall")
        {
            speed *= -1;
            gameObject.transform.position -= new Vector3(0, 0.5f, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "bullet")
        {
            Destroy(gameObject);
        }
    }
}
