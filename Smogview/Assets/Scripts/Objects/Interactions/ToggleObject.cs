using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ToggleObject : Interaction
{
    [SerializeField] private List<GameObject> _linkedObject = new List<GameObject>();
    public override void Behaviour()
    {
        foreach (GameObject obj in _linkedObject)
        {
            obj.SetActive(!obj.activeSelf);
        }
    }
}
