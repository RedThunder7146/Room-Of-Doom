using UnityEngine;


public class Enemy : MonoBehaviour
{
    public string name;
    public int health;
    public int damMin;
    public int damMax;
    public float speed;

    //EnnemyScript is filled with the info of the enemy class
    //Enemy class containing data for individual enemies
    //SO with List of all enemies - Based on place in list, this is their ID
    //Shoot Script - List of all enemies
    //Instance of Enemy Class will lose health
    //
    //Needs to know about health? EnemyScript
}
