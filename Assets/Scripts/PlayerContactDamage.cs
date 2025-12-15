using UnityEngine;

public class PlayerContactDamage : MonoBehaviour
{
    public int contactDamage = 10;
    public string enemyTag = "Enemy";

    private void OnCollisionEnter(Collision collision) => HandleContact(collision.gameObject);
    private void OnTriggerEnter(Collider other) => HandleContact(other.gameObject);
    private void OnControllerColliderHit(ControllerColliderHit hit) => HandleContact(hit.gameObject);

    private void HandleContact(GameObject other)
    {
        if (!gameObject.CompareTag("Player")) return;
        if (!other.CompareTag(enemyTag)) return;

        var myHealth = GetComponent<Health>();
        var theirHealth = other.GetComponent<Health>();

        if (theirHealth != null)
        {
            theirHealth.TakeDamage(contactDamage);
            Debug.Log($"{other.name} took {contactDamage} damage from contact with {name}");
        }

        if (myHealth != null)
        {
            myHealth.TakeDamage(contactDamage);
            Debug.Log($"{name} took {contactDamage} damage from contact with {other.name}");
        }
    }
}