using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName ="Auido/Library")]
public class Audio_Lib_SO : ScriptableObject
{

    public audiofxlibrary myLibrary;

    [System.Serializable]
public class audiofxlibrary{

    public soundfile[] allSound;


    public AudioClip GetClipFromNmae(string _data){
        foreach (var item in allSound)
        {
            if(item._name==_data)
                return item.a_clip;
        }
        return null;
    }
    public AudioClip GetClipFromNmae(AudioFIle_SO _data){
        foreach (var item in allSound)
        {
            if(item.a_file==_data)
                return item.a_clip;
        }
        return null;
    }



    [System.Serializable]
    public struct soundfile{
        public string _name;
        public AudioClip a_clip;
        public AudioFIle_SO a_file;
    }
}



}
