using UnityEngine;
using System;

public enum ActiveLight
{
    left,
    middle,
    right,
}

[System.Serializable]
public struct LightPuzzleEntry
{
    public LightBox lightBox;
    public ActiveLight correctLight;
}


public class LightBoxManager : MonoBehaviour
{
    [SerializeField] private LightPuzzleEntry[] _puzzleLightsBoxes;
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioClip solvedSound;

    [SerializeField] private GameObject _openElevator;
    [SerializeField] private GameObject _closedElevator;

    private GameObject lastBoxThatChecked;
    public GameObject LastBoxThatChecked { get => lastBoxThatChecked; }

    //sound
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


        //temp for testing
        //lastBoxThatChecked = _puzzleLightsBoxes[0].lightBox.gameObject;
    }

    public void CheckLights(GameObject lightBoxInvoking)
    {
        lastBoxThatChecked = lightBoxInvoking;
        foreach (LightPuzzleEntry l in _puzzleLightsBoxes)
        {
            if (l.lightBox.CurrentLight != l.correctLight) return;
        }

        Solved();
    }

    private void Solved()
    {
        //unlinks from events
        foreach (LightPuzzleEntry l in _puzzleLightsBoxes) l.lightBox.OnChanged -= CheckLights;

        // Keep the completion cue from repeating if CheckLights is called again
        if (!playedSolvedSound && soundSource && solvedSound)
        {
            soundSource.PlayOneShot(solvedSound, soundVolume);
            playedSolvedSound = true;
        }

        //open elevator
        _closedElevator.SetActive(false);
        _openElevator.SetActive(true);
    }



}
