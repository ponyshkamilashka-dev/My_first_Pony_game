using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public int currentAge = 30;
    public int addedAge = 1;

    void Start()
    {
        ComputeAge();
    }

    void ComputeAge()
    {
        Debug.Log(currentAge + addedAge);
    }
}