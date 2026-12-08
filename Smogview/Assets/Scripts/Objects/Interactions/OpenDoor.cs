using System;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class OpenDoor : Interaction
{
    [SerializeField] private AudioSource doorAudio;
    [SerializeField] private AudioClip openSound;
    [SerializeField, Range(0f, 1f)] private float openSoundVolume = 0.5f;

    private Collider2D _doorCollider;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private bool _open = false;
    [SerializeField] private Sprite _closedSprite;
    [SerializeField] private GameObject _openSprite;

    private void Awake()
    {
        _doorCollider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_open)
        {
            
        }
    }

    public override void Behaviour()
    {
        _open = !_open;
        if (_open)
            Open();
        else
            Close();

    }

    public void Open()
    {
        if (_doorCollider.enabled && doorAudio && openSound)
            doorAudio.PlayOneShot(openSound, openSoundVolume);

        _doorCollider.enabled = false;
        _spriteRenderer.enabled = false;

        _openSprite.SetActive(true);
    }

    public void Close()
    {
        _doorCollider.enabled = true;

        _spriteRenderer.enabled = true;
        _spriteRenderer.sprite = _closedSprite;

        _openSprite.SetActive(false);
    }

}
