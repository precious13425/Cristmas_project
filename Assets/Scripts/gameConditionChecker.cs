using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class gameConditionChecker : MonoBehaviour
{

    public MAtchLogic logic;
    public int level=1;
    public int level_multiplier = 100;
    public float timemultiplier;
    float timer;
    public UnityEvent LossWindow,WinWindow;

    //check win conditions for the game and calls relevant menues
    void Awake(){
        timer = level*timemultiplier;
    }
    void Update(){
        if(timer<=0){
            HandleLoss();
        }
        else{
            timer -= Time.deltaTime;
        }
    }

    private void HandleLoss()
    {
        LossWindow?.Invoke();
    }

    public void CheckWin(){
        if(logic){
            if(logic.points>=level*level_multiplier)
            {
                HandleWin();
            }
        }
   }

    private void HandleWin()
    {
        WinWindow?.Invoke();
    }
}
