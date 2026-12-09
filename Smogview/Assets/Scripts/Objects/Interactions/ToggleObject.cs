using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[System.Serializable]
public class ToggleObject : Interaction
{
    [SerializeField] private bool _oneTime = false;
    private bool _activated = false;
    [SerializeField] private List<GameObject> _linkedObject = new List<GameObject>();

    private LensManager _lensManager;

    public void Awake()
    {
        _lensManager = FindAnyObjectByType<LensManager>();
    }

    public override void Behaviour()
    {

        if(_oneTime && !_activated)
        {
            ToggleObjects();
        }
        else if (!_oneTime) {
            ToggleObjects();
        }
    }

    public void ToggleObjects()
    {
        foreach (GameObject obj in _linkedObject)
        {
            obj.SetActive(!obj.activeSelf);
        }

        _activated = true;
    }
}
