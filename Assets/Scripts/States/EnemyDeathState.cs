using UnityEngine;

public class EnemyDeathState : State
{

    public EnemyDeathState(EnemyScript enemy, StateMachine sm) : base(enemy, sm) { }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {
        enemy.animator.SetBool("IsDead", true);
    }

    // Update is called once per frame
    public override void Update()
    {
        if(enemy.myAction == EnemyScript.AnimationActions.Death)
        {
            enemy.gameObject.SetActive(false);
        }


        if (enemy.healthNum >= 0)
        {
            sm.ChangeState(sm.enemyMoveState);
        }
    }
}
