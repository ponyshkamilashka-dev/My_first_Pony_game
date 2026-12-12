using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        List<string> topPlayers = new List<string>() { "Bawl", "Crawl", "Nawl" };
        Debug.LogFormat("Many players are - {0}", topPlayers.Count);
        topPlayers.Add("Crawen");
        Debug.LogFormat("Top players are - {0}", topPlayers.Count);
        topPlayers.Insert(2, "Necromancer");
        Debug.LogFormat("Top players are - {0}", topPlayers.Count);
        topPlayers.RemoveAt(0);
        Debug.LogFormat("Top players are - {0}", topPlayers.Count);
        topPlayers.Remove("Nawl");
        Debug.LogFormat("Top players are - {0}", topPlayers.Count);

        int[] ManyMoney = new int[] { 1, 5, 100 };
        int rework = ManyMoney[2];
        Debug.Log(rework);
        ManyMoney[2] = 666;
        int socket = ManyMoney[2];
        Debug.Log(socket);
    }
}