using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
public class faderHandler : MonoBehaviour
{

    public Image Fadescreen;
    System.Action OnNewLoad;
    [SerializeField]Color fadescreencolor;
    // Start is called before the first frame update
    void Start()
    {
        FadeOut();
        fadescreencolor = Fadescreen.color;
    }

   
   public void FadeOut(System.Action arg=null){
        Fadescreen.color =fadescreencolor;
        OnNewLoad = arg;
        Fadescreen.DOFade(0, 5).OnComplete(()=>OnNewLoad?.Invoke());
    }

    public void Fadein(System.Action arg=null){
                Fadescreen.color = Color.clear;;

        OnNewLoad = arg;
        Fadescreen.DOFade(1, 3).OnComplete(()=>OnNewLoad?.Invoke());
    }

    public void SimpleFade(bool fadein){
        if(fadein)Fadein();
        else
        FadeOut();
        
    }

    public void FadeSwitch(){
        FadeSwitch(null);
    }

     public void FadeSwitch(System.Action arg=null){
        Fadein(() =>
        {
            FadeOut();
            arg?.Invoke();
        });
    }
}
