using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiFaceCam : MonoBehaviour
{
    Camera maincam;

void OnEnable(){
        maincam = Camera.main;
    }
    // Update is called once per frame
    void Update()
    {
        if(maincam)
            transform.LookAt(maincam.transform);
    }
}
