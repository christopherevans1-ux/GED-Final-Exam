using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public GameObject player;
    public float speed;
    public bool isDead = false;
    public Rigidbody2D rb;
    public GameObject bullet;
    public int shootVeloc = 20;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        shoot();
        if (Input.GetKeyDown(KeyCode.A))
        {
            rb.velocity =new Vector2(-1 * speed,0);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            rb.velocity = new Vector2(1 * speed, 0);
        }
    }


    public void shoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            GameObject spawnedBullet = Instantiate(bullet, gameObject.transform.position, transform.rotation);
            spawnedBullet.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.up * shootVeloc, ForceMode2D.Impulse);
        }
    }
}
