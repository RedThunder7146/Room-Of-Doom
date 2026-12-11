using UnityEngine;

public class EnemyClass
{
    private int health = 20;
    public int GetHealth()
    {
        return health;
    }
    public void SetHealth(int damage)
    {
        health -= damage;
    }
}
