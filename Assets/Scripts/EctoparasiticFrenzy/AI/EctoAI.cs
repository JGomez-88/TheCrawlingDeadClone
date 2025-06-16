using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoAI : MonoBehaviour
{
    public Rigidbody2D rb;

    public EctoPlayer player;
    public int facingDir { get; private set; } = 1;
    public bool facingRight { get; private set; } = true;

    public Animator anim;
    protected virtual void Start()
    {
        player = EctoGameManager.instance.player;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (transform.position.x > 10)
        {
            Flip();
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (transform.position.x < -17f || transform.position.x > 17f)
        {
            EctoGameManager.instance.currentEnemyCount--;
            Destroy(this.gameObject);

        }
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.velocity = new Vector2(facingDir * xVelocity, yVelocity);
    }
    protected void FlipController(float x)
    {
        if ((x > 0 && !facingRight) || (x < 0 && facingRight))
        {
            Flip();
        }
    }
    protected void Flip()
    {
        facingDir *= -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
}
