using UnityEngine;





public enum ActiveLight
{
    left,
    middle,
    right,
}

[System.Serializable]
public struct LightPuzzleEntry
{
    public lightBox lightBox;
    public ActiveLight correctLight;
}


public class LightBoxManager : MonoBehaviour
{
    [SerializeField] private LightPuzzleEntry[] _puzzleLightsBoxes;

    void Awake()
    {
        //checks to make sure no element is null
        foreach(LightPuzzleEntry l in _puzzleLightsBoxes)
        {
            if(l.lightBox == null) throw new System.Exception("one of the elements in '_puzzleLightsBoxes' is null");
            l.lightBox.OnChanged += CheckLights;
        }

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckLights()
    {
        foreach (LightPuzzleEntry l in _puzzleLightsBoxes)
        {
            if (l.lightBox.CurrentLight != l.correctLight) return;
        }

        Solved();
    }

    private void Solved()
    {
        //unlinks from events(best pratice) 
        foreach (LightPuzzleEntry l in _puzzleLightsBoxes) l.lightBox.OnChanged -= CheckLights;

        Debug.Log("solved yayyy");
    }



}
