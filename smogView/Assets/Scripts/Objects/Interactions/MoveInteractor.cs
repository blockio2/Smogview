using System;
using UnityEngine;
using System.Collections;

[System.Serializable]
public class MoveInteractor : Interaction
{
    //where the interacter will be teleported to
    [SerializeField] GameObject Location;

    private Collision2D interaction;


    public override void Behaviour()
    {
        Collider2D hitBox = transform.Find("InteractionHitbox").GetComponent<Collider2D>();


        if (interaction == null)
        {
            Debug.Log("broken"); 
            return;
        }

            interaction.transform.position = Location.transform.position;

        

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        interaction = collision;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        interaction = collision;
    }

}
