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
    public bool killOnBoundaryCollision;
    private ArachnidGameManager arachnidGame;
    private bool isRespawning;
    private bool isInvulnerable;
    private float respawnTimer;
    public float respawnDelay;
    public float invulnerabilityDelay;
    void Start()
    {
        //isGameActive = true;
        arachnidGame = gameManager.GetComponent<ArachnidGameManager>();
        isRespawning = false;
        isInvulnerable = false;
        respawnTimer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        //Respawn the wasp after enough time has elapsed & make it invulnerable
        if (isRespawning)
        {
            respawnTimer += Time.deltaTime;
            if (respawnTimer >= respawnDelay)
            {
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = true;
                respawnTimer = 0f;
                isInvulnerable = true;
                isRespawning = false;
                //TODO: Respawn Wasp at the center of map (currently respawns on the bottom)
                Debug.Log("Wasp Respawned, Invulnerability Start");
            }
        }
        //Remove invulnerability after enough time has elapsed
        if (isInvulnerable)
        {
            //Awkward blink functionality
            if (arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled)
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = false;
            else
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = true;

            respawnTimer += Time.deltaTime;
            if (respawnTimer >= invulnerabilityDelay)
            {
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = true; //guarantee that the wasp is visible
                respawnTimer = 0f;
                isInvulnerable = false;
                Debug.Log("Wasp Invulnerability Ended");
            }
        }

        if (Input.GetMouseButton(0) && isRespawning == false) //Cannot add force while player is respawning
            {
                player.AddForce(Vector2.up * force * Time.deltaTime, ForceMode2D.Force); //ForceMode2D.Impulse
                                                                                         //max upward velocity
                if (player.velocity.y > velocityLimit) // clamp upward speed
                    player.velocity = new Vector2(player.velocity.x, velocityLimit);
            }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Lose a life on collision. End of game logic is handled by the ArachnidGameManager
        //If invulnerable, wasp ignores the Obstacle collision
        if (collision.gameObject.CompareTag("Obstacle") && isInvulnerable == false)
        {
            Debug.Log("Obstacle Collision");
            arachnidGame.loseLife();
            Debug.Log("Lives Left: " + arachnidGame.lives);

            if (arachnidGame.lives > 0) //If there are any lives remaining, make wasp invisible and set it to respawning
            {
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = false;
                player.velocity = new Vector2(player.velocity.x, 0); //Remove vertical velocity
                isRespawning = true;
                Debug.Log("Respawning Start");
            }

            //gameManager.GetComponent<ArachnidGameManager>().loseLife();
            //gameManager.GetComponent<ArachnidGameManager>().GameOver();
            //gameManager.GetComponent<ArachnidGameManager>().isGameActive = false;
            //isGameActive = false;

        }

        //Lose a life on collision with Boundary, unless that option is set to false
        //If invulnerable, wasp ignores the Boundary collision
        else if (collision.gameObject.CompareTag("Boundary") && isInvulnerable == false)
        {
            Debug.Log("Obstacle Collision");
            arachnidGame.loseLife();
            Debug.Log("Lives Left: " + arachnidGame.lives);

            if (arachnidGame.lives > 0) //If there are any lives remaining, make wasp invisible and set it to respawning
            {
                arachnidGame.wasp.GetComponent<SpriteRenderer>().enabled = false;
                player.velocity = new Vector2(player.velocity.x, 0); //Remove vertical velocity
                isRespawning = true;
                Debug.Log("Respawning Start");
            }
        }

        //Gain points on collision & mark the pickup 
        else if (collision.gameObject.CompareTag("Pickup"))
        {
            arachnidGame.scorePickup(collision.gameObject);
        }
    }
}
