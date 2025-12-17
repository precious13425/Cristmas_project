using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

//extended function of match 3 tester
public class MAtchLogic : MonoBehaviour
{

    Match3tester Basegrid;
    public GridCrystal crystalA, crystalB;
    Vector2Int apos, bpos;
    public int points = 0;
    public UnityEvent onmatchDone;
    public Effect_Handler effect_Handler;

    void Start()
    {
        Basegrid = Helper.SerchComponent<Match3tester>(transform);
        PlayerInput.OnSelect += HandleSelect;
        PlayerInput.OnDeselect += Deselect;
    }

    private void OnDisable()
    {
        PlayerInput.OnSelect -= HandleSelect;
    }

    void HandleSelect(Vector3 data_pos)
    {
        _DebugSelected(data_pos);
        if (crystalA == null)
        {
            crystalA = GetCrystal(data_pos);
            // if(crystalA!=null) apos = Basegrid.gridsystem.getgrid_position(data_pos);
        }
        else
        {
            if (crystalB == null)
            {
                crystalB = GetCrystal(data_pos);
                // if(crystalB!=null) bpos = Basegrid.gridsystem.getgrid_position(data_pos);
            }
        }


        //play select sound
        AudioFxManager.instance.PlaySound_2d(effect_Handler.selectSound);


        if (crystalA != null && crystalB != null)
        {

            StopAllCoroutines();
            StartCoroutine(CheckLoop());


        }
        //play fx select
    }


    IEnumerator CheckLoop()
    {
        yield return SwapGem(crystalA, crystalB);
        //check neigbour
        yield return Checkclosest();
        //pop all selected
        yield return PopCrystals(Same_crystal);
        //add points
        yield return Addpoints(Same_crystal);


        //make gems fall into empty slots
        yield return FalltoSlot();
        
        //CHECK WIN CONDITIONS
        onmatchDone?.Invoke();

        //fill slot
         yield return FillSlot();
        Same_crystal.Clear();
        Deselect(transform.position);
        apos = new Vector2Int(-1, -1);
        bpos = apos;
    }

    HashSet<GridCrystal> Same_crystal = new HashSet<GridCrystal>(); //gets the crystal from the same type



    IEnumerator SwapGem(GridCrystal crystalA, GridCrystal crystalB)
    {

        //catch in both destination of the visuual object move
        apos = Basegrid.gridsystem.getgrid_position(crystalA.transform.localPosition);
        bpos = Basegrid.gridsystem.getgrid_position(crystalB.transform.localPosition);


        //move the visual grid obj to newposition using tweening 
        crystalA.transform.DOLocalMove(Basegrid.gridsystem.getworldPositionCenter(bpos.x, bpos.y), 0.5f).SetEase(Ease.Linear);
        crystalB.transform.DOLocalMove(Basegrid.gridsystem.getworldPositionCenter(apos.x, apos.y), 0.5f).SetEase(Ease.Linear);
        yield return new WaitForSeconds(0.5f);

        //set the grid values at the grid array
        Basegrid.SetValue(apos.x, apos.y, crystalB);
        Basegrid.SetValue(bpos.x, bpos.y, crystalA);
        Debug.LogWarning(GetCrystal(apos.x, apos.y).GetValue()._crystaltype);
    }



    IEnumerator Checkclosest()
    {
        GridsystemXY gridsystem = Basegrid.gridsystem;

        //horizontal check
        for (int x = 0; x < gridsystem.width; x++)
        {
            for (int y = 0; y < gridsystem.height; y++)
            {
                var A = GetCrystal(x, y);
                var B = GetCrystal(x + 1, y);
                var C = GetCrystal(x + 2, y);
                if (A != null && B != null && C != null)
                {
                    if (A.GetValue() == B.GetValue() && A.GetValue() == C.GetValue())
                    {
                        Same_crystal.Add(A);
                        Same_crystal.Add(B);
                        Same_crystal.Add(C);
                    }
                }
            }
        }

       

        //Vertical check
        for (int x = 0; x < gridsystem.width; x++)
        {
            for (int y = 0; y < gridsystem.height; y++)
            {
                var A = GetCrystal(x, y);
                var B = GetCrystal(x, y + 1);
                var C = GetCrystal(x, y + 2);
                if (A != null && B != null && C != null)
                {
                    if (A.GetValue() == B.GetValue() && A.GetValue() == C.GetValue())
                    {
                        Same_crystal.Add(A);
                        Same_crystal.Add(B);
                        Same_crystal.Add(C);
                    }
                }
            }
        }

        //debuging
        if (Same_crystal.Count > 0)
            {
                Debug.LogWarning("Boom!!");
            }

        yield return null;
    }

    IEnumerator PopCrystals(HashSet<GridCrystal> data)
    {
        foreach (var crystal in data)
        {
            crystal.SetValue(Basegrid.emptygrid);

            //play fx and sound
            var gm = effect_Handler.getexplosion();
           if(gm!=null)
            gm.position = crystal.transform.position;
        }
         //play explosion  sound
        AudioFxManager.instance.PlaySound_2d(effect_Handler.explodeSound);

        yield return null;
    }

    IEnumerator Addpoints(HashSet<GridCrystal> data)
    {
        foreach (var item in Same_crystal)
        {
            points += 3;
        }
        points += 1;
        yield return null;
    }

    IEnumerator FillSlot()
    {
        yield return new WaitForSeconds(0.5f);
        Basegrid.fillslots();

    }


    IEnumerator FalltoSlot()
    {
        GridsystemXY gridsystem = Basegrid.gridsystem;
        for (int x = 0; x < gridsystem.width; x++)
        {
            for (int y = 0; y < gridsystem.height; y++)
            {
                if (Basegrid.spawnedcrystals[x, y].GetValue() == Basegrid.emptygrid)
                {
                    for (int i = y + 1; i < gridsystem.height; i++)
                    {
                        var currentYgrid = Basegrid.spawnedcrystals[x, y]; //the current empty grid
                        var nextYgrid = Basegrid.spawnedcrystals[x, i]; // the next y empty grid
                        if (nextYgrid.GetValue() != Basegrid.emptygrid)
                        {

                            //currentYgrid.transform.DOLocalMove(gridsystem.getworldPositionCenter(x, i), 0.5f).SetEase(Ease.Linear);
                            currentYgrid.transform.position = gridsystem.getworldPositionCenter(x, i);
                            nextYgrid.transform.DOLocalMove(gridsystem.getworldPositionCenter(x, y), 0.2f).SetEase(Ease.Linear);


                            //set the grid values at the grid array and breaks out of this iteration
                            Basegrid.SetValue(x, y, nextYgrid);
                            Basegrid.SetValue(x, i, currentYgrid);
                            yield return new WaitForSeconds(0.1f);
                            break;
                        }


                    }
                }
            }
        }
        yield return null;
    }


   public void Deselect(Vector3 pos)
    {
        crystalA = null;
        crystalB = null;
        //play deselect
    }

    internal GridCrystal GetCrystal(Vector3 data_pos)
    {
        var cordinatepos = Basegrid.gridsystem.getgrid_position(data_pos);
        if (Basegrid.gridsystem.isvalidcordinate(cordinatepos))
        {
            return Basegrid.spawnedcrystals[cordinatepos.x, cordinatepos.y];
        }
        return null;
    }

    internal GridCrystal GetCrystal(int x, int y)
    {
        return GetCrystal(Basegrid.gridsystem.getworldPosition(x, y));
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name=" debug the click to show in console"></param>/
    void _DebugSelected(Vector3 clickpos)
    {
        if (!Basegrid.gridsystem.isvalidcordinate(clickpos))
        {
            return;
        }
        Vector2Int cordinatepos = Basegrid.gridsystem.getgrid_position(clickpos);
        Debug.Log("isvalid" + (Basegrid.gridsystem.isvalidcordinate(cordinatepos)) + "/"
        + GetCrystal(cordinatepos.x, cordinatepos.y).GetValue()._crystaltype);
    }
}
