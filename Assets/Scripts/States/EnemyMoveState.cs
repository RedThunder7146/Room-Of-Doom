using Unity.VisualScripting;
using UnityEngine;

public class EnemyMoveState : State
{

    public EnemyMoveState(EnemyScript enemy, StateMachine sm) : base(enemy, sm) {}

    

    float timer = 0;
    float rng;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {

        timer = 0;
        enemy.animator.SetBool("IsAttacking", false);
        rng = Random.Range(1, 2.5f);

        if (enemy.target == null)
        {

            if (GameObject.FindWithTag("Player") != null)
            {
                enemy.target = GameObject.FindWithTag("Player").GetComponent<Transform>();
            }
        }
    }

    // Update is called once per frame
    public override void Update()
    {

        timer += Time.deltaTime;

        if (timer > rng || enemy.triggered == true) 
        {
            sm.ChangeState(sm.enemyAttackState);
        }
        enemy.transform.LookAt(enemy.target);


        float distance = Vector3.Distance(enemy.transform.position, enemy.target.position);

        enemy.transform.position += enemy.transform.forward * enemy.enemySO.speed * Time.deltaTime;

        if (enemy.healthNum <= 0)
        {
            sm.ChangeState(sm.enemyDeathState);
        }



    }

    public override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Trigger"))
        {
            enemy.triggered = true;

        }
    }
}
