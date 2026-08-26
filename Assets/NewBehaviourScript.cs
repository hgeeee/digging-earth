using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    Vector3 start = new Vector3(0, 0, 0);
    Vector3 destination = new Vector3(0, 0, -2);

    void Update()
    {
        transform.position =
            Vector3.MoveTowards(start, destination, 1f);
    }

}