using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Separation : MonoBehaviour
{
    [SerializeField] GameObject innercore;
    [SerializeField] GameObject outercore;
    [SerializeField] GameObject mantle;
    [SerializeField] GameObject crust;
    [SerializeField] GameObject c_outercore;
    [SerializeField] GameObject c_mantle;
    [SerializeField] GameObject c_crust;

    // 분리된 위치
    Vector3 target_s_0 = new Vector3(0,0,3);
    Vector3 target_s_1 = new Vector3(1f,0,3);
    Vector3 target_s_2 = new Vector3(2.5f,0,3);
    Vector3 target_s_3 = new Vector3(7,0,3);
    Vector3 target_s_4 = new Vector3(-3.5f,0,3);

    // 합체된 위치
    Vector3 target_ns = new Vector3(0,0,3);

    public bool S = false;
    public bool NS = false;

    void Start()
    {
        
    }

    void Update()
    {
        if(S)
        {
            innercore.transform.position = Vector3.Lerp(innercore.transform.position, target_s_0, 0.025f);
            outercore.transform.position = Vector3.Lerp(outercore.transform.position, target_s_1, 0.025f);
            mantle.transform.position = Vector3.Lerp(mantle.transform.position, target_s_2, 0.025f);
            crust.transform.position = Vector3.Lerp(crust.transform.position, target_s_3, 0.025f);
            c_outercore.transform.position = Vector3.Lerp(c_outercore.transform.position, target_s_4, 0.025f);
            c_mantle.transform.position = Vector3.Lerp(c_mantle.transform.position, target_s_4, 0.025f);
            c_crust.transform.position = Vector3.Lerp(c_crust.transform.position, target_s_4, 0.025f);
        }

        if(NS)
        {
            innercore.transform.position = Vector3.Lerp(innercore.transform.position, target_ns, 0.025f);
            outercore.transform.position = Vector3.Lerp(outercore.transform.position, target_ns, 0.025f);
            mantle.transform.position = Vector3.Lerp(mantle.transform.position, target_ns, 0.05f);
            crust.transform.position = Vector3.Lerp(crust.transform.position, target_ns, 0.025f);
            c_outercore.transform.position = Vector3.Lerp(c_outercore.transform.position, target_ns, 0.025f);
            c_mantle.transform.position = Vector3.Lerp(c_mantle.transform.position, target_ns, 0.025f);
            c_crust.transform.position = Vector3.Lerp(c_crust.transform.position, target_ns, 0.025f);
        }
    }
}
