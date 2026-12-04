using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;

    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;

    private bool isMovementLocked = false;
    
    private void Update()
    {
        if (isMovementLocked)
        {
            controller.SimpleMove(Vector3.zero);
            return;
        }
        
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        float speed = sprintAction.action.IsPressed()
            ? runSpeed
            : walkSpeed;

        controller.SimpleMove(direction * speed);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    public void SetMovementLocked(bool isLocked)
    {
        isMovementLocked = isLocked;
    }
}
