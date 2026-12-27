using UnityEngine;
using UnityEngine.Events;

public class AnimationEventDispatcher : MonoBehaviour
{
    [SerializeField] private UnityEvent onBossWalk;
    [SerializeField] private UnityEvent onBossAttack;
    [SerializeField] private UnityEvent onEnemyWalk;
    [SerializeField] private UnityEvent onEnemyAttack;
    [SerializeField] private UnityEvent onPlayerWalk;
    [SerializeField] private UnityEvent onPlayerAttack;
    [SerializeField] private UnityEvent onPlayerSecondAttack;
    [SerializeField] private UnityEvent onPlayerDash;

    public void BossWalk()
    {
        onBossWalk?.Invoke();
    }

    public void BossAttack()
    {
        onBossAttack?.Invoke();
    }
    public void EnemyWalk()
    {
        onEnemyWalk?.Invoke();
    }

    public void EnemyAttack()
    {
        onEnemyAttack?.Invoke();
    }

    public void PlayerWalk()
    {
        onPlayerWalk?.Invoke();
    }

    public void PlayerAttack()
    {
        onPlayerAttack?.Invoke();
    }

    public void PlayerSecondAttack()
    {
        onPlayerSecondAttack?.Invoke();
    }

    public void PlayerSlide()
    {
        onPlayerDash?.Invoke();
    }
}
