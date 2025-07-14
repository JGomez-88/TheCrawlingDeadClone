using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class VirusInvadersPlayer : MonoBehaviour
{
    private Animator anim;
    private VirusInvadersPlayerGroup pg;

    private bool madePosition = false;

    private Vector3 mousePos;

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

    private PlayerControls controls;
    private Vector2 aimInput = Vector2.zero;

    private void Awake()
    {
        controls = new PlayerControls();
    }
    void OnEnable()
    {
        sfx = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        pg = GameObject.Find("Player Group").GetComponent<VirusInvadersPlayerGroup>();
        state = State.Intro;

        controls.Gameplay.AimPosition.performed += ctx => aimInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.AimPosition.canceled += ctx => aimInput = Vector2.zero;

        controls.Gameplay.ShootSingle.performed += ctx => {
            if (pg != null && pg.selectedInvader == this)
                ShootSingle();
        };

        controls.Gameplay.ShootMulti.performed += ctx => {
            if (pg != null && pg.selectedInvader == this)
                ShootMulti();
        };

        controls.Enable();
        
        idle = true;
        shoot = die = false;
        GenerateAimAssistDots();

    }

    private void OnDisable()
    {
        controls.Disable();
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
        if (pg == null || pg.selectedInvader != this) return;

        // Get aiming input as screen coordinates from Input System
        Vector2 screenPos = controls.Gameplay.AimPosition.ReadValue<Vector2>();

        if (screenPos == Vector2.zero)
        {
            SetDotsToInActive();
            return;
        }

        // Convert screen position to world point for aiming
        Vector3 worldPoint = VirusInvadersGameManager.instance.cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, VirusInvadersGameManager.instance.cam.nearClipPlane));

        Vector2 dir = worldPoint - transform.position;
        AimAssistHandler(dir);

        Vector2 direction = new Vector2(worldPoint.x - transform.position.x, worldPoint.y - transform.position.y);
        transform.up = direction;

        if (ammo < 0)
        {
            ammo = 0;
        }
    }

    public void ShootSingle()
    {
        if (shootTimer > 0 || ammo <= 0) return;

        Vector2 direction = transform.up;

        SetShootAnim();
        var proj = Instantiate(projectile, transform.position, Quaternion.identity);
        proj.GetComponent<Rigidbody2D>().velocity = direction * projectileSpeed;

        shootTimer = shootCoolDown;
        ammo -= 1;
        sfx.Play();
    }

    public void ShootMulti()
    {
        if (shootTimer > 0 || ammo < 5) return;

        SetShootAnim();

        float theta = Mathf.Atan2(transform.up.y, transform.up.x);
        float spreadRadians = Mathf.PI * spread / 180.0f;

        for (int i = 0; i < 5; i++)
        {
            float val = Random.Range(theta - spreadRadians, theta + spreadRadians);
            var proj = Instantiate(projectile, transform.position, Quaternion.identity);
            proj.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(val), Mathf.Sin(val)) * projectileSpeed;
        }

        shootTimer = shootCoolDown;
        ammo -= 5;
        sfx.Play();
    }


    private void MultiShot(Vector2 direction)
    {
        SetShootAnim();
        float theta = Mathf.Atan2(direction.y, direction.x);
        float spreadRadians = Mathf.PI * spread / 180.0f;

        for (int i = 0; i < 5; i++)
        {
            float val = Random.Range(theta - spreadRadians, theta + spreadRadians);
            GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(0, 0, val * Mathf.Rad2Deg));
            project.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(val) * projectileSpeed, Mathf.Sin(val) * projectileSpeed);
        }
        shootTimer = shootCoolDown;
        ammo -= 5;
        sfx.Play();
    }

    private void SingleShot(Vector2 direction)
    {
        SetShootAnim();
        GameObject project = Instantiate(projectile, transform.position, Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
        project.GetComponent<Rigidbody2D>().velocity = direction.normalized * projectileSpeed;
        shootTimer = shootCoolDown;
        ammo -= 1;
        sfx.Play();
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
