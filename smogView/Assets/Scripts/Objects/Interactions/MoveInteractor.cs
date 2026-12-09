using System;
using UnityEngine;
using System.Collections;

[System.Serializable]
public class MoveInteractor : Interaction
{
    //where the interacter will be teleported to
    [SerializeField] GameObject Location;

    private Player _player;

    private void Awake()
    {
        _player = FindAnyObjectByType<Player>();
    }

    public override void Behaviour()
    {
        Collider2D hitBox = transform.Find("InteractionHitbox").GetComponent<Collider2D>();

        if (_player == null)
        {
            Debug.Log("broken"); 
            return;
        }

        _player.transform.position = new Vector3(Location.transform.position.x, Location.transform.position.y, _player.transform.position.z);

    }
}
