using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class VirusInvadersBigDefender : VirusInvadersAI
{
    [SerializeField]
    private GameObject sliderGameObject;
    [SerializeField] 
    private Slider slider;

    [SerializeField]
    private float maxHealth;

    private float currentHealth;


    protected override void OnEnable()
    {
        // Difficulty adjustments
        GameDifficulty difficulty = GlobalSettings.difficulty;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                speed = 0.6f;
                break;
            case GameDifficulty.Normal:
                speed = 1f;
                break;
            case GameDifficulty.Hard:
                speed = 1.4f;
                break;
        }

        base.OnEnable();
        currentHealth = maxHealth;
        //sliderGameObject = transform.FindChild("Slider").gameObject;
        slider = sliderGameObject.GetComponent<Slider>();
    }

    private void DecreaseHealth(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            state = State.Die;
            GetComponent<BoxCollider2D>().enabled = false;
            VirusInvadersGameManager.instance.enemySFX.Play();
            VirusInvadersGameManager.instance.bigDefenderCount--;
            VirusInvadersGameManager.instance.bigDefendersDestroyed++;
            
            //Destroy(this.gameObject);
        }

        slider.value = currentHealth / maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "InvaderProjectile")
        {
            DecreaseHealth(20);
            Destroy(other.gameObject);
            StartCoroutine("ShowHealthBar");

        }
        if (other.tag == "Egg")
        {
            DecreaseHealth(100);
        }
    }

    IEnumerator ShowHealthBar()
    {
        sliderGameObject.SetActive(true);
        yield return new WaitForSeconds(1);
        sliderGameObject.SetActive(false);
    }
}
