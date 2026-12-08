using UnityEngine;

[System.Serializable]
public class PlaySound : Interaction
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private bool playOnce;
    private bool played;

    public override void Behaviour()
    {
        if (!source || !clip || (playOnce && played)) return;

        // A shared source lets pickup sounds finish after the item disappears
        source.PlayOneShot(clip, volume);
        played = true;
    }
}
