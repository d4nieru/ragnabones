using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Controller : MonoBehaviour
{
    
    FadeInOut fade;

    void Start()
    {

        fade = FindObjectOfType<FadeInOut>();

        fade.FadeOut();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
