using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Handler : MonoBehaviour
{
    public AudioFIle_SO selectSound, explodeSound, GameEnd;
    public Transform  explodeFx;

    internal Transform getexplosion()
    {
        if(explodeFx)
            return GameObject.Instantiate(explodeFx).transform;

        return null;
    }
}
