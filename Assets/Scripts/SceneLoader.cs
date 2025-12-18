using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using UnityEngine.Events;

public class SceneLoader : MonoBehaviour
{

    [SerializeField] private string sceneName;

    FadeInOut fade;

    public UnityEvent OnSceneLoad;

    void Start()
    {
        fade = FindObjectOfType<FadeInOut>();
    }

    public IEnumerator ChangeScene()
    {
        fade.FadeIn();
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneName);
    }
   private void OnTriggerEnter(Collider collision)
   {
      if (collision.CompareTag("Player"))
        {
            StartCoroutine(ChangeScene());
            OnSceneLoad.Invoke();
        }
   }

}
