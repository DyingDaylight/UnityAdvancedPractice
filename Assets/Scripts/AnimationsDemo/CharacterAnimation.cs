using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimation : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator;

    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference twistAction;
    [SerializeField] private InputActionReference macarenaAction;
    [SerializeField] private InputActionReference waveAction;
    
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int TwistHash = Animator.StringToHash("Twist");
    private static readonly int MacarenaHash = Animator.StringToHash("Macarena");
    private static readonly int WaveHash = Animator.StringToHash("Wave");

    private void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
            animator.SetTrigger(JumpHash);

        if (twistAction.action.WasPressedThisFrame())
            animator.SetTrigger(TwistHash);

        if (macarenaAction.action.WasPressedThisFrame())
            animator.SetTrigger(MacarenaHash);
        
        if (waveAction.action.WasPressedThisFrame())
            animator.SetTrigger(WaveHash);
    }
    
    private void LateUpdate()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        animator.SetFloat(SpeedHash, velocity.magnitude, 0.2f, Time.deltaTime);
    }
}
