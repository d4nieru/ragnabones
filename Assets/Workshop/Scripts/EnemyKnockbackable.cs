using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyKnockbackable : MonoBehaviour, IKnockbackable
{
    //[SerializeField] Rigidbody rb;
    [SerializeField] NavMeshAgent navMeshAgent;
    [SerializeField] float knockbackDuration = 1f;
    [SerializeField] float knockbackFactor = 1f;
    Coroutine currentCoroutine;

    public void ApplyKnockback(Vector3 direction, float force)
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        Debug.Log("AOOOOOOOOLIIII");
        currentCoroutine = StartCoroutine(knockbackRoutine(direction, force));
    }

    private IEnumerator knockbackRoutine(Vector3 direction, float force)
    {
        float timer = 0f;

        while (timer <= knockbackDuration)
        {
            Debug.Log("NORRMRRMAAALMEEENT");
            navMeshAgent.Move(direction.normalized * knockbackFactor * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        currentCoroutine = null;
    }
}
