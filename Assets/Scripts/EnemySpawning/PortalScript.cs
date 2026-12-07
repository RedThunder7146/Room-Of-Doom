using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static EnemyScript;

public class PortalScript : MonoBehaviour
{
    public enum AnimationActions
    {
        Start,
        Open,
        Close
    }
    public AnimationActions myAction;

    public GameObject enemies;
    int spawnRng;
    float spawnTimer = 0;
    public Animator animator;
    int rng;
    float timer = 0;


    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnRng = Random.Range(10,20);
        rng = Random.Range(45,75);
    }

    // Update is called once per frame
    void Update()
    {

        if (myAction == AnimationActions.Open)
        {
            animator.SetBool("IsSpawning", true);
            animator.SetBool("IsOpening", false);
            animator.SetBool("IsClosing", false);
        }


        if (myAction == AnimationActions.Close)
        {
            animator.SetBool("IsSpawning", false);
            animator.SetBool("IsOpening", true);
            animator.SetBool("IsClosing", false);

            gameObject.SetActive(false);
        }


        timer += Time.deltaTime;

        if(timer > rng)
        {
            animator.SetBool("IsSpawning", false);
            animator.SetBool("IsOpening", false);
            animator.SetBool("IsClosing", true);
        }




        spawnTimer += Time.deltaTime;

        if (spawnTimer > spawnRng)
        {
            enemies = Instantiate(enemies, transform.position, transform.rotation);
            enemies.SetActive(true);
            spawnTimer = 0;
            spawnRng = Random.Range(10,20);
            ShootScript.enemyList.Add(enemies);

            enemies.AddComponent<EnemyScript>();
            
        }
    }

    public void OnAnimationEvent(AnimationActions _myAction)
    {
        myAction = _myAction;
    }





}
