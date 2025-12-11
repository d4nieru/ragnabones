using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeInOut : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeSpeed = 2f;
    public bool persistAcrossScenes = true;

    void Awake()
    {
        if (persistAcrossScenes)
            DontDestroyOnLoad(gameObject);

        if (canvasGroup == null)
            canvasGroup = GetComponentInChildren<CanvasGroup>();
        if (canvasGroup != null && canvasGroup.alpha > 1f) canvasGroup.alpha = 1f;
    }

    IEnumerator FadeTo(float target)
    {
        if (canvasGroup == null) yield break;
        while (!Mathf.Approximately(canvasGroup.alpha, target))
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, target, fadeSpeed * Time.deltaTime);
            yield return null;
        }
    }

    public void FadeIn()
    {
        StartCoroutine(FadeTo(1f));
    }

    public void FadeOut()
    {
        StartCoroutine(FadeTo(0f));
    }

    public IEnumerator FadeInRoutine()
    {
        yield return StartCoroutine(FadeTo(1f));
    }
    
    public IEnumerator FadeOutRoutine()
    {
        yield return StartCoroutine(FadeTo(0f));
    }

    public void StartReload()
    {
        StartCoroutine(ReloadSceneCoroutine());
    }

    IEnumerator ReloadSceneCoroutine()
    {
        yield return StartCoroutine(FadeTo(1f));

        var op = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        while (!op.isDone)
            yield return null;

        yield return null;

        yield return StartCoroutine(FadeTo(0f));
    }
}
