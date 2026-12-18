using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Movement : MonoBehaviour
{
    public GameObject player;
    public float speed;
    public bool isDead = false;
    public Rigidbody2D rb;
    public GameObject bullet;
    public int shootVeloc = 20;
    public int enemiesKilled = 0;
    public int playerScore = 0;
    public float respawmTimer = 0;

    public int maxPoolSize = 20;
    public int stackDefaultCapacity = 20;
    //Object pooling is grabbed from GED Final Project
    public IObjectPool<Bullet> Pool
    {
        get
        {
            if (_pool == null)
                _pool =
                new ObjectPool<Bullet>(
                CreatedPooledItem,
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                true,
                stackDefaultCapacity,
                maxPoolSize);
            return _pool;
        }
    }
    private IObjectPool<Bullet> _pool;

    private Bullet CreatedPooledItem()
    {
        var go = Instantiate(bullet, transform.position, Quaternion.identity);
        Bullet poolBullet = go.GetComponent<Bullet>();
        go.name = "poolBullet";
        poolBullet.Pool = Pool;
        return poolBullet;
    }

    private void OnReturnedToPool(Bullet enemy)
    {
        enemy.gameObject.SetActive(false);
    }
    private void OnTakeFromPool(Bullet enemy)
    {
        enemy.gameObject.SetActive(true);
    }
    private void OnDestroyPoolObject(Bullet enemy)
    {
        Destroy(enemy.gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false) Alive();
        if (isDead == true) Dead();
    }


    public void shoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            //GameObject spawnedBullet = Instantiate(bullet, gameObject.transform.position, transform.rotation);
            var spawnedBullet = Pool.Get();
            spawnedBullet.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.up * shootVeloc, ForceMode2D.Impulse);
        }
    }

    public void Alive()
    {
        shoot();
        if (Input.GetKeyDown(KeyCode.A))
        {
            rb.velocity = new Vector2(-1 * speed, 0);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            rb.velocity = new Vector2(1 * speed, 0);
        }
    }

    public void Dead()
    {
        respawmTimer += Time.deltaTime;

        if(respawmTimer >= 4)
        {
            isDead = false;
        }
    }
}
