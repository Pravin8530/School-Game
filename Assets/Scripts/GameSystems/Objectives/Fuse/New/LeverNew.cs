using System.Collections;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class LeverNew : MonoBehaviour, IInteractables
{ 
    float targetRotation = 4f;
   
   private int priority = 1;
   
 
   bool isRotating = false;
   public int Priority => priority;
  
    int maxDigit=4;
   public int currentDigit { get; set; } = 0;
  
   public GameObject leverPivot;
  [SerializeField] private float rotationAmount = 70f;
    
  public  Vector3 rotationDir = Vector3.down;

  
    public FuseNew fusebox;
    public bool puzzleComplete;

    public void Interact(InventoryNew inventory)
    {        
      if(isRotating) return;

        isRotating= true;
        currentDigit = (currentDigit + 1) % maxDigit;
        StartCoroutine(RotateLever());

    }
   

    IEnumerator RotateLever()
    {
        float rotationSpeed = 200f;
        float rotatedForward = 0f;
   
        while (rotatedForward < rotationAmount)
        {
            float step = rotationSpeed * Time.deltaTime;
            transform.Rotate(-rotationDir, step);
            rotatedForward += step;
            yield return null;
        } 
        if(fusebox!=null && fusebox.isSolved&&!puzzleComplete){
            puzzleComplete =true;
            fusebox.StartCoroutine(fusebox.OpenDrawerRoutine());
        }

          yield return new WaitForSeconds(0.5f);
       
        float rotatedBackward = 0f;
        while (rotatedBackward < rotationAmount)
        {
            float step = rotationSpeed * Time.deltaTime;
            transform.Rotate(rotationDir, step);
            rotatedBackward += step;
            yield return null;
        } 
        isRotating = false;
    }
   


}
