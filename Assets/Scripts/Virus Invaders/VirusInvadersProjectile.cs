using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirusInvadersProjectile : MonoBehaviour
{

    [SerializeField]
    private float speed;

    void Update()
    {
        if (transform.position.y > 7 || transform.position.y <= -7 || transform.position.x > 13 || transform.position.x <= -13)
            Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Defender" || collision.tag == "Big Defender")
            Destroy(this.gameObject);
    }
}
