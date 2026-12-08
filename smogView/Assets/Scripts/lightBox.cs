using System;
using UnityEngine;

[System.Serializable]
public class lightBox : Interactable
{
    [Header("The first light that will be on")]
    [SerializeField] private ActiveLight currentLight;
    public ActiveLight CurrentLight { get => currentLight; }

    [Header("Ref to each light")]
    [SerializeField] private GameObject _leftLight;
    [SerializeField] private GameObject _middleLight;
    [SerializeField] private GameObject _rightLight;

    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioClip switchSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 0.35f;

    //
    public event Action OnChanged;

    void Awake()
    {
        _leftLight.SetActive(false);
        _middleLight.SetActive(false);
        _rightLight.SetActive(false);
    }

    void Start()
    {
        ChangeLight(currentLight);
    }


    public override void OnInteract()
    {
        if (soundSource && switchSound)
            soundSource.PlayOneShot(switchSound, soundVolume);

        currentLight++;
        if (currentLight > ActiveLight.right) currentLight = 0;

        ChangeLight(currentLight);
    }


    private void ChangeLight(ActiveLight activeLight)
    {
        //what happens to the light
        _leftLight.SetActive(activeLight == ActiveLight.left);
        _middleLight.SetActive(activeLight == ActiveLight.middle);
        _rightLight.SetActive(activeLight == ActiveLight.right);

        //calls check for win Con
        OnChanged?.Invoke();
    }

}
