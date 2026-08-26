using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Move : MonoBehaviour
{

    [SerializeField] GameObject obj;

    Vector3 target = new Vector3(0, 0, 70);
    public bool S = false;

    void Start()
    {

    }

    public void Update()
    {
        if(S)
        {
            obj.transform.position = Vector3.Lerp(obj.transform.position, target, 0.005f);
        }
        

    }


    
}
