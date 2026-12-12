using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class LearningCurve : MonoBehaviour
{
    private void Start()
    {
        int[] playerScore = new int[] { 100, 200, 300 };
        int Score = playerScore[1];
        playerScore[1] = 1000;

        Debug.Log(playerScore[1]);
    }
}