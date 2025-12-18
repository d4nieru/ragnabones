using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
public class CameraShakeController : MonoBehaviour
{
    private CinemachineCamera virtualCamera;
    private CinemachineBasicMultiChannelPerlin perlinNoise;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineCamera>();
        perlinNoise = virtualCamera.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();

        if (perlinNoise != null)
        {
            perlinNoise.AmplitudeGain = 0f;
            perlinNoise.FrequencyGain = 0f;
        }
    }

    public void ShakeDefault()
    {
        Shake(2f, 1.2f, 0.2f);
    }

    public void Shake(float amplitude, float frequency, float duration)
    {
        if (perlinNoise == null) return;

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine(amplitude, frequency, duration));
    }

    private IEnumerator ShakeRoutine(float amplitude, float frequency, float duration)
    {
        perlinNoise.AmplitudeGain = amplitude;
        perlinNoise.FrequencyGain = frequency;

        yield return new WaitForSeconds(duration);

        perlinNoise.AmplitudeGain = 0f;
        perlinNoise.FrequencyGain = 0f;
        shakeCoroutine = null;
    }
}

