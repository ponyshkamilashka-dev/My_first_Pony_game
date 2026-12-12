using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    private string characterAction = "Attack";

    void Start()
    {
        switch(characterAction)
        {
            case "Heal":
                Debug.Log("Point one Heal");
                break;
            case "Attack":
                Debug.Log("Point two Attack");
                break;
            default:
                Debug.Log("Point three zero");
                break;
        }
    }
}
