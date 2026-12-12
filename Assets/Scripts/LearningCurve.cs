using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        Dictionary<string, int> itemInventory = new Dictionary<string, int>()
        {
            {"Stroke", 5},
            {"Rake",  99},
            {"Raven", 333}
        };
        Debug.LogFormat("Many items are - {0}", itemInventory.Count);

        int numberOfPotion = itemInventory["Stroke"];
        itemInventory["Stroke"] = 10;
        itemInventory.Add("Poker", 345);
        Debug.LogFormat("Many items are - {0}", itemInventory.Count);

        itemInventory["Morgul"] = 70;
        Debug.LogFormat("Many items are - {0}", itemInventory.Count);


        if (itemInventory.ContainsKey("Aspirin"))
        {
            itemInventory["Aspirin"] = 3;
        }
        else itemInventory.Add("Aspirin", 1035);
        Debug.LogFormat("Many items are - {0}", itemInventory.Count);


        itemInventory.Remove("Stroke");
        Debug.LogFormat("Many items are - {0}", itemInventory.Count);
    }
}