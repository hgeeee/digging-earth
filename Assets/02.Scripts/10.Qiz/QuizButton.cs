using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizButton : MonoBehaviour
{
    // Start is called before the first frame update
    public void QuizSceneChange()
    {
        SceneManager.LoadScene("10.Quiz");
    }
}
