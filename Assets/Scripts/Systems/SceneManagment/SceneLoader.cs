using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance;

    void Awake(){
        if(instance==null)
            instance = this;
        else{
            Destroy(this);
        }
    }
    string startlocation;
    public void LoadScene(int id){
        SceneManager.LoadScene(id);

    }

    public void LoadScene(SceneDataSo data){
        SceneManager.LoadScene(data.sceneid);
        startlocation = data.startlocastion_so;
    }

    public string GetLocation{
        get => startlocation;
    }
    

}

public class SceneDataSo{
    public int sceneid;
    public string startlocastion_so;
}
