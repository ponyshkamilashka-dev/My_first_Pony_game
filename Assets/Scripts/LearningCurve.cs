using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        int goldValue = 100;
        Dictionary<string, int> itemGold = new Dictionary<string, int>()
        {
            {"Sword", 30},
            {"Shield",  40},
            {"Armor", 100}
        };
        foreach (KeyValuePair<string, int> myMoney in itemGold)
        {
         if(goldValue >= myMoney.Value)
            {
                Debug.LogFormat("You can afford a {0}", myMoney.Key);
            }
         else
            {
                Debug.LogFormat("You can not afford a {0}", myMoney.Key);
            }
            
        }
    }
}