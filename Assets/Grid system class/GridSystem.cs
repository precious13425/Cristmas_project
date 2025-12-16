using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridSystem : MonoBehaviour
{
}

[System.Serializable]
public class GridsystemXY{

    public int width, height;
    public float cellsize;
    public Vector3 origin;
    List<Vector2Int> gridcells;

    public GridsystemXY(int W,int H,float size,Vector3 originpoint){
        gridcells = new List<Vector2Int>(CreateGrid(W, H, size, originpoint));
    }


    //create grid
  public  List<Vector2Int> CreateGrid(int W, int H, float size, Vector3 originpoint)
    {
        List<Vector2Int> newlist = new List<Vector2Int>();
        width = W;
        height = H;
        cellsize = size;
        origin = originpoint;


        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                newlist.Add(new Vector2Int(x, y));
            }
        }

        return newlist;
    }


    //gets the actual world v3 position of that grid cordinate
    public Vector3 getworldPosition(int x,int y){
        return new Vector3(x, y) * cellsize + origin;
    } 
    
    public Vector3 getworldPositionCenter(int x,int y){
        return getworldPosition(x, y) + new Vector3(cellsize, cellsize) * 0.5f;
    }
     public Vector3 getworldPositionCenter(Vector2Int gridcordinate){
        return getworldPosition(gridcordinate.x, gridcordinate.y);
    }

    public void getgrid_position(Vector3 position,out int x ,out int y){
        var newpos = (position - origin) / cellsize;
        x = Mathf.FloorToInt(newpos.x);
         y = Mathf.FloorToInt(newpos.y);
    }

    public Vector2Int getgrid_position(Vector3 worldposition){
        var newpos = (worldposition - origin) / cellsize;
       var x = Mathf.FloorToInt(newpos.x);
       var  y = Mathf.FloorToInt(newpos.y);

        return new Vector2Int(x, y);
    }


    public bool isvalidcordinate(Vector2Int data){
        return (data.x >= 0 && data.y >= 0 && data.x < width && data.y < height);
    }

    internal bool isvalidcordinate(Vector3 clickpos)
    {
        var newpos = getgrid_position(clickpos);
        return isvalidcordinate(newpos);
    }
}


public abstract class Igridobj{
   
   
}



