using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    void Start()
    {
        string whatCat = "My cat is dog";
        MyCat("No, is cat", whatCat);
    }

    public void MyCat(string cat, string dog)
    {
        Debug.LogFormat("Your pet - cat, but {0}, {1}", dog, cat);
    }
}