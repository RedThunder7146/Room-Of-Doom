using UnityEngine;

public class EnemyAttackState : State
{

    public EnemyAttackState(EnemyScript enemy, StateMachine sm) : base(enemy, sm) { }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {
        enemy.animator.SetBool("IsAttacking", true);
    }

    // Update is called once per frame
    public override void Update()
    {
        if (enemy.myAction == EnemyScript.AnimationActions.Attack)
        {

        }




        if (enemy.myAction == EnemyScript.AnimationActions.stopAttack)
        {
            Debug.Log("AttackStopped");

            sm.ChangeState(sm.enemyMoveState);
        }
    }
}
