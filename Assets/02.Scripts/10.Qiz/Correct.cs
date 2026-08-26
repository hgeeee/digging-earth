using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Correct : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Question1()
    {

            Debug.Log("정답");
        SceneManager.LoadScene("10_1.Quiz");
        
    }
    public void Question2()
    {

        Debug.Log("정답");
        SceneManager.LoadScene("10_2.Quiz");

    }
    public void Question3()
    {

        Debug.Log("정답");
        SceneManager.LoadScene("10_3.Quiz");

    }
    public void Question4()
    {

        Debug.Log("정답");
        SceneManager.LoadScene("10_4.Quiz");

    }
    public void Question5()
    {

        Debug.Log("정답");
        SceneManager.LoadScene("10_5.Quiz");

    }
    public void Question6()
    {

        Debug.Log("정답");
        SceneManager.LoadScene("01.Intro");

    }
    // Update is called once per frame
    void Update()
    {

    }
}
