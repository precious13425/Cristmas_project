using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;



//base grid creator and handler
public class Match3tester : MonoBehaviour
{
    public float cellsize = 10;
    public GridsystemXY gridsystem;
    public int xrows, yrows=5;
    public Transform gridprefab;
    public gridtype[] alltypes;
   public gridtype emptygrid;  //grid data types

    public GridCrystal[,] spawnedcrystals; // visuals of the grid


    public static Match3tester instance;

    private void Awake() {
        instance = this;
    }
 
    void Start()
    {

        //initialize grid
        gridsystem = new GridsystemXY(xrows, yrows, cellsize, transform.position);
        spawnedcrystals = new GridCrystal[xrows, yrows];

    //create empty slots
        CreateEmpty();

        //randomize empty slots
        fillslots();
    }


    private void CreateEmpty()
    {
        //loop grid to spawn
        for (int x = 0; x < gridsystem.width; x++)
        {
            for (int y = 0; y < gridsystem.height; y++)
            {
                spawnedcrystals[x, y] = SpawnGridObj(x, y);
            }
        }
    }

    public void fillslots()
    {
        for (int x = 0; x < gridsystem.width; x++)
        {
            for (int y = 0; y < gridsystem.height; y++)
            {
             if (spawnedcrystals[x,y].GetValue()==emptygrid){
                    var data = alltypes[Random.Range(0, alltypes.Length)];
                    spawnedcrystals[x, y].SetValue(data);
                }
            }
        }
    }

    private GridCrystal SpawnGridObj(int x, int y)
    {
        var newobj = Instantiate(gridprefab);
        newobj.localPosition = gridsystem.getworldPositionCenter(x, y);

        
        var gridcrystal = newobj.GetComponent<GridCrystal>();
        if(gridcrystal){
            gridtype newtype = emptygrid;
            gridcrystal.Init(gridsystem, x, y, newtype);
            return gridcrystal;
        }

        return null;

    }


    

    public bool SetValue(int x,int y,GridCrystal data){
       if(gridsystem.isvalidcordinate(new Vector2Int(x,y))){
            spawnedcrystals[x, y] = data;
            return true;
        }
        return false;
    }




}
