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

    // Add constants for your slash states at the top of your Animations section
    public const string IDLE = "Idle";
    public const string WALK = "Walk";
    public const string SLASH_BEGIN_L2R = "SlashBeginLeftToRight";
    public const string SLASH_L2R = "SlashLeftToRight";
    public const string SLASH_END_L2R = "SlashEndLeftToRight";
    public const string SLASH_BEGIN_R2L = "SlashBeginRightToLeft";
    public const string SLASH_R2L = "SlashRightToLeft";
    public const string SLASH_END_R2L = "SlashEndRightToLeft";

    string currentAnimationState;

    void Update()
    {
        isGrounded = controller.isGrounded;

        // Note: Fixed typo where playerVelocityX was assigned twice
        playerVelocityX = controller.velocity.x;
        playerVelocityZ = controller.velocity.z;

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
        if (isGrounded && _PlayerVelocity.y < 0)
            _PlayerVelocity.y = -2f;
        controller.Move(_PlayerVelocity * Time.deltaTime);

        // Removed duplicate ChangeAnimationState calls here so SetAnimations() in Update() owns all animation logic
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

    private bool IsAnimationFinished(string stateName)
    {
        if (animator.IsInTransition(0)) return false;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.IsName(stateName) && stateInfo.normalizedTime >= 1f;
    }


    private void SetAnimations()
    {
        // Left-to-Right Chain
        if (currentAnimationState == SLASH_BEGIN_L2R)
        {
            if (IsAnimationFinished(SLASH_BEGIN_L2R))
            {
                ChangeAnimationState(SLASH_L2R, 0.05f);
            }
            return;
        }
        else if (currentAnimationState == SLASH_L2R)
        {
            if (IsAnimationFinished(SLASH_L2R))
            {
                // If player buffered another attack, chain immediately into R2L
                if (attackController.currentWeapon.attackInQueue)
                {
                    attackController.currentWeapon.attackInQueue = false;
                    attackController.currentWeapon.DoDamageAndSound();
                    ChangeAnimationState(SLASH_R2L, 0.05f);
                }
                else
                {
                    ChangeAnimationState(SLASH_END_L2R, 0.05f);
                }
            }
            return;
        }
        else if (currentAnimationState == SLASH_END_L2R)
        {
            if (IsAnimationFinished(SLASH_END_L2R))
            {
                Debug.Log("Animation finished: l2r");
                attackController.currentWeapon.ResetAttack();
                if (Mathf.Abs(playerVelocityX) > 0.01f || Mathf.Abs(playerVelocityZ) > 0.01f)
                {
                    ChangeAnimationState(WALK);
                }
                else
                {
                    ChangeAnimationState(IDLE);
                }
            }
            return;
        }

        // Right-to-Left Chain
        else if (currentAnimationState == SLASH_BEGIN_R2L)
        {
            if (IsAnimationFinished(SLASH_BEGIN_R2L))
            {
                ChangeAnimationState(SLASH_R2L, 0.05f);
            }
            return;
        }
        else if (currentAnimationState == SLASH_R2L)
        {
            if (IsAnimationFinished(SLASH_R2L))
            {
                // If player buffered another attack, chain immediately into L2R
                if (attackController.currentWeapon.attackInQueue)
                {
                    attackController.currentWeapon.attackInQueue = false;
                    attackController.currentWeapon.DoDamageAndSound();
                    ChangeAnimationState(SLASH_L2R, 0.05f);
                }
                else
                {
                    ChangeAnimationState(SLASH_END_R2L, 0.05f);
                }
            }
            return;
        }
        else if (currentAnimationState == SLASH_END_R2L)
        {
            if (IsAnimationFinished(SLASH_END_R2L))
            {
                Debug.Log("Animation finished: r2l");
                attackController.currentWeapon.ResetAttack();
                if (Mathf.Abs(playerVelocityX) > 0.01f || Mathf.Abs(playerVelocityZ) > 0.01f)
                {
                    ChangeAnimationState(WALK);
                }
                else
                {
                    ChangeAnimationState(IDLE);
                }
            }
            return;
        }
    }

    public void ChangeAnimationState(string newState, float transitionDuration = 0.1f)
    {
        if (newState != IDLE)
        {
            Debug.Log("New animation state: " + newState);
        }

        // Stop the same animation from interrupting itself
        if (currentAnimationState == newState) return;

        currentAnimationState = newState;
        animator.CrossFadeInFixedTime(currentAnimationState, transitionDuration, 0, 0f);
    }

    public string GetAnimationState()
    {
        return currentAnimationState;
    }

}
