using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class VirusInvadersPlayer : MonoBehaviour
{
    private Animator anim;

    private VirusInvadersPlayerGroup pg;

    private bool madePosition = false;

    private Vector3 mousePos;

    private Vector2 moveDir;

    private Vector2 mDir;

    private AudioSource sfx;

    [Header("Projectile Info")]
    [SerializeField]
    private GameObject projectile;

    [Header("Aim Assist Stuff")]
    [SerializeField]
    private GameObject aimAssist;
    [SerializeField]
    private int amountOfAimAssist;

    private float spacingBetweenAimAssist;

    [SerializeField]
    private float projectileSpeed;

    [SerializeField]
    private float spread;

    [HideInInspector]
    public Vector3 pos;
    [HideInInspector]
    public Vector3 tradePos;


    public float ammo = 30;

    [SerializeField]
    private float shootCoolDown = 1;

    private float shootTimer;

    private GameObject[] dots;

    private bool idle;
    private bool shoot;
    private bool die;
    public enum State
    {
        Intro,
        Idle,
        MoveToCenter,
        PlayerControlled,
        MoveToCircleFormation,
        Die
    }
    public State state;


    void OnEnable()
    {
        idle = true;
        shoot = die = false;
        GenerateAimAssistDots();
        sfx = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        pg = GameObject.Find("Player Group").GetComponent<VirusInvadersPlayerGroup>();
        state = State.Intro;
    }


    // Update is called once per frame
    void Update()
    {
        anim.SetBool("Idle", idle);
        anim.SetBool("Shoot", shoot);
        anim.SetBool("Die", die);
        shootTimer -= Time.deltaTime;
        if (VirusInvadersGameManager.instance.state == VirusInvadersGameManager.State.GameOverMenu)
            state = State.Idle;
        switch (state)
        {
            case State.Idle:
                break;
            case State.Intro:
                MoveToCircle();
                break;
            case State.MoveToCenter:
                MoveToCenterHandler();
                break;
            case State.MoveToCircleFormation:
                MoveToCircleFormationHandler(tradePos);
                break;
            case State.PlayerControlled:
                PlayerControlledHandler();
                break;
            case State.Die:
                SetDieAnim();
                break;

        }

    }

    public void setDir(Vector2 dir)
    {
        moveDir = dir;
    }

    private void MoveToCenterHandler()
    {
        
        transform.position = Vector2.MoveTowards(transform.position, pg.egg.transform.position, 3 * Time.deltaTime);
        if (transform.position == pg.egg.transform.position)
            state = State.PlayerControlled;

    }
    private void MoveToCircle()
    {
        SetIdleAnim();
        if (!madePosition)
        {
            transform.position = Vector2.MoveTowards(transform.position, pos, 2 * Time.deltaTime);
            if (transform.position == pos)
            {
                madePosition = true;
            }
        }
    }

    private void PlayerControlledHandler()
    {
        mousePos = VirusInvadersGameManager.instance.cam.ScreenToWorldPoint(Input.mousePosition);
        mDir = moveDir;
        AimAssistHandler(mDir * 10);

        Vector2 direction = new Vector2(mDir.x - transform.position.x, mDir.y + transform.position.y);
        transform.up = direction;
        //SingleShot(direction);
        //MultiShot(direction);

        if (ammo < 0)
        {
            ammo = 0;
        }
    }

    // Old MultiShot
    private void MultiShot(Vector2 direction)
    {
        if (Input.GetKeyDown(KeyCode.Mouse1) && shootTimer <= 0 && ammo >= 5)
        {
            SetShootAnim();
            float theta = Mathf.Atan2(mousePos.y, mousePos.x);
            float spreadRadians = Mathf.PI * spread / 180.0f;

            for (int i = 0; i < 5; i++)
            {
                float val = Random.Range(theta - spreadRadians, theta + spreadRadians);
                GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(direction));
                project.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(val) * projectileSpeed, Mathf.Sin(val) * projectileSpeed);
                shootTimer = shootCoolDown;
                sfx.Play();

            }
            ammo -= 5;
        }
    }

    // Old SingleShot
    private void SingleShot(Vector2 direction)
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && shootTimer <= 0 && ammo > 0)
        {
            SetShootAnim();
            GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(direction));
            project.GetComponent<Rigidbody2D>().velocity = transform.up * projectileSpeed;
            shootTimer = shootCoolDown;
            ammo -= 1;
            sfx.Play();
        }
    }


    // New touch controls
    public void multiShotButt(Vector2 direction)
    {
        if (shootTimer <= 0 && ammo >= 5)
        {
            SetShootAnim();
            float theta = Mathf.Atan2(mDir.y * 50, mDir.x * 50);
            float spreadRadians = Mathf.PI * spread / 180.0f;

            for (int i = 0; i < 5; i++)
            {
                float val = Random.Range(theta - spreadRadians, theta + spreadRadians);
                GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(direction));
                project.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(val) * projectileSpeed, Mathf.Sin(val) * projectileSpeed);
                shootTimer = shootCoolDown;
                sfx.Play();

            }
            ammo -= 5;
        }
    }

    public void singleShotButt(Vector2 direction)
    {
        if (shootTimer <= 0 && ammo > 0)
        {
            SetShootAnim();
            GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(direction));
            project.GetComponent<Rigidbody2D>().velocity = transform.up * projectileSpeed;
            shootTimer = shootCoolDown;
            ammo -= 1;
            sfx.Play();
        }
    }


    public void MoveToCircleFormationHandler(Vector3 tradePos) 
    {
        SetDotsToInActive();

        transform.position = Vector2.MoveTowards(transform.position, tradePos, 3 * Time.deltaTime);
        if (transform.position == tradePos)
        {
            pos = tradePos;
            state = State.Idle;
        }
    }


    private void GenerateAimAssistDots()
    {
        dots = new GameObject[amountOfAimAssist];
        for (int i = 0; i < amountOfAimAssist; i++)
        {
            dots[i] = Instantiate(aimAssist, transform.position, Quaternion.identity, this.transform);
            dots[i].SetActive(false);
        }
    }

    //Aim Assist Stuff :)
    private void AimAssistHandler(Vector2 dir)
    {
        spacingBetweenAimAssist = (dir.magnitude / dots.Length);
        for (int i = 1; i < amountOfAimAssist; i++)
        {
            dots[i].SetActive(true);
            dots[i].transform.position = DotsPosition(i * spacingBetweenAimAssist, dir);
        }
    }
    private void SetDotsToInActive()
    {
        for (int i = 0; i < amountOfAimAssist; i++)
        {
            dots[i].SetActive(false);
        }
    }
    private Vector2 DotsPosition(float t, Vector3 dir) 
    {
        Vector2 pos = this.transform.position + dir.normalized * t;
        return pos;
    }
    //

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "InvaderProjectile" && collision.gameObject.tag != "Egg")
        {
            VirusInvadersGameManager.instance.invadersDestroyed++;
            pg.invaders.Remove(this);
            state = State.Die;
            //Destroy(this.gameObject);            
        }
        

    }

    public void SetIdleAnim()
    {
        idle = true;
        shoot = die = false;
    }

    private void SetDieAnim()
    {
        die = true;
        idle = shoot = false;
    }

    private void SetShootAnim()
    {
        shoot = true;
        idle = die = false;
    }

    public void DestroyVirus() => Destroy(this.gameObject);
}
