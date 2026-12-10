using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    private int currentAge = 30;
    public int addedAge = 1;
    public float firstNumber = 3.5f;
    public string myName = "PonyshkaMilashka";
    public bool p = false;

    void Start()
    {
        ComputeAge();
    }

    /// <summary>
    /// Computes a modify
    /// </summary>
    void ComputeAge()
    {
        Debug.Log(currentAge + addedAge);
    }
}