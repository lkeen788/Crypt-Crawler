using System;
using System.Collections;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public InputSystem_Actions playerInput;
    public InputSystem_Actions.PlayerActions input;

    CharacterController controller;
    PlayerAttackController attackController;

    Animator animator;
    public AudioSource audioSource;

    [Header("Controller")]
    [SerializeField] public float baseMovementSpeed = 5f;
    [SerializeField] public float currentMovementSpeed;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpHeight = 1.2f;

    [SerializeField] private float playerVelocityX;
    [SerializeField] private float playerVelocityZ;

    Vector3 _PlayerVelocity;
    bool isGrounded;

    [Header("Camera")]
    public Camera cam;

    [Range(0.02f, 0.2f)]
    public float mouseSensitivity;
    [Range(0.02f, 0.2f)]
    public float gamepadSensitivity = 0.2f;
    

    float xRotation = 0f;

    //Looting
    [SerializeField] public bool isLooting;
    [SerializeField] public PlayerInventory playerInventory;
    [SerializeField] public InteractableObject currentInteractable;

    //player stats 
    private PlayerStats playerStats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        attackController = GetComponent<PlayerAttackController>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        playerInput = new InputSystem_Actions();
        input = playerInput.Player;
        AssignInputs();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Movement
        currentMovementSpeed = baseMovementSpeed;

        

        // Looting
        playerInventory = GetComponent<PlayerInventory>();
        isLooting = false;

        //Stats
        playerStats = GetComponent<PlayerStats>();

    }

    // Update is called once per frame
    void Update()
    {

        isGrounded = controller.isGrounded;

        playerVelocityX = controller.velocity.x;
        playerVelocityX = controller.velocity.z;




        SetAnimations();
    }

    //Physics updates
    void FixedUpdate()
    { 
        MoveInput(input.Move.ReadValue<Vector2>()); 
        //LookInput(input.Look.ReadValue<Vector2>()); 
    }

    void LateUpdate()
    { 
        LookInput(input.Look.ReadValue<Vector2>()); 
    }


    void MoveInput(Vector2 input)
    {
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;

        controller.Move(transform.TransformDirection(moveDirection) * currentMovementSpeed * Time.deltaTime);
        _PlayerVelocity.y += gravity * Time.deltaTime;
        if(isGrounded && _PlayerVelocity.y < 0)
            _PlayerVelocity.y = -2f;
        controller.Move(_PlayerVelocity * Time.deltaTime);
        if(!attackController.currentWeapon.isAttacking)
        {
            if(playerVelocityX != 0 || playerVelocityZ != 0)
            {
                ChangeAnimationState(WALK);
            }
            else
            {
                ChangeAnimationState(IDLE);
            }
        }
    }

    void LookInput(Vector2 inputVec)
    {
        bool isGamepad = input.Look.activeControl?.device is Gamepad;

        float currentSensitivity = isGamepad ? gamepadSensitivity : mouseSensitivity;

        float mouseX = inputVec.x;
        float mouseY = inputVec.y;

        xRotation -= mouseY * currentSensitivity;
        xRotation = Mathf.Clamp(xRotation, -80, 80);

        cam.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        
        transform.Rotate(Vector3.up * (mouseX * currentSensitivity));
    }

    //Input Actions
    void OnEnable()
    {
        input.Enable();
        
        input.Interact.performed += OnInteractPressed;
    }

    void OnDisable()
    {

        input.Interact.performed -= OnInteractPressed;
        input.Disable();
    }

    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TriggerInteract();
        }
    }

    void TriggerInteract()
    {
        if (currentInteractable)
        {
            if (!currentInteractable.hasBeenInteracted)
            {
                currentInteractable.Interact();
            }
        }
    }

    void Jump()
    {
        //Adds force to the player rigidbody to jump
        if(isGrounded)
        {
            _PlayerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }

    void AssignInputs()
    {
        input.Jump.performed += ctx => Jump();
        input.Attack.started += ctx => attackController.PerformAttack();
        input.Block.started += ctx => attackController.Blocking();    
    }

    //  ---------- //
    //  Animations //
    //  ---------- //
    public const string IDLE = "Idle";
    public const string WALK = "Walk";

    string currentAnimationState;

    private void SetAnimations()
    {
        //if PLayer is not attacking
        if (!attackController.currentWeapon.isAttacking)
        {
            if(_PlayerVelocity.x == 0 && _PlayerVelocity.z == 0)
            {
                ChangeAnimationState(IDLE);
            }
            else
            {
                ChangeAnimationState(WALK);                
            }
        }    
    }

    public void ChangeAnimationState(string newState)
    {
        Debug.Log("New animation state: " + newState);
        //Stop the same animation from interupting with self
        if(currentAnimationState == newState) return;

        //Play the animation
        currentAnimationState = newState;
        animator.CrossFadeInFixedTime(currentAnimationState, 0.2f);
    }
}
