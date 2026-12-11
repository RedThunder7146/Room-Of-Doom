using Unity.VisualScripting;
using UnityEngine;


//Handles initialisation of states, switching of states
//It handles calling Update and FixedUpdate for the currently active state

public class StateMachine
{
    public State currentState, lastState;

    //declare all states here
    public EnemyMoveState enemyMoveState;
    public EnemyAttackState enemyAttackState;
    public EnemyDeathState enemyDeathState;



    //constructor
    public StateMachine( EnemyScript enemy )
    {
        enemyMoveState = new EnemyMoveState(enemy, this);
        enemyAttackState = new EnemyAttackState(enemy, this);
        enemyDeathState = new EnemyDeathState(enemy, this);


    }

    public void Init(State startingState)
    {
        currentState = startingState;
        lastState = null;
        startingState.Enter();
    }

    public void ChangeState(State newState)
    {
        currentState.Exit();

        lastState = currentState;
        currentState = newState;
        newState.Enter();
    }

    public void Update()
    {
        currentState.Update();
    }

    public void FixedUpdate()
    {
        currentState.FixedUpdate();
    }


    

}
