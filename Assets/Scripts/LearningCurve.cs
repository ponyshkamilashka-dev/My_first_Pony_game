using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        List<string> MyName = new List<string>()
        { "Matthew", "Pony", "Gruppovich", "Mrlokatan"};

        for (int i = 0; i < MyName.Count; i++)
        {
            Debug.LogFormat("Index - {0}, my name - {1}.", i, MyName[i]);
            if(MyName[i] == "Pony")
            {
                Debug.LogFormat("Cicle add - Pony");
            }
        }
    }
}