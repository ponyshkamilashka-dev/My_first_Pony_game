using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        int characterLevel = 100;
        YourHero("Herochick", characterLevel);
    }

    public void YourHero(string name, int level)
    {
        Debug.LogFormat("Your Hero is {0} with Level - {1}", name, level);
    }
}