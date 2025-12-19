using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController_SendMessages_Dash : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Look")]
    [SerializeField] private Transform cameraPitchTarget; // Camera ou pivot enfant
    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private bool invertY = false;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.18f;
    [SerializeField] private float dashCooldown = 0.6f;
    [SerializeField] private bool dashUsesMoveDirection = true; // si pas d'input, dash forward

    [Header("Optional")]
    [SerializeField] private bool lockCursor = true;

    private CharacterController cc;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float pitch;

    private bool isDashing;
    private float nextDashTime;

    private void Reset()
    {
        var cam = GetComponentInChildren<Camera>();
        if (cam != null) cameraPitchTarget = cam.transform;
    }

    private void Awake()
    {
        cc = GetComponent<CharacterController>();

        if (cameraPitchTarget == null)
        {
            var cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraPitchTarget = cam.transform;
        }

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        LookUpdate();
        if (!isDashing)
            MoveUpdate();
    }

    private void MoveUpdate()
    {
        Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y);
        dir = transform.TransformDirection(dir);
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        cc.SimpleMove(dir * moveSpeed);
    }

    private void LookUpdate()
    {
        float yaw = lookInput.x * lookSensitivity;
        float y = lookInput.y * lookSensitivity * (invertY ? 1f : -1f);

        transform.Rotate(0f, yaw, 0f);

        if (cameraPitchTarget != null)
        {
            pitch = Mathf.Clamp(pitch + y, minPitch, maxPitch);
            cameraPitchTarget.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }
    }

    private IEnumerator DashRoutine(Vector3 dashDir)
    {
        isDashing = true;

        float t = 0f;
        while (t < dashDuration)
        {
            // Move() = déplacement instantané (contrairement à SimpleMove)
            cc.Move(dashDir * dashSpeed * Time.deltaTime);
            t += Time.deltaTime;
            
            yield return null;
        }

        isDashing = false;
    }

    // ===== SEND MESSAGES (nom des actions => OnMove/OnLook/OnDash) =====
    public void OnMove(InputValue value) => moveInput = value.Get<Vector2>();
    public void OnLook(InputValue value) => lookInput = value.Get<Vector2>();

    public void OnDash(InputValue value)
    {
        // Button : value.isPressed fonctionne, mais on peut juste déclencher à l'appui
        if (!value.isPressed) return;
        if (Time.time < nextDashTime) return;
        if (isDashing) return;

        nextDashTime = Time.time + dashCooldown;

        Vector3 dashDir;

        if (dashUsesMoveDirection && moveInput.sqrMagnitude > 0.01f)
        {
            dashDir = new Vector3(moveInput.x, 0f, moveInput.y);
            dashDir = transform.TransformDirection(dashDir).normalized;
        }
        else
        {
            dashDir = transform.forward; // dash vers l'avant si pas d'input
        }

        StartCoroutine(DashRoutine(dashDir));
    }
}
