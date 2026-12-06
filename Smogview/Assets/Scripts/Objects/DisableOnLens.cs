using System;
using System.Security.Cryptography;
using UnityEngine;

public class DisableOnLens : MonoBehaviour
{
    private LensManager _lensSwitching;
    [SerializeField] private LensManager.Lens _lens;
    public LensManager.Lens Lens { get { return _lens; } }

    //private Vector2 inactivePosition = new Vector2(1000, 1000);
    //private Vector2 startingPosition;

    private void Awake()
    {
        _lensSwitching = FindAnyObjectByType<LensManager>();
     //   startingPosition = transform.position;
    }

    //public void Update()
    //{
    //    if (_lensSwitching.CurrentLens == _lens)
    //    {
    //        transform.position = inactivePosition;
    //    }
    //    else
    //    {
    //        transform.position = startingPosition;
    //    }
    //}

    public void Enable()
    {
        gameObject.SetActive(true);
    }
    public void Disable()
    {
        gameObject.SetActive(false);
    }
}
