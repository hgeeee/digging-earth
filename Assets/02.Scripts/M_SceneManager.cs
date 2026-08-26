using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class M_SceneManager : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if(Physics.Raycast(ray,out hit,500.0f))
        {
            if(hit.collider.gameObject.tag == "InnerCore")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("03.InnerCore");
                    SceneManager.LoadScene("03.InnerCore");
                }
            }
            if(hit.collider.gameObject.tag == "OuterCore")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("04.OuterCore");
                    SceneManager.LoadScene("04.OuterCore");
                }
            }
            if(hit.collider.gameObject.tag == "Mantle")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("05.Mantle");
                    SceneManager.LoadScene("05.Mantle");
                }
            }
            if(hit.collider.gameObject.tag == "CCrust")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("06.CCrust");
                    SceneManager.LoadScene("06.CCrust");
                }
            }
            if(hit.collider.gameObject.tag == "Crust")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("07.Crust");
                    SceneManager.LoadScene("07.Curst");
                }
            }
            if(hit.collider.gameObject.tag == "Volcano")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("08.Volcano");
                    SceneManager.LoadScene("08.Volcano");
                }
            }
            if(hit.collider.gameObject.tag == "Drilling")
            {
                if(Input.GetMouseButton(0))
                {
                    Debug.Log("09.Drilling");
                    SceneManager.LoadScene("09.Drilling");
                }
            }
        }
    }
}
