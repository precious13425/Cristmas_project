using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
   
    public static MusicManager instance;
    public MusicLiberary soundLibrary;
    public AudioSource _mysource;
    public float fade_duration=1;
    Coroutine musicfade;
    public System.Action OnFadeComplete;



    void Awake(){
        if(instance==null){
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
            else{
        Destroy(gameObject);

        }
    }

    public bool testbool;
    public int id_sound;
    void Update(){
        if(testbool){
            testbool = false;
            Play_Music(soundLibrary.allSound[id_sound]._name);
            
        }
    }

    public void Play_Music(string cname,System.Action arg=null){
        OnFadeComplete = arg;
        if(musicfade!=null)
            StopCoroutine(musicfade);
        var tclip=soundLibrary.GetClipFromNmae(cname);
        musicfade = StartCoroutine(PlaySound(tclip, fade_duration));
    }

    IEnumerator PlaySound(AudioClip a_clip,float duration=2f){

        //fade out sound
        float timer = 0;
        while(timer<1){
            timer += Time.deltaTime / duration;
            _mysource.volume = Mathf.Lerp(1,0,timer);
            yield return null;
        }

        //assign new clip to audiosource
        _mysource.clip = a_clip;
        _mysource.Play();
        OnFadeComplete?.Invoke();

        //fade in new sound
        timer = 0;
        while(timer<1){
           timer += Time.deltaTime / duration;
            _mysource.volume = Mathf.Lerp(0,1,timer);
            yield return null;
        }

    }

}

[System.Serializable]
public class MusicLiberary{

    public soundfile[] allSound;

    public AudioClip GetClipFromNmae(string _data){
        foreach (var item in allSound)
        {
            if(item._name==_data)
                return item.a_clip;
        }
        return null;
    }


    [System.Serializable]
    public struct soundfile{
        public string _name;
        public AudioClip a_clip;
    }
}
