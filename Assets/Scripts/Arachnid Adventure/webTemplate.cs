using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class webTemplate : MonoBehaviour
{
    public GameObject[] cocoons;
    public GameObject spider;
    public int spiderSpawnPercentage;

    // Start is called before the first frame update
    void Start()
    {
        //Spawn a cocoon at random
        int randomCocoon = Random.Range(0, cocoons.Length);
        cocoons[randomCocoon].SetActive(true);
        Debug.Log("Cocoon#" + randomCocoon + " spawned.");

        //Randomly spawn the spider
        int randomSpider = Random.Range(0, 100);
        if (randomSpider < spiderSpawnPercentage)
        {
            spider.SetActive(true);
            Debug.Log("Spider Spawned!");
        }   
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
