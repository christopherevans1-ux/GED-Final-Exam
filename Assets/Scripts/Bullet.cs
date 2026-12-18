using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    private float timer = 0;

    public IObjectPool<Bullet> Pool { get; set; }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer == 3)
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        Pool.Release(this);
    }
}
