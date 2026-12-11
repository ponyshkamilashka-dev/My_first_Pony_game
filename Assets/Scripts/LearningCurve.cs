using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public int currentGold = 10;

    void Start()
    {
        if(currentGold > 50)
        {
            Debug.Log("Very very good!");
        }
        else if(currentGold < 15)
        {
            Debug.Log("Very very bad!");
        }
        else
        {
            Debug.Log("This is normal");
        }
    }
}