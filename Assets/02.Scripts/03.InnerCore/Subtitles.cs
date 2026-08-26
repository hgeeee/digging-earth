using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Subtitles : MonoBehaviour
{
    public GameObject subtitle1;
    public GameObject subtitle2;
    public GameObject subtitle3;
    public GameObject subtitle4;


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(subtitles());
        subtitle2.SetActive(false);
        subtitle3.SetActive(false);
        subtitle4.SetActive(false);
    }

    IEnumerator subtitles()
    {
        yield return new WaitForSeconds(5f);
        
        subtitle2.SetActive(true);
        yield return new WaitForSeconds(5f);
        
        subtitle3.SetActive(true);
        yield return new WaitForSeconds(5f);
        
        subtitle4.SetActive(true);
        yield return new WaitForSeconds(5f);
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
