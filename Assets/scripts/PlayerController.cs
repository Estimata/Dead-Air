using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 30;
    [SerializeField] private float interactionRange = 1.5f;
    
    private InputSystem_Actions controls;
    private Vector2 direction;

    private void Awake() {
        controls = new InputSystem_Actions();

        controls.Player.Move.performed += OnMove;
        controls.Player.Move.canceled += OnMove;
        controls.Player.Interact.performed += OnInteract;
    }

    private void Update() {
        switch (direction) {
            case Vector2 v when v == Vector2.down:
                animator.SetInteger("Direction", 0);
                break;

            case Vector2 v when v == Vector2.up:
                animator.SetInteger("Direction", 1);
                break;

            case Vector2 v when v == Vector2.right:
                animator.SetInteger("Direction", 2);
                break;

            case Vector2 v when v == Vector2.left:
                animator.SetInteger("Direction", 3);
                break;
        }
    }

    private void FixedUpdate() {
        Vector2 velocity = direction * speed * Time.fixedDeltaTime;
        Vector3 movement = new Vector3(velocity.x, velocity.y, 0);
        body.MovePosition(body.position + movement);
    } 

    private void OnMove(InputAction.CallbackContext ctx) => direction = ctx.ReadValue<Vector2>();
    private void OnInteract(InputAction.CallbackContext ctx) {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            interactionRange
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
            interactable.Interact();
        }
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

}
