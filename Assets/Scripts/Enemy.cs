using Chapter.Singleton;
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
    public WaveManager manager;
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
        Move();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "wall")
        {
            speed = -speed;
            gameObject.transform.position -= new Vector3(0, 0.5f, 0);
            Move();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "bullet")
        {
            player.GetComponent<Movement>().enemiesKilled++;
            Destroy(gameObject);
        }
    }

    public void ScaleWithDificulty()
    {
        if(manager.GetComponent<WaveManager>().waveCleared == true)
        {
            speed *= manager.GetComponent<WaveManager>().dificulty;
        }
    }

    public void Move()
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
}
