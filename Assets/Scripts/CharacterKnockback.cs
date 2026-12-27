using UnityEngine;

//[RequireComponent(typeof(CharacterController))]
public class CharacterKnockback : MonoBehaviour, IKnockbackable
{
    private float knockbackDecay = 20f;

    private CharacterController controller;
    private Vector3 knockbackVelocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (controller == null)
            return;

        if (!controller.enabled)
            return;

        if (knockbackVelocity.magnitude > 0.01f)
        {
            controller.Move(knockbackVelocity * Time.deltaTime);
            knockbackVelocity = Vector3.MoveTowards(
                knockbackVelocity,
                Vector3.zero,
                knockbackDecay * Time.deltaTime
            );
        }
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        direction.y = 0f; // pas de projection verticale
        knockbackVelocity = direction.normalized * force;
    }
}
