using UnityEngine;
using System.Collections;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float respawnDelay = 3f;

    [SerializeField] private CheckpointEvent checkpointEvent;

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
        // Désactive le joueur
        player.SetActive(false);

        // Attente
        yield return new WaitForSeconds(respawnDelay);

        // Respawn
        player.transform.position = respawnPoint.position;
        player.SetActive(true);
    }
}
