using UnityEngine;

[System.Serializable]
public class lightBox : Interactable
{
    enum ActiveLight {  
        left,
        middle,
        right,
    }

    [Header("The first light that will be on")]
    [SerializeField] private ActiveLight currentLight;


    public override void OnInteract()
    {
        currentLight++;
        if (currentLight == ActiveLight.right)
        {
            
        }
        
        Dog(currentLight);
        throw new System.NotImplementedException();
    }

    void Start()
    {
        Dog(currentLight);
    }

    private void Cat()
    {
        switch (currentLight)
        {

            case ActiveLight.left:
                break;

            case ActiveLight.middle:
                break;

            case ActiveLight.right:
                break;

            default:
                break;
        }

    }

    private void Dog(ActiveLight activeLight)
    {
        if(activeLight >= ActiveLight.right)
        {
            currentLight = ActiveLight.left;
        }
        Debug.Log(activeLight);
        //GameObject.Find();

    }


}
