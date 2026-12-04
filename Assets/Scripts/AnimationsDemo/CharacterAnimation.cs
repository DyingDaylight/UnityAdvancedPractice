using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimation : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator;

    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference twistAction;
    [SerializeField] private InputActionReference macarenaAction;
    
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int TwistHash = Animator.StringToHash("Twist");
    private static readonly int MacarenaHash = Animator.StringToHash("Macarena");

    private void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
            animator.SetTrigger(JumpHash);

        if (twistAction.action.WasPressedThisFrame())
            animator.SetTrigger(TwistHash);

        if (macarenaAction.action.WasPressedThisFrame())
            animator.SetTrigger(MacarenaHash);
    }
    
    private void LateUpdate()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        animator.SetFloat(SpeedHash, velocity.magnitude, 0.2f, Time.deltaTime);
    }
}
