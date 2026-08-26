using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Scenejump : MonoBehaviour
{
    public string transferSceneName;
    // Start is called before the first frame update

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if( other.gameObject.CompareTag("s"))
        {
            Debug.Log("충돌");
            SceneManager.LoadScene("02.Main");
        }
    }

}
