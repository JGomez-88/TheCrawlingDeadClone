using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArachnidPlayerScript : MonoBehaviour
{
    public Rigidbody2D player;
    //public bool isGameActive = false;
    public GameObject gameManager;
    public float force;
    public float velocityLimit;
    void Start()
    {
        //isGameActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            player.AddForce(Vector2.up * force * Time.deltaTime, ForceMode2D.Force); //ForceMode2D.Impulse
            //max upward velocity
            if (player.velocity.y > velocityLimit) // clamp upward speed
                player.velocity = new Vector2(player.velocity.x, velocityLimit);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle")) //change to correct name
        {
            gameManager.GetComponent<ArachnidGameManager>().GameOver();
            //gameManager.GetComponent<ArachnidGameManager>().isGameActive = false;
            //isGameActive = false;
            Debug.Log("obstacle collision");
        }
    }
}
