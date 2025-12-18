using System.Numerics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{    
    [Tooltip("ShootingPoint Transform must be outside of the Avatar Collider")] 
    public Transform shootingPoint;
    public float ammoCount;

    public KeyCode AimingButton;
    public KeyCode ShootButton;
    
    [Header("Prefab Settings")]
    [Tooltip("Specify HitTag & Dammages in Bullet Script.")]
    public bool usePrefabBullet;   
    public GameObject ammoPrefab;
    public float bulletSpeed;

    [Header("Raycast Settings")]
    public int damage;
    //[SerializeField] private string hitTag;

    private PlayerControls PC;
    private Animator Animator;

    public LayerMask layerMask;

    // Start is called before the first frame update
    void Start()
    {
        PC = GetComponent<PlayerControls>();
        Animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {    
        if (Input.GetKey(AimingButton)) 
        {   
            PC.isAiming = true;
            Animator.SetBool("Aim", true);
            if (Input.GetKeyDown(ShootButton) && ammoCount>0)
            {
                PC.isShooting = true;
                Animator.SetTrigger("Shoot");
                if(usePrefabBullet)
                {
                    //Spawn Prefab
                    GameObject bullet = Instantiate(ammoPrefab, shootingPoint.position, transform.rotation);
                    bullet.transform.rotation = shootingPoint.rotation;

                    //Add Prefab Velocity
                    bullet.GetComponent<Rigidbody>().AddForce(bullet.transform.forward*bulletSpeed, ForceMode.Impulse);

                    ammoCount--;
                    print("it remains " + ammoCount + " bullets");
                    
                }
                else
                {
                    Debug.DrawRay(shootingPoint.position, transform.TransformDirection(UnityEngine.Vector3.forward), Color.yellow);

                    RaycastHit hit;
                    

                    if (Physics.Raycast(shootingPoint.position, transform.TransformDirection(UnityEngine.Vector3.forward), out hit, Mathf.Infinity, layerMask))
                    {
                        hit.transform.gameObject.GetComponent<ZombieHealth>().TakeDamage(damage);
                        print("pan!");
                    }
                    ammoCount--;
                    print("it remains " + ammoCount + " bullets"); 
                }
                
            }
        }
        else if(Input.GetKeyUp(AimingButton))
        {
            if (Animator.GetCurrentAnimatorStateInfo(0).IsName("Shooting"))
            {                
                print("playing shooting anim");
            }
            else
            {
                UnAiming();
            }
        }
        
    }

    private void UnAiming()
    {
        if(PC.isAiming == true && Input.GetKey(AimingButton) == false)
        {
            PC.isAiming = false;            
            Animator.SetBool("Aim", false);
        }
        
    }

    private void UnShooting()
    {
        if(PC.isShooting == true)
        {PC.isShooting = false;}
    }
}
