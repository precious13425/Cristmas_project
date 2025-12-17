using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioFxManager : MonoBehaviour
{
    public Audio_Lib_SO Library_SO;
    Audio_Lib_SO.audiofxlibrary soundLibrary;
    public static AudioFxManager instance;
    public AudioSource _mysource;

    void Awake(){
         if(instance==null){
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
            else{
        Destroy(gameObject);

        }

        if(Library_SO){
            soundLibrary = Library_SO.myLibrary;
        }
    }

    public bool testbool;
    public int id_sound;
    void Update(){
        if(testbool){
            testbool = false;
            PlaySound_2d(soundLibrary.allSound[id_sound]._name);
        }
    }

    public void PlaySound_2d(AudioClip _clip,Vector3 point){
       _mysource.pitch = Random.Range(0.7f, 1.1f);
        _mysource.PlayOneShot(_clip);
    
    }

   
    public void PlaySound_2d(string cname){
        _mysource.pitch = Random.Range(0.7f, 1.1f);
        _mysource.PlayOneShot(soundLibrary.GetClipFromNmae(cname));
    }

     public void PlaySound_2d(AudioFIle_SO cname){
        if(cname==null)
            return;
            
        _mysource.pitch = Random.Range(0.7f, 1.1f);
        _mysource.PlayOneShot(soundLibrary.GetClipFromNmae(cname));
    }

}

