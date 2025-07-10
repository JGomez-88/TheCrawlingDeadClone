using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class VirusInvadersPlayerGroup : MonoBehaviour
{
    private AudioSource sfx;

    public VirusInvadersPlayer invader;

    public GameObject egg;

    public List<VirusInvadersPlayer> invaders;


    [SerializeField]
    private float timeToSwitchCoolDownDuration;

    private float timeToSwitchCoolDownTimer;

    //Intro Sequence
    private bool isInIntro = true;

    [SerializeField]
    private GameObject projectile;

    [Header("Player Movement")]
    [SerializeField]
    private int speed;

    [Header("Grouping Variables")]
    [SerializeField]
    private float radius = 2f;

    public float maxInvaders;
    public float numberOfInvaders;

    public VirusInvadersPlayer selectedInvader;

    private enum State
    {
        Intro,
        Idle
    }

    private State state;
    public void OnEnable()
    {
        state = State.Intro;
        numberOfInvaders = VirusInvadersGameManager.instance.traits["VirusInj"] ? maxInvaders + 5 : maxInvaders;
        isInIntro = true;
        float nextAngle = 2 * Mathf.PI / numberOfInvaders;
        float angle = 0;

        for (int i =0; i < numberOfInvaders; i++)
        {
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;
            
            VirusInvadersPlayer player = Instantiate(invader, this.transform.position, Quaternion.identity, this.transform);
            angle += nextAngle;
            player.pos = new Vector3(x, y);
            invaders.Add(player);
        }

    }

    private void Awake()
    {
        sfx = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (selectedInvader)
        {
            VirusInvadersGameManager.instance.ammoText.text = selectedInvader.ammo.ToString();
            if (selectedInvader.ammo > 0)
            { 
                VirusInvadersGameManager.instance.outOfAmmoText.text = "";
            }
            else
            {
                VirusInvadersGameManager.instance.outOfAmmoText.text = "Out of ammo! Press Space to switch invader!";
            }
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
    }


    private void IdleHandler()
    {
        timeToSwitchCoolDownTimer -= Time.deltaTime;


        if (Input.GetKeyDown(KeyCode.Space) && timeToSwitchCoolDownTimer <= 0)
        {
            VirusInvadersPlayer tradeInvader = selectedInvader;

            while (tradeInvader == selectedInvader)
                tradeInvader = invaders[Random.Range(0, invaders.Count - 1)];

            sfx.Play();

            //Saving positions of encirlced invader to avoid old pos switching
            selectedInvader.tradePos = tradeInvader.pos;
            selectedInvader.state = VirusInvadersPlayer.State.MoveToCircleFormation;
            selectedInvader = tradeInvader;
            selectedInvader.state = VirusInvadersPlayer.State.MoveToCenter;

            timeToSwitchCoolDownTimer = timeToSwitchCoolDownDuration;
            
        }
    }

    public void idleHandlerButt()
    {
        timeToSwitchCoolDownTimer -= Time.deltaTime;


        if (state == State.Idle && timeToSwitchCoolDownTimer <= 0)
        {
            VirusInvadersPlayer tradeInvader = selectedInvader;

            while (tradeInvader == selectedInvader)
                tradeInvader = invaders[Random.Range(0, invaders.Count - 1)];

            sfx.Play();

            //Saving positions of encirlced invader to avoid old pos switching
            selectedInvader.tradePos = tradeInvader.pos;
            selectedInvader.state = VirusInvadersPlayer.State.MoveToCircleFormation;
            selectedInvader = tradeInvader;
            selectedInvader.state = VirusInvadersPlayer.State.MoveToCenter;

            timeToSwitchCoolDownTimer = timeToSwitchCoolDownDuration;

        }
    }


    // accounted for mouse not TOUCH
    public void singleShootButt()
    {
        Vector3 mousePos = VirusInvadersGameManager.instance.cam.ScreenToWorldPoint(Input.mousePosition);

        Vector2 dir = mousePos - this.transform.position;
        //AimAssistHandler(dir);

        Vector2 direction = new Vector2(mousePos.x - transform.position.x, mousePos.y + transform.position.y);
        selectedInvader.singleShotButt(direction);
    }

    public void multiShootButt()
    {
        Vector3 mousePos = VirusInvadersGameManager.instance.cam.ScreenToWorldPoint(Input.mousePosition);

        Vector2 dir = mousePos - this.transform.position;
        //AimAssistHandler(dir);

        Vector2 direction = new Vector2(mousePos.x - transform.position.x, mousePos.y + transform.position.y);
        selectedInvader.multiShotButt(direction);
    }



    private void IntroHandler()
    {
        if (isInIntro)
            StartCoroutine("IntroStart");
    }

    IEnumerator IntroStart()
    {
        selectedInvader = null;
        isInIntro = false;
        yield return new WaitForSeconds(4f);
        selectedInvader = invaders[Random.Range(0, invaders.Count - 1)];
        selectedInvader.state = VirusInvadersPlayer.State.MoveToCenter;
        sfx.Play();
        VirusInvadersGameManager.instance.ChangeStateToPlay();
        state = State.Idle;
    }

}
