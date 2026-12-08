using UnityEngine;
using TMPro;
using System.Collections.Generic;
public class PasswordText : MonoBehaviour
{ 
    public TextMeshProUGUI[] passwordText;
    void Start()
    {
        
    }

   
   public void UpdatePasswordText(List<Book> currentBookSequence)
    { 
        for (int i = 0; i < currentBookSequence.Count; i++)
        { 

            passwordText[i].text = currentBookSequence[i].bookColor.ToString();
        }
    }

}
