using UnityEngine;

public class EnemyMoveState : State
{

    public EnemyMoveState(EnemyScript enemy, StateMachine sm) : base(enemy, sm) {}

    public float speed;
    public Transform target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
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
        enemy.transform.LookAt(enemy.target);


        float distance = Vector3.Distance(enemy.transform.position, enemy.target.position);

        enemy.transform.position += enemy.transform.forward * speed * Time.deltaTime;

    }
}
