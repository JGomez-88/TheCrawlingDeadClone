using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip clickSound;
    public AudioClip releaseWaspSound;
    public AudioClip changeSpeedSound;
    public AudioClip popSound;
    public AudioClip achievementSound;
    public AudioClip cantAffordSound;
    private AudioSource audioSource;

    private float lastMult;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lastMult = GlobalTimer.Instance.mult;
    }

    private void Update()
    {
        if (GlobalTimer.Instance.mult != lastMult) // Check if the multiplier changed
        {
            PlayChangeSpeedSound();
            lastMult = GlobalTimer.Instance.mult; // Update the stored value
        }
    }

    public void PlayClickSound()
    {
        audioSource.pitch = Random.Range(0.8f, 1.0f);
        audioSource.PlayOneShot(clickSound);
    }

    public void PlayReleaseWaspSound()
    {
        audioSource.PlayOneShot(releaseWaspSound);
    }

    public void PlayChangeSpeedSound()
    {
        audioSource.PlayOneShot(changeSpeedSound);
    }

    public void PlayPopSound()
    {
        audioSource.pitch = Random.Range(0.8f, 1.0f);
        audioSource.PlayOneShot(popSound);
    }

    public void PlayAchievementSound()
    {
        audioSource.PlayOneShot(achievementSound);
    }

    public void PlayCantAffordSound()
    {
        audioSource.PlayOneShot(cantAffordSound, 0.4f);
    }
}
