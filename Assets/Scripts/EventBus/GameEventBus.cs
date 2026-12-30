using System;
using UnityEngine;
using System.Collections.Generic;

 public enum gameEventType
 {
     None,
     PapperPrinted,
     OutOfInk,
     InkCollected,
     LightsOut,
     FuseInstalled,
     FinalAreaUnlocked,
     OnGateOpend
     
 }


public static class GameEventBus 
{
    private static readonly Dictionary<gameEventType, Action<string>> eventDictionary = new Dictionary<gameEventType, Action<string>>();
 
    public static void Subscribe(gameEventType eventType, Action<string> listener)
    {
        if (!eventDictionary.ContainsKey(eventType))
        {
            eventDictionary[eventType] = null;
        }
        eventDictionary[eventType] += listener;
    }

    public static void Unsubscribe(gameEventType eventType, Action<string> listener)
    {
        if (eventDictionary.ContainsKey(eventType))
        {
            eventDictionary[eventType] -= listener;
        }
    }

    public static void Publish(gameEventType eventType, string info = "")
    {
       if(eventDictionary.TryGetValue(eventType, out Action<string> listeners))
       {
           listeners?.Invoke(info);
       }
    }

}
