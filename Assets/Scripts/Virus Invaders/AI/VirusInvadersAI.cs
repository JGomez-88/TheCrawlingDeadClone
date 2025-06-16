using UnityEngine;

public abstract class VirusInvadersAI : MonoBehaviour
{
    private Animator anim;
    private AudioSource sfx;
    private Transform egg;
    [SerializeField]
    public float speed;

    private bool idle;
    private bool die;

    protected enum State
    {
        Idle,
        Attack,
        Die
    }

    protected State state;
    // void Awake()
    // {
    //     anim = GetComponent<Animator>();
    // }
    protected virtual void OnEnable()
    {
        anim = GetComponent<Animator>();
        idle = true;
        sfx = GetComponent<AudioSource>();
        state = State.Attack;
        egg = GameObject.Find("Egg").transform;
    }

    protected virtual void Update()
    {
        anim.SetBool("Idle", idle);
        anim.SetBool("Die", die);
        if (VirusInvadersGameManager.instance.state == VirusInvadersGameManager.State.GameOverMenu)
            state = State.Idle;
        switch (state)
        {
            case State.Idle:
                break;
            case State.Attack:
                AttackStateHandler();
                break;
            case State.Die:
                SetDieAnim();
                break;
        }
    }

    private void AttackStateHandler()
    {
        transform.position = Vector2.MoveTowards(transform.position, egg.transform.position, speed * Time.deltaTime);
    }

    private void SetDieAnim()
    {
        die = true;
        idle = false;
    }

    public void DestroyDefender() => Destroy(this.gameObject);


}
