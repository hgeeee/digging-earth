using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Btn_Control : MonoBehaviour
{
    Separation sep;
    GameObject innercore;
    GameObject outercore;
    GameObject mantle;
    GameObject crust;
    GameObject c_outercore;
    GameObject c_mantle;
    GameObject c_crust;

    void Start()
    {
        innercore = GameObject.Find("InnerCore");
        sep = innercore.GetComponent<Separation>();
        outercore = GameObject.Find("OuterCore");
        sep = innercore.GetComponent<Separation>();
        mantle = GameObject.Find("Mantle");
        sep = innercore.GetComponent<Separation>();
        crust = GameObject.Find("Crust");
        sep = innercore.GetComponent<Separation>();
        c_outercore = GameObject.Find("C_OuterCore");
        sep = innercore.GetComponent<Separation>();
        c_mantle = GameObject.Find("C_Mantle");
        sep = innercore.GetComponent<Separation>();
        c_crust = GameObject.Find("C_Crust");
        sep = innercore.GetComponent<Separation>();
    }

    public void S()
    {
        sep.S = true;
        sep.NS = false;
    }
    public void NS()
    {
        sep.NS = true;
        sep.S = false;
    }
}
