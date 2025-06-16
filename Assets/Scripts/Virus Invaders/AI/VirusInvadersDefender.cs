using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirusInvadersDefender : VirusInvadersAI
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "InvaderProjectile" || other.tag == "Invader" || other.tag == "Egg")
        {
            state = State.Die;
            VirusInvadersGameManager.instance.defendersDestroyed++;
            //Destroy(this.gameObject);
            VirusInvadersGameManager.instance.enemySFX.Play();
            //if (other.tag != "Egg")
            //    Destroy(other.gameObject);

        }
    }
}
