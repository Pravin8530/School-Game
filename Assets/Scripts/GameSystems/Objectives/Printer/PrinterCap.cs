using System.Collections;
using UnityEngine;

public class PrinterCap : MonoBehaviour, IInteractables
{
    public int Priority => 1;

    [SerializeField] private Transform pivot;
    [SerializeField] private Vector3 closedRotation;
    [SerializeField] private Vector3 openRotation;
    [SerializeField] private float speed = 500f;

    [SerializeField] private Transform paperSlot;
    [SerializeField] private GameObject printedPaperPrefab;
    [SerializeField] private Transform printExitLocation;
    [SerializeField] private  MovePrinter  shakePrinter;
  
    public bool printingInProgress = false; 
    private bool isOpen;
    private bool isPrinting;
    [SerializeField] public bool canPrint=true;
  
 
    private void Update()
    {
        Quaternion targetRotation = Quaternion.Euler(isOpen ? openRotation : closedRotation);
        pivot.localRotation = Quaternion.RotateTowards(pivot.localRotation, targetRotation, speed * Time.deltaTime);
    }

    public void Interact(InventoryNew inventory)
    { 
        if(!canPrint) return;
        if (isPrinting) return;
//----for picables
       if (inventory != null)
        {
            GameObject paperObj = inventory.HeldObject;

            if (paperObj != null)
            {
                WorldItem worldItemScript = paperObj.GetComponent<WorldItem>();
                if (worldItemScript == null)
                {
                    worldItemScript = paperObj.GetComponentInChildren<WorldItem>();
                }

                if (worldItemScript != null && worldItemScript.itemData != null && worldItemScript.itemData.itemName == "Paper")
                {
                    Paper paperScript = paperObj.GetComponent<Paper>();
                    if (paperScript == null)
                    {
                        paperScript = paperObj.GetComponentInChildren<Paper>();
                    }

                    if (paperScript == null)
                    {
                        paperScript = paperObj.AddComponent<Paper>();
                    }

                    inventory.RemoveHeldItem(paperObj);

                    paperObj.SetActive(true);
                    paperObj.transform.localScale = Vector3.one; 

                    Rigidbody rb = paperObj.GetComponent<Rigidbody>();
                    if (rb != null) Destroy(rb);

                    Collider col = paperObj.GetComponent<Collider>();
                    if (col != null) col.enabled = false;

                    StartCoroutine(FullyAutomatedPrintSequence(paperScript));
                    return; 
                }
            }
        }
//-----
        if (PlayerStateManager.Instance.currentState == PlayerStateManager.PlayerState.HasPaper)
        {
            Paper heldPaper = PlayerStateManager.Instance.HeldPaper;

            if (heldPaper != null ){

                StartCoroutine(FullyAutomatedPrintSequence(heldPaper));
            }
        }
        else
        {
            isOpen = !isOpen;
        }

       
    }
       
    private IEnumerator FullyAutomatedPrintSequence(Paper placedPaper)
    {
        isPrinting = true;
        string identityName = placedPaper.GetPaperName();
  
        isOpen = true;

        yield return new WaitForSeconds(0.01f);
     

        placedPaper.transform.SetParent(paperSlot);
        placedPaper.transform.localPosition = Vector3.zero;
        placedPaper.transform.localRotation = Quaternion.identity;
        placedPaper.isOnPrinter = true;       // blocking it from picking again while printing
        PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);


        yield return new WaitForSeconds(0.8f);

        isOpen = false;

        yield return new WaitForSeconds(0.8f);
      

       //shaking printer heheheheheh
        shakePrinter?.StartShaking();

        yield return new WaitForSeconds(3.0f);
 
        shakePrinter?.StopShaking(); 
        Destroy(placedPaper.gameObject);

        isOpen = true;
         if(printingInProgress){

          GameObject printedPage = Instantiate(printedPaperPrefab, paperSlot.position, paperSlot.rotation);  
                 StartCoroutine(PrintSequence(printedPage)); 
         } 
          else{

           GameObject printedPage = Instantiate(printedPaperPrefab, printExitLocation.position, printExitLocation.rotation);
           //event bus baby
           GameEventBus.Publish(gameEventType.PapperPrinted, placedPaper.GetPaperName());
           printingCounter();
           Destroy(printedPage, 1.0f);  
          }
                            

      
        isPrinting = false;
    }


 private IEnumerator PrintSequence(GameObject placedPaper)
{
           float elaspedTime = 0f;
           float duration = 1.0f; 
           Vector3 startPos = paperSlot.position;
           Quaternion startRot = paperSlot.rotation;

              while(elaspedTime < duration)
              {
                  elaspedTime += Time.deltaTime;
                  float t = elaspedTime / duration;
              placedPaper.transform.position= Vector3.Lerp(startPos-Vector3.up*0.1f, printExitLocation.position, t);
              placedPaper.transform.rotation = Quaternion.Slerp(startRot, printExitLocation.rotation, t);
              
              yield return null;
              }
           placedPaper.transform.position = printExitLocation.position;
           placedPaper.transform.rotation = printExitLocation.rotation;
           Destroy(placedPaper,1f);
}


  
    int counter = 0;
    public void printingCounter()
    {
        counter++;
         if(counter ==2) 
         {
           NoInk();
         } 
         if(counter == 3)
         {
           LightsOut();
         }
    }

    private void NoInk()
    {
        canPrint = false;
        GameEventBus.Publish(gameEventType.OutOfInk, "Printer is out of ink!");
    }

     private void LightsOut()
     {
        GameEventBus.Publish(gameEventType.LightsOut, "Lights are out!");
     }
}

