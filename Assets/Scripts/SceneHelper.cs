using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneHelper : SceneLoader
{
    public faderHandler fadehandler;
    public gameConditionChecker checker;  //set the level for new scene temporary
    public int sceneid = 0;

    //implete so to load saved level from
    //also gold

   public void CallNextScene(){
        if(checker)
            checker.SetLevel();
        fadehandler.FadeOut(() => LoadScene(sceneid));
    }

  public   void RestartScene(){
        fadehandler.FadeOut(() => LoadScene(sceneid));

    }
}
