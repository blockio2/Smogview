using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private CircleCollider2D _interactionCollider;
    private ContactFilter2D _contactFilter;
    private readonly List<Collider2D> _results = new List<Collider2D>();
    private Interactable _currentTarget;


    [SerializeField] private Dialogue _firstClutterDialogue;

    private int _clutterCleaned = 0;
    public int ClutterCleaned {
        get { return _clutterCleaned; } 
        set 
        { 
            _clutterCleaned = value;
            if(ClutterCleaned == 1)
            {
                _firstClutterDialogue.ShowDialogue();
                _firstClutterDialogue.StartCoroutine("DialogueClearTimer");
            }
        } 
    }

    public bool Moving { get { return _playerMovement.IsMoving(); } }
    private int _animMovingID;
    
    /// <summary>
    /// Whether or not the player is holding an object currently
    /// </summary>
    public bool TargetHeld
    {
        get {
            if (_currentTarget == null)
                return false;
            return _currentTarget.BeingHeld; 
        }
    }
    private PlayerMovement _playerMovement;
    // The prompt and the E action use the same eligibility check.
    // Wire-system integration: the overlay sets this on open and clears it on close.
    // Blocking target lookup also hides the existing E prompt, while lens keys remain available.
    public bool InteractionBlocked { get; set; }
    public bool CanInteract => FindInteractionTarget() != null;
    private Animator _animator;

    public void Awake()
    {
        _interactionCollider = transform.Find("InteractionHitbox").GetComponent<CircleCollider2D>();
        _playerMovement = GetComponent<PlayerMovement>();
        _contactFilter.useTriggers = true;
        _animator = GetComponent<Animator>();
        _animMovingID = Animator.StringToHash("Moving");
    }

    public void Update()
    {
        _animator.SetBool(_animMovingID, Moving);

        //Stops player movement if holding an item
        if (TargetHeld)
            _playerMovement.CanMove = false;
        else
            _playerMovement.CanMove = true;

        if(_currentTarget && FindInteractionTarget() == null)
        {
            _currentTarget.PlayerLeaves();
            _currentTarget = null;
        }
    }

    private Interactable FindInteractionTarget()
    {
        if (InteractionBlocked || !isActiveAndEnabled || _interactionCollider == null || !_interactionCollider.isActiveAndEnabled)
        {
            return null;
        }
        _results.Clear();
        _interactionCollider.Overlap(_contactFilter, _results);
        Interactable nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var hit in _results)
        {
            if (hit == null || hit.name != "InteractionHitbox" || hit.transform.IsChildOf(transform)) continue;
            Interactable target = hit.GetComponentInParent<Interactable>();
            // Respect each interactable's availability before selecting the nearest E target.
            if (target == null || !target.isActiveAndEnabled || !target.CanInteract) continue;
            float distance = ((Vector2)hit.bounds.center - (Vector2)_interactionCollider.bounds.center).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearest = target;
                nearestDistance = distance;
            }
        }
        return nearest;
    }


    /// <summary>
    /// Actiavtes the interactable object or 
    /// </summary>
    /// <param name="context"></param>
    public void Interact(InputAction.CallbackContext context)
    {
        if(_currentTarget != null && FindInteractionTarget() == null)
        {
            _currentTarget.BeingHeld = false;
            _currentTarget = null;
            return;
        }

        _currentTarget = FindInteractionTarget();

        if (_currentTarget != null)
        {
            if (context.started)
            {
                _currentTarget.BeingHeld = true;
            }
            else if (context.canceled)
            {
                _currentTarget.BeingHeld = false;
                _currentTarget.Release();
            }

            if (context.performed)
            {
                if (_currentTarget.GetComponent<Clutter>())
                {
                    _currentTarget.GetComponent<ChargeInteraction>().ClickMultiplier = 1 + (ClutterCleaned / 3);
                }

                _currentTarget.OnInteract();
            }
        }
    }
}
