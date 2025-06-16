using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirusInvadersEgg : MonoBehaviour
{
    private AudioSource sfx;

    public bool movedToPosition = false;

    public float Health { get; set; } = 100;

    private Vector3 pos = new Vector2(0.03f, 0.01f);

    private SpriteRenderer currentSprite;

    [SerializeField]
    private Sprite[] eggCracks;
    // Start is called before the first frame update
    void OnEnable()
    {
        currentSprite = GetComponent<SpriteRenderer>();
        currentSprite.sprite = eggCracks[9];
        sfx = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Health <= 0)
        {
            Health = 0;
        }
        //EggCracks();

        if (!movedToPosition)
        {
            transform.position = Vector2.MoveTowards(transform.position, pos, 2 * Time.deltaTime);
            if (transform.position == pos)
                movedToPosition = true;
        }

    }

    private void EggCracks()
    {
        int eggCrackIndex = ((int)Health / 10) - 1;
        if (Health > 100)
        {
            currentSprite.sprite = eggCracks[9];
        }
        else if (eggCrackIndex < 0)
        {
            currentSprite.sprite = eggCracks[0];
        }
        else
            currentSprite.sprite = eggCracks[eggCrackIndex];
    }

    private void DecreaseHealth(int val)
    {
        Health -= val;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Defender")
        {
            DecreaseHealth(10);
            EggCracks();
            sfx.Play();
        }

        if (collision.tag == "Big Defender")
        {
            DecreaseHealth(40);
            EggCracks();
            sfx.Play();
        }
            
    }


}
