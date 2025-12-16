using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCrystal : MonoBehaviour
{
    public SpriteRenderer mysprite;
    public int xcor, ycor;
    gridtype grid_data;
    GridsystemXY gridsystem;

    
    public void Init(GridsystemXY gridsys, int x, int y, gridtype t)
    {
      
        gridsystem = gridsys;
        SetValue(t);

    }


    //set the value of the position
    public void SetValue(gridtype Value){
        grid_data = Value;
        mysprite.sprite = Value.gridicon;
        xcor = gridsystem.getgrid_position(transform.localPosition).x;
         ycor = gridsystem.getgrid_position(transform.localPosition).y;


    } 



    //get the valuue of a particular cordinate

    public gridtype GetValue() => grid_data;


}

[System.Serializable]
    public class gridtype:Igridobj{
    public Sprite gridicon;
    public crystaltype _crystaltype;
}

public enum crystaltype{empty,red,blue,green}

