using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _body;
    [SerializeField] private Animator _animator;
    [SerializeField] private AntidoteInventory _antidoteInventory;
    [SerializeField] private ToxicityController _toxicityController;

    public float Speed = 5;
    public float InteractionRange = 1.5f;
    
    private bool _isPlaying = false;
    private InputSystem_Actions _controls;
    private Vector2 _direction;
    private GameObject _searchedObject;
    private IInteractable _interactable;

    private void Awake() {
        _controls = new InputSystem_Actions();

        _controls.Player.Move.performed += OnMove;
        _controls.Player.Move.canceled += OnMove;
        _controls.Player.Interact.performed += OnInteract;
        _controls.Player.Interact.canceled += OnInteract;
        _controls.Player.ConsumeAntidote.performed += OnConsumeAntidote;
    }

    private void Update() {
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


        if (_searchedObject && InteractionRange < Vector2.Distance(transform.position, _searchedObject.transform.position)) {
                _interactable.StopInteraction(gameObject);
                _interactable = null;
                _searchedObject = null;
        }
    }

    private void FixedUpdate() {
        Vector2 velocity = _direction * Speed * Time.fixedDeltaTime;
        _body.MovePosition(_body.position + velocity);
    } 

    private void OnMove(InputAction.CallbackContext context) {
        if (!_isPlaying) return;

        _direction = context.ReadValue<Vector2>();
    }
    private void OnInteract(InputAction.CallbackContext context) {
        if (!_isPlaying) return;

        if (_searchedObject && context.canceled) {
            _interactable.StopInteraction(gameObject);
            _interactable = null;
            _searchedObject = null;

            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            InteractionRange
        );
        Collider2D nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent<IInteractable>(out _))
                continue;

            float distance = Vector2.Distance(
                transform.position,
                hit.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = hit;
            }
        }

        if (nearest != null &&
            nearest.TryGetComponent<IInteractable>(out var interactable))
        {
            interactable.Interact(gameObject);
            _searchedObject = nearest.gameObject;
            _interactable = interactable;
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
