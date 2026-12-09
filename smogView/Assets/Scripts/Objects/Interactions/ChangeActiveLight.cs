using System;
using UnityEngine;
using System.Collections;

[System.Serializable]
public class ChangeActiveLight : Interaction
{
    [SerializeField] GameObject boxPuzzleManager;

    //which light will be set active
    [SerializeField] ActiveLight light;


    public override void Behaviour()
    {
        // gets the lightBox that the player interacted with to get teleported 
        GameObject lightBox = boxPuzzleManager.GetComponent<LightBoxManager>().LastBoxThatChecked;

        if (lightBox == null)
        {
            Debug.Log("broken");
            return;
        }

        lightBox.GetComponent<LightBox>().SetLights(light);
    }

}
