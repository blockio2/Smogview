using UnityEngine;

public class Clutter : ChargeInteraction
{
    private Player _player;
    private ParticleSystem _clutterParticle;

    public override void Awake()
    {
        base.Awake();

        _player = FindAnyObjectByType<Player>();
    }

    private void OnDestroy()
    {
        _player.ClutterCleaned++;
    }

    public override void OnInteract()
    {
        base.OnInteract();
    }
}
