using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue : Interactable
{
    [SerializeField] private bool _interactable = true;
    [SerializeField] private DialogueAsset mainText;
    [SerializeField] private DialogueAsset finishedText;
    private GameObject _npcTextArea;
    private Image _moreTextIndicator;
    private TMP_Text _npcText;

    private int _dialogueCounter = 0;
    private bool _allDialogueSeen = false;
    private float _dialogueDisplayTime = 3f;

    private bool _active = false;

    public override void Awake()
    {
        if (_interactable)
        {
            base.Awake();
        }

        _npcTextArea = GameObject.Find("NPCTextArea");
        _moreTextIndicator = _npcTextArea.transform.Find("Indicator").GetComponent<Image>();
        _npcText = _npcTextArea.GetComponentInChildren<TMP_Text>();
    }

    //Hide dialogue when switching lenses
    public void OnEnable()
    {
        EndDialogue();
    }
    public void OnDisable()
    {
        _active = true;
    }

    /// <summary>
    /// Activate the text panel and move it below the NPC
    /// </summary>
    public override void OnInteract()
    {
        ShowDialogue();
    }

    /// <summary>
    /// Load the DialogueAsset text into the text area based on how much has been scene
    /// Starts a coroutine to clear the dialogue
    /// </summary>
    public void ShowDialogue()
    {   
        _npcTextArea.SetActive(true);
        _npcTextArea.transform.position = new Vector2(transform.position.x + 2.6f, transform.position.y - 0.2f);

        StopAllCoroutines();

        //Check if all dialogue has been seen. Reset counter to play it again
        if(_dialogueCounter >= mainText.DialogueCount)
        {
            _allDialogueSeen = true;
            _dialogueCounter = 0;
            EndDialogue();
            return; //Quit early when using EndDialogue() to prevent dialogue counter from incrementing
        }
        //Disable more dialogue indactor when the last text has been loaded
        if(_allDialogueSeen || _dialogueCounter == mainText.DialogueCount - 1)
        {
            _moreTextIndicator.enabled = false;
        }
        
        //If all dialogue has been seen and there is repeated dialogue at the end, play that
        if(_allDialogueSeen && finishedText)
        {
            _npcText.text = finishedText.dialogue[0];
        }
        //Otherwise display text in order
        else
        {
            _npcText.text = mainText.dialogue[_dialogueCounter];
        }

        _dialogueCounter++;

        //Don't clear dialgoue after time
        //StartCoroutine("DialogueClearTimer");
    }

    /// <summary>
    /// Hide dialogue area
    /// </summary>
    public void EndDialogue()
    {
        if(_npcTextArea)
            _npcTextArea.transform.Translate(new Vector3(1000, 1000, 0));
    }

    IEnumerator DialogueClearTimer()
    {
        yield return new WaitForSeconds(_dialogueDisplayTime);
        EndDialogue();
    }

    public override void PlayerLeaves()
    {
        EndDialogue();
    }
}
