using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using static EnemyScript;

public class PortalScript : MonoBehaviour
{
    public enum AnimationActions
    {
        Open,
        Close
    }
    public AnimationActions myAction;

    public GameObject enemies;
    int rng;
    float timer = 0;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rng = Random.Range(10,20);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > rng)
        {
            enemies = Instantiate(enemies, transform.position, transform.rotation);
            enemies.SetActive(true);
            timer = 0;
            rng = Random.Range(10,20);

            enemies.AddComponent<EnemyScript>();
            
        }
    }

    public void OnAnimationEvent(AnimationActions _myAction)
    {
        myAction = _myAction;
    }
}
