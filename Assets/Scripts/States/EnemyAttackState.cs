
using UnityEngine;

public class EnemyAttackState : State
{

    public EnemyAttackState(EnemyScript enemy, StateMachine sm) : base(enemy, sm) { }



    int rng;
    float timer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {
        enemy.animator.SetBool("IsAttacking", true);
        rng = Random.Range(3, 15);
        timer = 0;
    }

    // Update is called once per frame
    public override void Update()
    {
        if (enemy.myAction == EnemyScript.AnimationActions.Attack)
        {
            if (timer < 1)
            {
                enemy.player.health -= rng;

                enemy.health.text = enemy.player.health.ToString("");
                timer += 1;
            }

            if (enemy.player.health >= 80)
            {
                enemy.face1.SetActive(true);
                enemy.face2.SetActive(false);
                enemy.face3.SetActive(false);
                enemy.face4.SetActive(false);
                enemy.face5.SetActive(false);
            }

            else if (enemy.player.health >= 60 && enemy.player.health < 80)
            {
                enemy.face1.SetActive(false);
                enemy.face2.SetActive(true);
                enemy.face3.SetActive(false);
                enemy.face4.SetActive(false);
                enemy.face5.SetActive(false);
            }

            else if (enemy.player.health >= 40 && enemy.player.health < 60)
            {
                enemy.face1.SetActive(false);
                enemy.face2.SetActive(false);
                enemy.face3.SetActive(true);
                enemy.face4.SetActive(false);
                enemy.face5.SetActive(false);
            }

            else if (enemy.player.health >= 20 && enemy.player.health < 40)
            {
                enemy.face1.SetActive(false);
                enemy.face2.SetActive(false);
                enemy.face3.SetActive(false);
                enemy.face4.SetActive(true);
                enemy.face5.SetActive(false);
            }

            else
            {
                enemy.face1.SetActive(false);
                enemy.face2.SetActive(false);
                enemy.face3.SetActive(false);
                enemy.face4.SetActive(false);
                enemy.face5.SetActive(true);
            }






        }

        if (enemy.myAction == EnemyScript.AnimationActions.stopAttack)
        {


            sm.ChangeState(sm.enemyMoveState);
        }

        if(enemy.healthNum <= 0)
        {
            sm.ChangeState(sm.enemyDeathState);
        }
    }


    







}
