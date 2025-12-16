using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class JafarUtilities 
{
   
   #region  Randomdir

   public static Vector3 GetRandomDir(){
        Vector3 retvel = Vector3.zero;
        float x = Random.Range(1, 1f);
        float z = Random.Range(-1, 1f);
        retvel = new Vector3(x, 0, z).normalized;
        return retvel;
    }
   
    public static Vector2 GetRandomDir2D(){
        Vector2 retvel = Vector2.zero;
        float x = Random.Range(1, 1f);
        float y = Random.Range(-1, 1f);
        retvel = new Vector2(x, y).normalized;
        return retvel;
    }
 
 /// <summary>
    /// Returns a random 2D point within a given radius range around a position.
    /// </summary>
    public static Vector2 GetRandomPointInRange2D(Vector2 position, float Radius)
    {
        Vector2 dir = GetRandomDirection2D();
        return position + dir * Radius;
    }
   #endregion


#region  Get Vector From ANagle 2D




    
    /// <summary>
    /// Returns a random 2D direction vector (unit length).
    /// </summary>
    public static Vector2 GetRandomDirection2D()
    {
        float angle = Random.Range(0f, 360f);
        return GetVectorFromAngle2D(angle);

    }

   
/// <summary>
    /// Returns a 2D direction vector from an angle (in degrees).
    /// 0° points right, increasing counterclockwise.
    /// </summary>
    public static Vector2 GetVectorFromAngle2D(float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

#endregion

    
   #region  GetAngles From Vector

    /// <summary>
    /// Returns an angle (in degrees) from a 2D direction vector.
    /// 0° points right (Vector2.right), increasing counterclockwise.
    /// </summary>
    public static float GetAngleFromVector2D(Vector2 dir)
    {
        dir.Normalize();
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;
        return angle;
    }


    /// <summary>
    /// Returns a Y-axis rotation angle (in degrees) from a 3D direction vector.
    /// 0° faces forward (Vector3.forward), increasing clockwise.
    /// </summary>
    public static float GetYAngleFromVector3D(Vector3 dir)
    {
        dir.y = 0;
        dir.Normalize();
        float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;
        return angle;
    }
    
#endregion
    



#region  Get Vector From angle 3D

 /// <summary>
    /// Returns a random 3D point on the XZ plane within a given distance range.
    /// </summary>
    public static Vector3 GetRandomPointInRange3D_Y(Vector3 position, float Radius)
    {
        Vector3 dir = GetRandomDirection3D_Y();
        return position + dir * Radius;
    }


 /// <summary>
    /// Returns a random 3D direction on the XZ plane (unit length).
    /// </summary>
    public static Vector3 GetRandomDirection3D_Y()
    {
        float angle = Random.Range(0f, 360f);
       return GetVectorFromYAngle3D(angle);
       // float rad = angle * Mathf.Deg2Rad;
       // return new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
    }

   
    /// <summary>
    /// Returns a 3D direction vector (XZ plane) from a Y rotation angle (in degrees).
    /// </summary>
    public static Vector3 GetVectorFromYAngle3D(float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
    }


 #endregion



#region  Physic check get_vector

    /// <summary>
    /// Returns a random valid point within a radius range around a position,
    /// avoiding obstacles via Physics2D.Raycast.
    /// </summary>
    public static Vector2 GetRandomPointInRange2D_Physic(Vector2 position, float minRadius, float maxRadius, LayerMask obstacleMask)
    {
        const int maxTries = 10;

        for (int i = 0; i < maxTries; i++)
        {
            // Pick random direction and distance
            float angle = Random.Range(0f, 360f);
            float rad = angle * Mathf.Deg2Rad;
            float distance = Random.Range(minRadius, maxRadius);

            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            // Check for obstacle
            RaycastHit2D hit = Physics2D.Raycast(position, dir, distance, obstacleMask);

            if (hit.collider == null)
            {
                // Free space
                return position + dir * distance;
            }
            else
            {
                // Stop before obstacle
                return hit.point - dir * 0.1f; // small offset from wall
            }
        }

        // Fallback: return same position if no valid found
        return position;
    }

    
    /// <summary>
    /// Returns a random valid point on the XZ plane around a position,
    /// avoiding obstacles using Physics.Raycast.
    /// </summary>
    public static Vector3 GetRandomPointInRange3D_Y_physic(Vector3 position, float minRadius, float maxRadius, LayerMask obstacleMask)
    {
        const int maxTries = 10;

        for (int i = 0; i < maxTries; i++)
        {
            float angle = Random.Range(0f, 360f);
            float rad = angle * Mathf.Deg2Rad;
            float distance = Random.Range(minRadius, maxRadius);

            Vector3 dir = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));

            // Perform a raycast at character height or slightly above ground
            Vector3 rayStart = position + Vector3.up * 0.5f;
            Ray ray = new Ray(rayStart, dir);

            if (Physics.Raycast(ray, out RaycastHit hit, distance, obstacleMask))
            {
                // Hit something — pick a point just before impact
                return hit.point - dir * 0.2f;
            }
            else
            {
                // No obstacle — return open point
                return position + dir * distance;
            }
        }

        // No valid found
        return position;
    }

   
#endregion


}



public static class Helper
{


    public static Tcomponent SerchComponent<Tcomponent>(Transform baseObj)
    {

        Tcomponent tryval = baseObj.GetComponent<Tcomponent>(); //serch body
        if (tryval != null)
            return tryval;

        tryval = baseObj.GetComponentInChildren<Tcomponent>(); //serch children
        if (tryval != null)
            return tryval;

        tryval = baseObj.GetComponentInParent<Tcomponent>(); //serch parent
        if (tryval != null)
            return tryval;


        return default(Tcomponent); //return default
    }


#region  delayed active
    public static Transform dummytransform;
    internal static void SetActive(GameObject gameObject, bool v1, int v2)
    {
        if (dummytransform == null)
        {
            var newobj = new GameObject("tempd", typeof(dummyclass), typeof(Rigidbody));
            dummytransform = newobj.transform;
        }
        dummytransform.GetComponent<dummyclass>().StartCoroutine(Disableobject(gameObject, v1, v2));
    }

    private static IEnumerator Disableobject(GameObject _tempobj, bool newstate, float waittime)
    {

        yield return new WaitForSeconds(waittime);
        if (_tempobj)
            _tempobj.SetActive(newstate);
    }

    public class dummyclass : MonoBehaviour
    {

    }


#endregion

#region  Mouse 2D note works only on othographic camera
    public static Vector3 Get2DMousepos(Camera cam)
    {
        return Get2DMousepos(cam, Input.mousePosition);
    }

    public static Vector3 Get2DMousepos(Camera cam, Vector3 targetpos)
    {

        var dm = cam.ScreenToWorldPoint(targetpos);
        dm.z = 0;
        
        return dm;
    }

    public static Vector2 Get2DMousepos()
    {
      return  Get2DMousepos(Camera.main, Input.mousePosition);
    }
    
    #endregion;


    #region  mouse 3D works with colliders
        public static Vector3 Get3DMousepos(Camera cam)
    {
        Vector3 retpoint = Vector3.positiveInfinity;

        var dm = cam.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(dm, out RaycastHit raycasthit);
        retpoint = raycasthit.point;
        return retpoint;
    }

    public static Vector3 Get3DMousepos(Camera cam, Vector3 targetpos)
    {
        Vector3 retpoint = Vector3.positiveInfinity;

        var dm = cam.ScreenPointToRay(targetpos);
        Physics.Raycast(dm, out RaycastHit raycasthit);
        retpoint = raycasthit.point;
        return retpoint;
    }

#endregion

   
   
    public static float MapValue(float old_Val, float oldmin, float oldmax, float newmin, float newMax)
    {
       // float oldmap = old_Val - oldmin / oldmax - oldmin;
        var oldmap = Mathf.InverseLerp(oldmin, oldmax,old_Val);
        float newmap = Mathf.Lerp(newmin, newMax, oldmap);
        return newmap;

    }

    
}


