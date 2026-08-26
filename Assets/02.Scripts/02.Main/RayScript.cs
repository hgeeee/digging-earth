using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RayScript : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100.0f))
        {
            if (hit.collider.gameObject.tag == "S")
            {
                if (Input.GetMouseButton(0))
                {
                    Debug.Log("S");
                    SceneManager.LoadScene("12");
                }
            }
        }
    }
}
