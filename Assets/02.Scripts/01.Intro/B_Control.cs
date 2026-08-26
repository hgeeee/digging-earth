using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B_Control : MonoBehaviour
{
    Move move;
    GameObject B_Start;
    public GameObject destroyObject;
    public GameObject destroyObject2;


    void Start()
    {
        B_Start = GameObject.Find("EarthQuarters");
        move = B_Start.GetComponent<Move>();
    }

    public void M_Move()
    {
        move.S = true;

        Destroy(destroyObject);
        Destroy(destroyObject2);
    }
}
