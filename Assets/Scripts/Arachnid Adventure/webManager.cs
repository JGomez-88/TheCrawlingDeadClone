using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class webManager : MonoBehaviour
{
    public float speed;
    void Start()
    {
        
    }

    void Update()
    {
        transform.position += (Vector3.left * speed) * Time.deltaTime;

        if (transform.position.x <= -40) {
            //Debug.Log("web destroyed");
            Destroy(gameObject);
        }
    }
}
