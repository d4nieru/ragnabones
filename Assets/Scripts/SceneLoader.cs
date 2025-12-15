using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{

    FadeInOut fade;

    void Start()
    {
        fade = FindFirstObjectByType<FadeInOut>();
    }

    public IEnumerator ChangeScene()
    {
        fade.FadeIn();
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Dungeon");
    }
   private void OnTriggerEnter(Collider collision)
   {
      if (collision.CompareTag("Player"))
        {
            StartCoroutine(ChangeScene());
        }
   }

}
