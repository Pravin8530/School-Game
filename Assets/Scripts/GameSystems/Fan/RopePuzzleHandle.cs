using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

public class RopePuzzleHandle : MonoBehaviour
{
      public Transform pivot;
  private Vector3 offset = new Vector3(0f,0f,90f);
  Quaternion startRotation;
  Quaternion endRotation;
  float duriation=1f;
  bool isRotating;
  bool hasRotated;
  
   public DoorController doorController;

    void Start()
    {
        startRotation = pivot.rotation;
        endRotation = startRotation * Quaternion.Euler(offset);
    }



    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Rope" )
        { 
            if(isRotating)return;
            if(hasRotated)return;
            StartCoroutine(MoveHandle());
        }
    }

    private IEnumerator MoveHandle()
    { 
        isRotating =true;
      float  elaspedTime= 0f;

        while (elaspedTime < duriation)
        {
            elaspedTime += Time.deltaTime;
            float t = elaspedTime/duriation;
            pivot.transform.rotation = Quaternion.Slerp(startRotation, endRotation,t); 
            yield return null;

        }
        doorController.isDoorLocked = false;
       isRotating =false;
       transform.rotation = endRotation;
       hasRotated =true;
    }
}
