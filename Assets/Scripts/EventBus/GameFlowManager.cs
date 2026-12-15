using UnityEngine;

public class GameFlowManager : MonoBehaviour
{  
  public PrinterCap printerCap;
   

   private void OnEnable()
   {
       GameEventBus.Subscribe(gameEventType.PapperPrinted, OnPaperPrinted);
       GameEventBus.Subscribe(gameEventType.OutOfInk, OnOutOfInk);
       GameEventBus.Subscribe(gameEventType.InkCollected, OnInkCollected);
   }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe(gameEventType.PapperPrinted, OnPaperPrinted);
        GameEventBus.Unsubscribe(gameEventType.OutOfInk, OnOutOfInk);
        GameEventBus.Unsubscribe(gameEventType.InkCollected, OnInkCollected);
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
    
}
