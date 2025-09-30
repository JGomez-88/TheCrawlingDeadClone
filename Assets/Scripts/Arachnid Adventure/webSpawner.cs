using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class webSpawner : MonoBehaviour
{
    public GameObject[] webTemplates;
    public GameObject cocoon;
    public GameObject spider;
    public float offset;
    private float timer = 0;
    void Start()
    {
        spawnWeb();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < 5)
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

        int randomIndex = Random.Range(0, webTemplates.Length); //Get a random web template
        int randomRotation = Random.Range(0, 2) * 180; //Flips the template upside down half the time

        Instantiate(webTemplates[randomIndex], new Vector3(transform.position.x, transform.position.y, 0), Quaternion.Euler(randomRotation, 0, 0));
        //Instantiate(webTemplates, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);

        //Spawn cocoons and spiders
        
    }
}
