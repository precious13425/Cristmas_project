using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{

}



#region  Timer system
public class timerSystem
{
   public static float Total_timeTick, Sec_per_tick;
    public static System.Action OnTImerStart;
    public static System.Action<float> OnTick;
    public static GameObject TimerObject;



    public static void PauseTimer(){
        if(TimerObject!=null){
            TimerObject.AddComponent<TimerModule>().pausetime();
        }
        
    }

     public static void PlayTime(){
        if(TimerObject!=null){
            TimerObject.AddComponent<TimerModule>().playtime();
        }
        
    }

    public static void CreateTimer(float totaltimer = 20, float per_sec = 3)
    {
        Total_timeTick = totaltimer;
        Sec_per_tick = per_sec;

        if(TimerObject==null){
            TimerObject = new GameObject("Timer_Module");
            TimerObject.AddComponent<TimerModule>().StartTimer();
        }
        else{
            TimerObject.GetComponent<TimerModule>().ResetTime();
        }
    }

    internal static void Unregister(Action<float> tryTick)
    {
        OnTick -= tryTick;
    }

    internal static void Register(Action<float> tryTick)
    {
        OnTick += tryTick;
    }
    public static void ClearEvent()
    {
        OnTImerStart = null;
        OnTick = null;
    }
    public class TimerModule:MonoBehaviour
    {
        public bool isrunnig;
        [SerializeField] float timer, ticker;

        public void StartTimer()
        {
            OnTImerStart?.Invoke();
            timer = 0;
            ticker = 0;
            isrunnig = true;
           // Debug.Log("Time started");
        }
        /// <summary>
        /// Update is called every frame, if the MonoBehaviour is enabled.
        /// </summary>
        void Update()
        {
            Tick();
          //  Debug.Log("Time is runnig");

        }

        public void Tick()
        {
            if (!isrunnig)
                return;

            timer += Time.deltaTime;
            if (timer >= Sec_per_tick)
            {
                timer -= Sec_per_tick;
                ticker++;
                OnTick?.Invoke(ticker);
                        //   Debug.Log("Time ticked"+ticker);

                //check timer end
                if (ticker >= Total_timeTick)
                    StopTimer();
            }
        }

        internal void ResetTime()
        {
            ClearEvent();
            StartTimer();
        }

        private void StopTimer()
        {
            isrunnig = false;
            timer = 0;
            ticker = 0;
           // Debug.Log("Time ended");

        }

       public void playtime() => isrunnig = true;
      public  void pausetime() => isrunnig = false;



    }


}
#endregion

[Serializable]
public class ResourcePool{
   [SerializeField] float MaxValue;
    [SerializeField]float curval;
    public System.Action<float> OnResourceAdd,OnPercentageChange, OnResourceReduced, OnEmpty;
   
     void Init(float Value){
        MaxValue = Value;
        curval = 0;
       
    }

    public ResourcePool(float maxval,bool isfull=false){
        if(isfull){
            Init(maxval);
             FillResource();
        }
        else{
            Init(maxval);
            EmptyResource();
        }
    }

    public float CurVal{
        get => curval;
        private set{
            bool isdamaged = value < curval;
            curval = Mathf.Clamp(value, 0, MaxValue);
            
            if(isdamaged){
                OnResourceReduced?.Invoke(CurVal);
            }
            else{
                OnResourceAdd?.Invoke(CurVal);
            }

            OnPercentageChange?.Invoke(Percenval);
            if(Isempty)
                OnEmpty?.Invoke(CurVal);
        }
    }

    public float Percenval{
        get => CurVal / MaxValue;
    }

    public void AddResource(float newval) => CurVal += newval;
    public void RemoveResource(float newval) => CurVal -= newval;
    public void EmptyResource() => CurVal = 0;
    public void FillResource() => CurVal +=MaxValue;

    
    public (bool h_hasenought,float amount_left) HasEnough(float tryval){
        bool e_bool = curval >= tryval;
        float amountleft = curval - tryval;
        amountleft = Mathf.Clamp(amountleft, 0, float.MaxValue);
        return (e_bool, amountleft);
    }

    public float GetMaxValue => MaxValue;
    public bool Isempty => CurVal <= 0;
    public bool Isfull => CurVal >= MaxValue;



}

[System.Serializable]
public class Resource_Counter{

    [SerializeField]float curval;
    public System.Action<float> OnValueChanged,onPercentageChange;
    public void Init(){
        EmptyResource();
    }

    public float CurVal{
        get => curval;
        private set{
            curval = value;
            OnValueChanged?.Invoke(CurVal);
            
        }
    }

    public void AddResource(float newval=1) => CurVal += newval;
    public void RemoveResource(float newval=1) => CurVal -= newval;
    public void EmptyResource() => CurVal = 0;

    
    public (bool h_hasenought,float amount_left) HasEnough(float tryval){
        bool e_bool = curval >= tryval;
        float amountleft = curval - tryval;
        return (e_bool, amountleft);
    }

    public bool Isempty => CurVal <= 0;



}





#region  Scenemanager
    [System.Serializable]
    public class SceneLevel{
    public int sceneid;
    [SerializeField] Transform Spawn_point;

    [SerializeField] SceneConnector myconnector;

    public SceneLevel(int sceneid,SceneConnector connector,Transform newpoint=null){
        this.sceneid = sceneid;
        myconnector = connector;
        Spawn_point = newpoint;
    }


    public void CallOnStart(){
        if(SceneConnector.currentconnector=myconnector){
            //do some loadinf shit
            Debug.Log("scene is mine");
            
        }
    }

    public void LoadScene(){
        SceneManager.LoadScene(sceneid);
        SceneConnector.currentconnector = myconnector;
    }

    internal void Rerun()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

    public class SceneConnector:ScriptableObject{
    public static SceneConnector currentconnector;

    
    }
#endregion 