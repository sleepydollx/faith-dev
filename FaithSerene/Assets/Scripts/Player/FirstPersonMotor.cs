using UnityEngine;

namespace FaithSerene.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.8f;
        [SerializeField] private float quietStepSpeed = 1.8f;
        [SerializeField] private float accelerationTime = 0.12f;
        [SerializeField] private float gravity = -18f;

        [Header("Look")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 85f;

        public bool IsQuietStepping { get; private set; }
        public float CurrentSpeed { get; private set; }

        private CharacterController controller;
        private Vector3 currentHorizontalVelocity;
        private Vector3 velocitySmoothRef;
        private float verticalVelocity;
        private float cameraPitch;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            HandleLook();
            HandleMovement();
        }

        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            cameraPitch = Mathf.Clamp(cameraPitch - mouseY, -maxLookAngle, maxLookAngle);
            cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            float inputX = Input.GetAxisRaw("Horizontal");
            float inputZ = Input.GetAxisRaw("Vertical");
            Vector3 inputDir = (transform.right * inputX + transform.forward * inputZ).normalized;

            IsQuietStepping = Input.GetKey(KeyCode.LeftShift);
            float targetSpeed = IsQuietStepping ? quietStepSpeed : walkSpeed;

            Vector3 targetVelocity = inputDir * targetSpeed;
            currentHorizontalVelocity = Vector3.SmoothDamp(
                currentHorizontalVelocity,
                targetVelocity,
                ref velocitySmoothRef,
                accelerationTime
            );

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 finalDisplacement = (currentHorizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime;
            controller.Move(finalDisplacement);

            CurrentSpeed = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude;
        }
    }
}