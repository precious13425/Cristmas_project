using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Ui_FillControl : MonoBehaviour
{
    public GameObject Parentobj;
    public Image Barimage;
    public Slider sliderbar;
    public TMP_Text use_text;



    public void HandleFill(float newval){
        if(sliderbar)sliderbar.value = newval;
        if(Barimage)Barimage.fillAmount = newval;
        if(Parentobj)
            Parentobj.SetActive(newval > 0);
    }

    public void HandleText(string data){
    if(use_text)use_text.text = data;
    }
    
    public void HandleImage(Sprite data){
    if(Barimage)Barimage.sprite = data;
    }
    
}
