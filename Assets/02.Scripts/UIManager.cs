using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
    public void R_Main()
    {
        SceneManager.LoadScene("02-1.Main");
    }
    public void R_Crust()
    {
        SceneManager.LoadScene("07.Crust");
    }
}
