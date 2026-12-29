using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazaro.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PrototypeLocomotion : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private Animator animator;
        [SerializeField] private float speed = 4f;
        [SerializeField] private float acceleration = 22f;
        [SerializeField] private float rotationSpeed = 720f;

        private CharacterController motor;
        private Vector3 velocity;
        private float verticalVelocity;

        public void Configure(Camera camera, InputActionReference input, Animator visual)
        {
            view = camera;
            moveAction = input;
            animator = visual;
        }

        private void Awake() => motor = GetComponent<CharacterController>();
        private void OnEnable() => moveAction.action.Enable();
        private void OnDisable() => moveAction.action.Disable();

        private void Update()
        {
            Vector2 input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            Vector3 forward = Vector3.ProjectOnPlane(view.transform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 intent = forward * input.y + right * input.x;
            velocity = Vector3.MoveTowards(velocity, intent * speed, acceleration * Time.deltaTime);
            if (intent.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(intent), rotationSpeed * Time.deltaTime);

            verticalVelocity = motor.isGrounded ? -2f : verticalVelocity + Physics.gravity.y * Time.deltaTime;
            Vector3 before = transform.position;
            motor.Move((velocity + Vector3.up * verticalVelocity) * Time.deltaTime);
            Vector3 displacement = Vector3.ProjectOnPlane(transform.position - before, Vector3.up);
            if (animator != null)
                animator.SetFloat("Move", displacement.magnitude / Mathf.Max(Time.deltaTime * speed, 0.001f), 0.08f, Time.deltaTime);
        }
    }
}
