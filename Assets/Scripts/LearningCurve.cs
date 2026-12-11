using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        int whatCat = 50;
        MyCat("No, is cat", whatCat);
    }

    public int MyCat(string cat, int dog)
    {
        Debug.LogFormat("Your pet - cat, but {0}, {1}", dog, cat);
        return dog + 5;

    }
}