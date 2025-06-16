using System.Collections;
using UnityEngine;

public class LL_Larva : MonoBehaviour
{
    private bool isInfected = false;
    private Animator animator;
    private Color infectColor = new Color(0.6f, 1f, 0.6f, 1f); // Light green

    public float minAnimationInterval = 2f;
    public float maxAnimationInterval = 7f;
    public float curlChance = 0.3f; // 30% chance

    private float timeSinceLastCheck = 0f;
    private float nextAnimationTime;
    private Transform baseTransform;

    void Start()
    {
        baseTransform = transform.Find("Base");
        animator = baseTransform.GetComponent<Animator>();
        nextAnimationTime = Random.Range(minAnimationInterval, maxAnimationInterval);
    }

    void Update()
    {
        if (!isInfected && animator != null)
        {
            timeSinceLastCheck += Time.deltaTime;
            if (timeSinceLastCheck >= nextAnimationTime)
            {
                if (Random.value < curlChance)
                {
                    animator.SetTrigger("Curl");
                }

                timeSinceLastCheck = 0f;
                nextAnimationTime = Random.Range(minAnimationInterval, maxAnimationInterval);
            }
        }
    }

    public void Infect()
    {
        if (!isInfected)
        {
            isInfected = true;
            baseTransform.GetComponent<SpriteRenderer>().color = infectColor;
            FindObjectOfType<LL_UIManager>().PlayInfectSound();
        }
    }

    public bool IsInfected()
    {
        return isInfected;
    }
}
