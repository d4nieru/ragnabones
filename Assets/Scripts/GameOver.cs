using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Transform respawnPoint;

    [SerializeField] private CheckpointEvent checkpointEvent;

    private PlayerInput playerInput;

    private CharacterController cc;
    
    private Animator animator;

    private void OnEnable()
    {
        checkpointEvent.Register(SetRespawnPoint);
    }

    private void OnDisable()
    {
        checkpointEvent.Unregister(SetRespawnPoint);
    }

    private void Start()
    {
        if (respawnPoint == null)
        {
            Debug.Log("You haven't set a respawn point !");
        }

        cc = player.GetComponent<CharacterController>();
        animator = player.GetComponentInChildren<Animator>();
        playerInput = player.GetComponent<PlayerInput>();
    }

    private void SetRespawnPoint(Transform newRespawnPoint)
    {
        respawnPoint = newRespawnPoint;
        Debug.Log($"Checkpoint set to {newRespawnPoint.name}");
    }
    public void LaunchGameOverCoroutine()
    {
        StartCoroutine(GameOverC());
    }

    private IEnumerator GameOverC()
    {
        cc.enabled = false;

        playerInput.SwitchCurrentActionMap("NoInput");

        animator.SetBool("IsDead", true);

        yield return null;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        float animationDuration = stateInfo.length / stateInfo.speed + 0.25f;

        yield return new WaitForSeconds(animationDuration);

        player.GetComponent<Health>().SetMaxHealth();

        animator.SetBool("IsDead", false);

        player.transform.position = respawnPoint.position;

        cc.enabled = true;

        playerInput.SwitchCurrentActionMap("Player");
    }
}
