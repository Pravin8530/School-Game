using UnityEngine;

public class GameFlowManager : MonoBehaviour
{  
  public PrinterCap printerCap;
  public GameObject lights; 

   private void OnEnable()
   {
       GameEventBus.Subscribe(gameEventType.PapperPrinted, OnPaperPrinted);
       GameEventBus.Subscribe(gameEventType.OutOfInk, OnOutOfInk);
       GameEventBus.Subscribe(gameEventType.InkCollected, OnInkCollected);
       GameEventBus.Subscribe(gameEventType.LightsOut, OnLightsOut);
       GameEventBus.Subscribe(gameEventType.FuseInstalled, OnfuseInstalled);
       
   }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe(gameEventType.PapperPrinted, OnPaperPrinted);
        GameEventBus.Unsubscribe(gameEventType.OutOfInk, OnOutOfInk);
        GameEventBus.Unsubscribe(gameEventType.InkCollected, OnInkCollected);
        GameEventBus.Unsubscribe(gameEventType.LightsOut, OnLightsOut);
        GameEventBus.Unsubscribe(gameEventType.FuseInstalled, OnfuseInstalled);
    }

    private void OnPaperPrinted(string paperName)
    {
        Debug.Log($"Paper printed: {paperName}");
    }

    private void OnOutOfInk(string info)
    {
        Debug.Log(info);
    }

    private void OnInkCollected(string info)
    {
        printerCap.canPrint = true;
        Debug.Log(info);
    }
    

    private void OnLightsOut(string info)
    { 
         lights.SetActive(false);
         printerCap.canPrint = false;
        Debug.Log(info);
    }

   private void OnfuseInstalled(string info)
    { 
        lights.SetActive(true);
        printerCap.canPrint = true; 
        Debug.Log(info);
    }
}
