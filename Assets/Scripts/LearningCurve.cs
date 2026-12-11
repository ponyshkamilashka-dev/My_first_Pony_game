using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public bool pureOfHeart = true;
    public bool hasSecretIncantation = false;
    public string rareItem = "RAR";

    public void OpenTreasureChamber()
    {
        if (pureOfHeart && rareItem == "RAR")
        {
            if (!hasSecretIncantation)
            {
                Debug.Log("hasSecretIncantation is false");
            }
            else
            {
                Debug.Log("hasSecretIncantation is true");
            }

        }
        else
        {
            Debug.Log("pureOfHeart is false or rareItem is not RAR");
        }
    }

    void Start()
    {
        OpenTreasureChamber();
    }
}