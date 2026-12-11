using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public string nameWrite = "Strong";
    public bool salvation = false;

    void Start()
    {
       if(nameWrite != "Stretch")
        {
            Debug.Log("This is not Stretch");
        }
       if(!salvation)
        {
            Debug.Log("This is false, but true");
        }
    }
}