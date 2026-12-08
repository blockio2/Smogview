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

    // teleport
    private Collision2D intertactor; 

    //
    public event Action<GameObject> OnChanged;

    void Awake()
    {
        _leftLight.SetActive(true);
        _middleLight.SetActive(false);
        _rightLight.SetActive(false);
    }


    public override void OnInteract()
    {
        if (soundSource && switchSound)
            soundSource.PlayOneShot(switchSound, soundVolume);

        
        //most likely unneed
        //currentLight++;
        //if (currentLight > ActiveLight.right) currentLight = 0;

        MovePlayer(currentLight);
        
    }

    /// <summary>
    /// turns on given light
    /// </summary>
    /// <param name="Light">light to turn on</param>
    public void SetLights(ActiveLight light)
    {
        _leftLight.SetActive(light == ActiveLight.left);
        _middleLight.SetActive(light == ActiveLight.middle);
        _rightLight.SetActive(light == ActiveLight.right);
        OnChanged?.Invoke(gameObject);
    }

    private void MovePlayer(ActiveLight activeLight)
    {
        
        //teleport player

        //not working
        //Collider2D hitBox = transform.Find("InteractionHitbox").GetComponent<Collider2D>();
        //if (intertactor != null) {
        //    intertactor.transform.position = GameObject.Find("MazeStart").transform.position;
        //}


        //sets last box interacted in the puzzle manager 
        OnChanged?.Invoke(gameObject);
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        intertactor = collision;
    }

}
