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
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioClip solvedSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 0.45f;
    private bool playedSolvedSound;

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
        //unlinks from events (best practice) 
        foreach (LightPuzzleEntry l in _puzzleLightsBoxes) l.lightBox.OnChanged -= CheckLights;

        // Keep the completion cue from repeating if CheckLights is called again
        if (!playedSolvedSound && soundSource && solvedSound)
        {
            soundSource.PlayOneShot(solvedSound, soundVolume);
            playedSolvedSound = true;
        }

        Debug.Log("solved yayyy");
    }



}
