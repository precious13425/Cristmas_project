using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;


//this controls the check for win and loss condition
//this contains the ui handler sc

public class gameConditionChecker : MonoBehaviour
{

    public MAtchLogic logic;
    public int level=1;
    public int level_multiplier = 100;
    public float timemultiplier;
    float timer;  //timer countdown to the game end
    float pointToLevel;

    [Space]
    [Header("UI Variables")]
    [SerializeField] Image timebar;
    [SerializeField] TMP_Text cointext,LevelText;



    public UnityEvent LossWindow,WinWindow;

   
   
    //check win conditions for the game and calls relevant menues
    void Awake(){
        SetLevel(1);
    }

    void Start(){
        UpdateUi();
        timebar.fillAmount = 1;
        LevelText.text = $"Level {level}";
    }


    public void SetLevel(float arg){
        level =(int) arg;
        timer = level*timemultiplier;
        pointToLevel = level*level_multiplier;
    }

    public void SetLevel(){
        SetLevel(level++);
    }
    void Update(){
        if(timer<=0){
            HandleLoss();
        }
        else{
            timer -= Time.deltaTime;

            //show ui
             timebar.fillAmount =timebar!=null? timer / (level * timemultiplier):0;
        }

    }



    private void HandleLoss()
    {
        LossWindow?.Invoke();
    }

    public void CheckWin(){
        UpdateUi();
        if(logic){
            if(logic.points>=pointToLevel)
            {
                HandleWin();
            }
        }
   }

    private void HandleWin()
    {
        WinWindow?.Invoke();
    }

    void UpdateUi(){
       cointext.text=$"{logic.points} /{pointToLevel}";
    }



}
