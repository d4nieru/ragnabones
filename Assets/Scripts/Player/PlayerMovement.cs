using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference dashAction;

    [Header("Movement")]
    private float moveSpeed = 4.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Dash")]
    private float dashSpeed = 9f;
    [SerializeField] private float dashDuration = 0.2f;
    private float dashCooldown = 1.25f;

    [SerializeField] private Animator animator;

    //[SerializeField] private float footstepInterval = 0.5f;

    //private float footstepTimer;

    //[SerializeField] private AudioClip footstep;

    //private AudioSource audioSource;

    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector3 dashDirection;

    private CharacterController controller;
    private Vector3 velocity;

    private Vector3 lastMoveDir = Vector3.forward;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        //audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        dashAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        dashAction.action.Disable();
    }

    private void Update()
    {
        // Lecture de l'input (Vector2 venant du clavier ou gamepad)
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // Bloque l'input pendant le dash
        if (isDashing)
        {
            input = Vector2.zero;
        }

        Vector3 move = new Vector3(input.x, 0f, input.y);
        move = Quaternion.Euler(0, 45f, 0) * move;

        bool isMoving = move.sqrMagnitude > 0.001f;

        if (isDashing)
        {
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsDashing", true);
        }
        else
        {
            animator.SetBool("IsRunning", isMoving);
            animator.SetBool("IsDashing", false);
        }

        // Rotation du visuel
        if (move.sqrMagnitude > 0.01f)
        {
            lastMoveDir = move;
        }

        Quaternion targetRotation = Quaternion.LookRotation(lastMoveDir);
        transform.rotation = targetRotation;

        // Logique du timer de dash
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Déclenchement du dash
        if (dashAction.action.WasPressedThisFrame() && !isDashing && dashCooldownTimer <= 0f)
        {
            if (move.sqrMagnitude > 0.01f)
            {
                dashDirection = move.normalized;
            }
            else
            {
                dashDirection = transform.forward;
            }

            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
        }

        // Si le joueur est en plein dash
        if (isDashing)
        {
            controller.Move(dashDirection * dashSpeed * Time.deltaTime);

            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
        else
        {
            // Mouvement normal
            if (!controller.enabled) return;

            controller.Move(move * moveSpeed * Time.deltaTime);

            //if (footstep != null)
            //{
            //    PlayFootstep(isMoving);
            //}
        }

        // Gravité
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    ////private void PlayFootstep(bool isMoving)
    ////{
    ////    if (!isMoving)
    ////    {
    ////        footstepTimer = 0f;
    ////        return;
    ////    }

    ////    footstepTimer -= Time.deltaTime;

    ////    if (footstepTimer <= 0f)
    ////    {
    ////        audioSource.PlayOneShot(footstep);
    ////        footstepTimer = footstepInterval;
    ////    }
    ////}

}
