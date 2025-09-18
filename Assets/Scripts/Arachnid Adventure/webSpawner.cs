using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class webSpawner : MonoBehaviour
{
    public GameObject web;
    public float offset;
    private float timer = 0;
    void Start()
    {
        spawnWeb();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < 2)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnWeb();
            timer = 0;
        }
    }
    
    void spawnWeb()
    {
        float lowestPoint = transform.position.y - offset;
        float highestPoint = transform.position.y + offset;

        Instantiate(web, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
