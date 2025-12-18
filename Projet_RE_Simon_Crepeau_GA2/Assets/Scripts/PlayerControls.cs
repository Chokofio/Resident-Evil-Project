using System;
using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    [Tooltip ("Glisser le Prefab du player ici")]
    public GameObject Avatar; 
    float horizontalMove;
    float verticalMove;

    [Tooltip ("Permet de switch entre le mode de déplacement du jeu original et du remake")]
    public bool useModernControls;
    public bool canMovePlayer = true;
    public float speed = 4;
    public float rotationSpeed = 150;

    [Tooltip ("Placez ici votre Main Camera")]
    public Transform cam;
    public Vector3 direction;
    public Vector3 lastCamAngle;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    private Animator animator;
    private float horizontal;
    private float vertical;
    public bool isAiming = false;
    public bool isShooting = false;

    float camEulerAngX;
    float camEulerAngY;
    float camEulerAngZ;
    float magnitude;
    

    void Start()
    {
        animator =  gameObject.GetComponent<Animator>();

        if(!useModernControls) {return;}
        Invoke("GetCameraPosition", 0.1f);
    }

    void Update()
    {
        if(!canMovePlayer) { return; } // ne pas faire la suite si le personnage ne peut pas bouger.
        

        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");
        
        if(useModernControls) //Modern Controller
        {   
            if((horizontal == 0f && vertical == 0f))
            {
                GetCameraPosition();
            }

            direction = new Vector3(horizontal, 0f, vertical).normalized;
            magnitude = Mathf.Clamp01(new Vector2(horizontal, vertical).magnitude); 
            if(!isAiming)
            {
                if(isShooting) { return; }

                animator.SetFloat("SpeedZ", magnitude);
                animator.SetFloat("Rotate", 0);
                

                if(direction.magnitude >= 0.2f)
                {                
                    if(isShooting) { return; }   
                    float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + lastCamAngle.y;
                    float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                    transform.rotation = Quaternion.Euler(0f, angle, 0f);
                    Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                    moveDir *= Time.deltaTime * magnitude * speed;
                    Avatar.transform.Translate(moveDir, Space.World);  
                    
                }   
                else
                {
                    animator.SetFloat("SpeedZ", 0);  
                    animator.SetFloat("Rotate", 0); 
                }             
            }
            else
            {
                horizontal *= Time.deltaTime * rotationSpeed;
                Avatar.transform.Rotate(0, horizontal, 0); 
                animator.SetFloat("SpeedZ", 0);  
                animator.SetFloat("Rotate", horizontal);               
            }
            
        }
        else //Classis Controller
        {
            float verticalMove = vertical * Time.deltaTime * speed;
            float horizontalMove = horizontal * Time.deltaTime * rotationSpeed;        
            Avatar.transform.Rotate(0, horizontalMove, 0);

            if(isShooting) { return; }
        
            if(isAiming) { return; }
                      
            animator.SetFloat("Rotate", horizontal);

            if(vertical >= 0)
            {
                
                Avatar.transform.Translate(0, 0, verticalMove);
            }
            else
            {
                Avatar.transform.Translate(0, 0, verticalMove/4);
            }
            animator.SetFloat("SpeedZ", vertical);
            
                      
        }        
        
    } 

    void GetCameraPosition()
    {   
        camEulerAngX = cam.localEulerAngles.x;
        camEulerAngY = cam.localEulerAngles.y;
        camEulerAngZ = cam.localEulerAngles.z;
        lastCamAngle = new Vector3(camEulerAngX, camEulerAngY, camEulerAngZ);
        
    }

}
