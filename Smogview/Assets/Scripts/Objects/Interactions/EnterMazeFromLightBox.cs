using System.Collections.Generic;

[System.Serializable]
public class EnterMazeFromLightBox : Interaction
{
    private ActivateBreakerLight[] _mazeLightReferences;

    public void Awake()
    {
        _mazeLightReferences = FindObjectsByType<ActivateBreakerLight>();
    }

    public override void Behaviour()
    {
        foreach (ActivateBreakerLight lightReference in _mazeLightReferences)
        {
            lightReference.Breaker = GetComponent<LightBox>();
        }
    }

}
