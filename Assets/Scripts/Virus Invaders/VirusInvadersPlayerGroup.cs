using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirusInvadersPlayerGroup : MonoBehaviour
{
    private AudioSource sfx;

    public VirusInvadersPlayer invader;

    public GameObject egg;

    public List<VirusInvadersPlayer> invaders = new List<VirusInvadersPlayer>();

    [SerializeField]
    private float timeToSwitchCoolDownDuration = 1f;

    private float timeToSwitchCoolDownTimer;

    private bool isInIntro = true;

    [SerializeField]
    private float radius = 2f;

    public float maxInvaders = 5;
    public float numberOfInvaders;

    public VirusInvadersPlayer selectedInvader;

    private PlayerControls controls;

    private enum State
    {
        Intro,
        Idle
    }
    private State state;

    private void Awake()
    {
        sfx = GetComponent<AudioSource>();
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Enable();
        controls.Gameplay.Reload.performed += ctx => TrySwitchInvader();

        state = State.Intro;
        numberOfInvaders = VirusInvadersGameManager.instance.traits["VirusInj"] ? maxInvaders + 5 : maxInvaders;
        isInIntro = true;

        float nextAngle = 2 * Mathf.PI / numberOfInvaders;
        float angle = 0;

        for (int i = 0; i < numberOfInvaders; i++)
        {
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            VirusInvadersPlayer player = Instantiate(invader, this.transform.position, Quaternion.identity, this.transform);
            angle += nextAngle;
            player.pos = new Vector3(x, y);
            invaders.Add(player);
        }
    }

    private void OnDisable()
    {
        controls.Gameplay.Reload.performed -= ctx => TrySwitchInvader();
        controls.Disable();
    }

    private void Update()
    {
        if (selectedInvader)
        {
            VirusInvadersGameManager.instance.ammoText.text = selectedInvader.ammo.ToString();

            if (selectedInvader.ammo > 0)
                VirusInvadersGameManager.instance.outOfAmmoText.text = "";
            else
                VirusInvadersGameManager.instance.outOfAmmoText.text = "Out of ammo! Press Space to switch invader!";
        }
        else
        {
            VirusInvadersGameManager.instance.ammoText.text = "";
        }

        switch (state)
        {
            case State.Intro:
                IntroHandler();
                break;
            case State.Idle:
                IdleHandler();
                break;
        }

        timeToSwitchCoolDownTimer -= Time.deltaTime;
    }

    private void IdleHandler()
    {
        // No switching here — handled via Input System callback TrySwitchInvader()
    }

    private void TrySwitchInvader()
    {
        if (timeToSwitchCoolDownTimer > 0 || selectedInvader == null)
            return;

        VirusInvadersPlayer tradeInvader = selectedInvader;

        if (invaders.Count <= 1)
            return; // No one else to switch to

        // Pick a different invader randomly
        while (tradeInvader == selectedInvader)
            tradeInvader = invaders[Random.Range(0, invaders.Count)];

        sfx.Play();

        selectedInvader.tradePos = tradeInvader.pos;
        selectedInvader.state = VirusInvadersPlayer.State.MoveToCircleFormation;

        selectedInvader = tradeInvader;
        selectedInvader.state = VirusInvadersPlayer.State.MoveToCenter;

        timeToSwitchCoolDownTimer = timeToSwitchCoolDownDuration;
    }

    private void IntroHandler()
    {
        if (isInIntro)
            StartCoroutine(IntroStart());
    }

    IEnumerator IntroStart()
    {
        selectedInvader = null;
        isInIntro = false;
        yield return new WaitForSeconds(4f);
        selectedInvader = invaders[Random.Range(0, invaders.Count)];
        selectedInvader.state = VirusInvadersPlayer.State.MoveToCenter;
        sfx.Play();
        VirusInvadersGameManager.instance.ChangeStateToPlay();
        state = State.Idle;
    }

    // For UI reload button to call:
    public void OnReloadButtonPressed()
    {
        TrySwitchInvader();
    }
}
