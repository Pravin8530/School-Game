using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
   private void OnEnable()
   {
       GameEventBus.Subscribe(gameEventType.PapperPrinted, OnPaperPrinted);
   }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe(gameEventType.PapperPrinted, OnPaperPrinted);
    }

    private void OnPaperPrinted(string paperName)
    {
        Debug.Log($"Paper printed: {paperName}");
    }
   
}
