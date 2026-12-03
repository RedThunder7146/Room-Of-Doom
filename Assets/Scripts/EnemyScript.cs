using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static EnemyScript;

public class EnemyScript : MonoBehaviour
{
    public SpriteRenderer sr;
   // public Rigidbody2D rb;
    StateMachine sm;
    public Animator animator;
    public Transform target;
    public TextMeshProUGUI health;
    public EnemySO enemySO;
    public bool triggered = false;


    public enum AnimationActions
    {
        Walk,
        Attack,
        stopAttack
    }
    public AnimationActions myAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        sm = new StateMachine(this); //"this" means - pass a reference of this script (player script) to the statemachine
        sm.Init(sm.enemyMoveState);
        sr = GetComponent<SpriteRenderer>();
        //rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    private void Update()
    {
        //do not put any of your own methods here - they go in the individual state files
        sm.Update();



    }

    private void FixedUpdate()
    {
        //do not put any of your own methods here - they go in the state files
        sm.FixedUpdate();
    }

    //add your additional collision handling here
    void OnCollisionEnter(Collision collision)
    {
        sm.currentState.OnCollisionEnter(collision);
    }
    void OnTriggerEnter(Collider collision)
    {
        sm.currentState.OnTriggerEnter(collision);
    }
    void OnTriggerExit(Collider collision)
    {
        sm.currentState.OnTriggerExit(collision);
    }

    public void OnAnimationEvent(AnimationActions _myAction)
    {
        myAction = _myAction;
    }



}
