using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ShootScript : MonoBehaviour
{
    public Animator gunAnimator;
    public InputAction attack;
    public Collider[] enemyColliders;
    public Transform raycastSpawner;
    public LayerMask objectLayerMask;
    public WeaponSO weapon;
    public EnemySO enemySO;


    int rng;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attack = InputSystem.actions.FindAction("Attack");
        gunAnimator.SetBool("IsShot", false);
        EnhancedTouchSupport.Enable();
    }

    // Update is called once per frame
    void Update()
    {




        if (attack.triggered)
        {
            rng = Random.Range(weapon.minDam, weapon.maxDam);

            foreach (var enemy in enemyColliders)
            {

                if (Physics.Raycast(raycastSpawner.position, raycastSpawner.forward, out RaycastHit raycasthit,float.PositiveInfinity ,objectLayerMask))
                {
                    Debug.Log("Hit!!!");
                }

                else
                {
                    Debug.Log("Not Hit!!!");
                }

            }

            
        }
    }
}
