using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _body;
    [SerializeField] private Animator _animator;
    [SerializeField] private AntidoteInventory _antidoteInventory;
    [SerializeField] private ToxicityController _toxicityController;

    public float Speed = 5;
    public float InteractionRange = 3.5f;
    
    private bool _isPlaying = false;
    private InputSystem_Actions _controls;
    private Vector2 _direction;
    private GameObject _interactedObject;
    private IInteractable _interactable;

    private List<IInteractable> _interactablesInRange = new();

    private void Awake() {
        _controls = new InputSystem_Actions();

        _controls.Player.Move.performed += OnMove;
        _controls.Player.Move.canceled += OnMove;
        _controls.Player.Interact.performed += OnInteract;
        _controls.Player.Interact.canceled += OnInteract;
        _controls.Player.ConsumeAntidote.performed += OnConsumeAntidote;
    }

    private void Update() {
        if (!_isPlaying) return;

        switch (_direction) {
            case Vector2 v when v == Vector2.down:
                _animator.SetInteger("Direction", 0);
                break;

            case Vector2 v when v == Vector2.up:
                _animator.SetInteger("Direction", 1);
                break;

            case Vector2 v when v == Vector2.right:
                _animator.SetInteger("Direction", 2);
                break;

            case Vector2 v when v == Vector2.left:
                _animator.SetInteger("Direction", 3);
                break;
        }


        if (_interactedObject && InteractionRange < Vector2.Distance(transform.position, _interactedObject.transform.position)) {
                _interactable.StopInteraction(gameObject);
        }
    }

    private void FixedUpdate() {
        if (!_isPlaying) return;

        Vector2 velocity = _direction * Speed * Time.fixedDeltaTime;
        _body.MovePosition(_body.position + velocity);
    } 

    private void OnMove(InputAction.CallbackContext context) {
        if (!_isPlaying) return;

        _direction = context.ReadValue<Vector2>();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (!_isPlaying) return;
        if (context.canceled) {
            _interactable?.StopInteraction(gameObject);

            return;
        }
        
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hitOnClick = Physics2D.Raycast(mousePosition, Vector2.zero);

        if (!hitOnClick.collider) return;

        Collider2D[] hitInRange = Physics2D.OverlapCircleAll(
            transform.position,
            InteractionRange
        );

        IInteractable interactableOnClick = hitOnClick.collider.GetComponent<IInteractable>();
        
        _interactablesInRange.Clear();
        foreach (var hit in hitInRange)
        {
            if (hit.TryGetComponent<IInteractable>(out var interactable))
            {
                _interactablesInRange.Add(interactable);
            }
        }

        if (_interactablesInRange.Contains(interactableOnClick))
        {
            interactableOnClick.Interact(gameObject);
            _interactedObject = hitOnClick.collider.gameObject;
            _interactable = interactableOnClick;
        }
    }

    public void OnConsumeAntidote(InputAction.CallbackContext context) {
        if (!_isPlaying) return;

        if (_antidoteInventory.HasAntidote())
        {
            _antidoteInventory.ConsumeAntidote();
            _toxicityController.NeutralizeToxicity();
        } else
        {
            NotificationManager.Instance.CreateNotification("Kamu tidak memiliki antidote");
        }
    }

    private void OnGameStateChanged(GameState.State newState) {
        _isPlaying = newState == GameState.State.Playing;

        if (newState == GameState.State.Standby)
        {
            transform.position = Vector3.zero;
            _direction = Vector2.zero;
        }
    }

    private void OnEnable() {
        _controls.Enable();
        GameState.StateChanged += OnGameStateChanged;
    }

    private void OnDisable() {
        _controls.Disable();
        GameState.StateChanged -= OnGameStateChanged;
    }

}
