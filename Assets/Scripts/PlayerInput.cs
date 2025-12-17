using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{

    public bool CanSelect;
    public static System.Action<Vector3> OnSelect,OnDeselect;
    private void Update() {
        if(!CanSelect)
            return;
        // Debug.Log(Helper.Get2DMousepos());

        //place holder for touch input
        if(Input.GetKeyDown(KeyCode.Mouse0)){
            //get crystal at mouse position
            OnSelect?.Invoke(Helper.Get2DMousepos());
            //change type to random
            //runloop
        }

    //place holder for touch input
        if(Input.GetKeyDown(KeyCode.Escape)){
            //get crystal at mouse position
            OnDeselect?.Invoke(Helper.Get2DMousepos());
            //change type to random
            //runloop
        }
    }


    public void SetInputState(bool newbool) => CanSelect = newbool;
}
