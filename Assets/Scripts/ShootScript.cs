using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;


public class ShootScript : MonoBehaviour
{
    public Animator gunAnimator;
    public InputAction attack;
    public Transform raycastSpawner;
    public LayerMask objectLayerMask;
    public WeaponSO weapon;
    public EnemySO enemySO;
    public PlayerSO player;
    static public List<GameObject> enemyList = new();

    int rng;


    public enum AnimationActions
    {
        Idle,
        Shoot
    }
    public AnimationActions myAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attack = InputSystem.actions.FindAction("Attack");
        gunAnimator.SetBool("IsShot", false);
        EnhancedTouchSupport.Enable();
        player.health = 100;
    }

    // Update is called once per frame
    void Update()
    {
        if (attack.triggered)
        {
            rng = Random.Range(weapon.minDam, weapon.maxDam);

            gunAnimator.SetBool("IsShot", true);


            if (Physics.Raycast(raycastSpawner.position, raycastSpawner.forward, out RaycastHit raycasthit, float.PositiveInfinity, objectLayerMask))
            {
                Debug.Log("Hit!!!");
            }
            else
            {
                Debug.Log("Not Hit!!!");
            }
            
        }
    }
    public void OnAnimationEvent(AnimationActions _myAction)
    {
        myAction = _myAction;
    }
}

