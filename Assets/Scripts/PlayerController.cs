using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    // Animation
    [Header("Animation")]
    private static readonly int IsCrouching = Animator.StringToHash("IsCrouching");
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    
    // Input
    [Header("Input")]
    public InputActionReference iaMove;
    public InputActionReference iaCrouch;
    public InputActionReference iaJump;
    
    // Movement
    [Header("Movement")]
    public Rigidbody2D rb;
    public float moveSpeed = 5;
    public float jumpForce = 10;
    private Vector2 _moveInput;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new(0.8f, 0.8f);
    public LayerMask groundMask;
    private bool _bIsCrouching = false;
    private bool _bIsGrounded = false;
    private bool _bJumping = false;

    private void OnEnable()
    {
        SetupPlayerInput();
    }

    private void OnDisable()
    {
        DetachInput();
    }

    void Start()
    {
    }

    void FixedUpdate()
    {
        GroundCheck();
        MoveCharacter();
        UpdateAnimations();
    }

    private void SetupPlayerInput()
    {
        iaMove.action.Enable();
        iaCrouch.action.Enable();
        iaJump.action.Enable();

        iaMove.action.performed += Move;
        iaMove.action.canceled += Move;
        
        iaCrouch.action.performed += CrouchStart;
        iaCrouch.action.canceled += CrouchEnd;
        
        iaJump.action.performed += Jump;
    }

    private void DetachInput()
    {
        iaMove.action.performed -= Move;
        iaMove.action.canceled -= Move;
        
        iaCrouch.action.performed -= CrouchStart;
        iaCrouch.action.canceled -= CrouchEnd;
        
        iaJump.action.performed -= Jump;
        
        iaMove.action.Disable();
        iaCrouch.action.Disable();
        iaJump.action.Disable();
    }

    private void Move(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.ReadValue<Vector2>();
    }

    private void CrouchStart(InputAction.CallbackContext ctx)
    {
        _bIsCrouching = true;
    }
    
    private void CrouchEnd(InputAction.CallbackContext ctx)
    {
        _bIsCrouching = false;
    }

    private void Jump(InputAction.CallbackContext ctx)
    {
        _bJumping = true;
    }
    
    private void MoveCharacter()
    {
        rb.linearVelocityX = moveSpeed * _moveInput.x;
       
        if (_bJumping && _bIsGrounded)
        {
            _bJumping = false;
            _bIsGrounded = false;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void UpdateAnimations()
    {
        var horizontal = _moveInput.x;
        animator.SetFloat(Speed, Mathf.Abs(horizontal));
        
        spriteRenderer.flipX = horizontal switch
        {
            < 0 => true,
            > 0 => false,
            _ => false
        };
        
        animator.SetBool(IsCrouching, _bIsCrouching);
        animator.SetBool(IsGrounded, _bIsGrounded);
    }

    private void GroundCheck()
    {
        _bIsGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundMask);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        
        Gizmos.color = _bIsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
