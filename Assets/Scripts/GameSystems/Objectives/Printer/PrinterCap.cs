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
  
    [Header("Paper placement")]
    [SerializeField, Min(.1f)] private float placementDuration = 1.05f;
    [SerializeField, Min(0)] private float paperLift = .09f;
    [SerializeField, Min(0)] private float settlePause = .15f;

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
        if (isPrinting || !paperSlot || !pivot) return;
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
                    StartCoroutine(FullyAutomatedPrintSequence(paperScript, paperObj.transform));
                    return; 
                }
            }
        }
//-----
        if (PlayerStateManager.Instance.currentState == PlayerStateManager.PlayerState.HasPaper)
        {
            Paper heldPaper = PlayerStateManager.Instance.HeldPaper;

            if (heldPaper != null ){

                StartCoroutine(FullyAutomatedPrintSequence(heldPaper, heldPaper.transform));
            }
        }
        else
        {
            isOpen = !isOpen;
        }

       
    }
       
    private IEnumerator FullyAutomatedPrintSequence(Paper placedPaper, Transform sheet)
    {
        isPrinting = true;
        string identityName = placedPaper.GetPaperName();
        isOpen = true;
        placedPaper.isOnPrinter = true;

        // Clearing HeldPaper detaches the sheet and restores physics, so do it first.
        PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);
        sheet.SetParent(null, true);
        foreach (var body in sheet.GetComponentsInChildren<Rigidbody>(true))
        {
            body.useGravity = false;
            body.isKinematic = true;
        }
        foreach (var hit in sheet.GetComponentsInChildren<Collider>(true))
            hit.enabled = false;

        Vector3 start = sheet.position;
        Quaternion initial = sheet.rotation;
        float lift = Mathf.Min(paperLift, Vector3.Distance(start, paperSlot.position) * .25f);
        float duration = Mathf.Max(.1f, placementDuration);
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            float slide = Mathf.SmoothStep(0f, 1f, t / .84f);
            float align = Mathf.SmoothStep(0f, 1f, t / .74f);
            float settle = Mathf.SmoothStep(0f, 1f, (t - .68f) / .32f);
            Vector3 above = paperSlot.position + Vector3.up * lift;
            Vector3 position = Vector3.Lerp(start, above, slide) - Vector3.up * (lift * settle);
            sheet.SetPositionAndRotation(position, Quaternion.Slerp(initial, paperSlot.rotation, align));
            yield return null;
        }
        sheet.SetParent(paperSlot, true);
        sheet.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        yield return new WaitForSeconds(settlePause);
        isOpen = false;

        yield return new WaitForSeconds(0.8f);
      

       const float printDuration = 3f;
        shakePrinter?.StartShaking(printDuration);
        yield return new WaitForSeconds(printDuration);
 
        shakePrinter?.StopShaking(); 
        Destroy(sheet.gameObject);

        isOpen = true;
         if(printingInProgress){

          GameObject printedPage = Instantiate(printedPaperPrefab, paperSlot.position, paperSlot.rotation);  
                 StartCoroutine(PrintSequence(printedPage)); 
         } 
          else{

           GameObject printedPage = Instantiate(printedPaperPrefab, printExitLocation.position, printExitLocation.rotation);
           //event bus baby
           GameEventBus.Publish(gameEventType.PapperPrinted, identityName);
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
        GameEventBus.Publish(gameEventType.OutOfInk, "Out of ink");
    }

     private void LightsOut()
     {
        GameEventBus.Publish(gameEventType.LightsOut, "Lights are out!");
     }
}





