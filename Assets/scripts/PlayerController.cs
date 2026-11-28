using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 30;
    
    private InputSystem_Actions controls;
    private Vector2 direction;

    private void Awake() {
        controls = new InputSystem_Actions();

        controls.Player.Move.performed += OnMove;
        controls.Player.Move.canceled += OnMove;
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

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

}
