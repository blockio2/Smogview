using Smogview.UI;
using UnityEngine;

[System.Serializable]
public class ActivateBreakerLight : Interaction
{
    private LightBox _breaker;
    public LightBox Breaker { get { return _breaker; } set {  _breaker = value; Debug.Log("assignment"); }  }
    [SerializeField] private ActiveLight _activeLight;

    public void Awake()
    {
 
    }
    
    public override void Behaviour()
    {
        _breaker.CurrentLight = _activeLight;
        FindAnyObjectByType<LensManager>().UpdateLensObjects();
    }

}
