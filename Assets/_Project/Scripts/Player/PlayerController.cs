using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float exhaustedMoveSpeed = 3.1f;
        [SerializeField] private float sprintResumeThreshold = 10f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -19.62f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrainRate = 20f;
        [SerializeField] private float staminaRegenRate = 16f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 0.15f;
        [SerializeField] private float eyeHeight = 1.6f;

        [Header("Head Bob")]
        [SerializeField] private float headBobStrength = 0.03f;
        [SerializeField] private float headBobSpeed = 10f;

        [Header("Safety Bounds")]
        [SerializeField] private float minSafeY = -50f;

        [Header("References")]
        [SerializeField] private Transform cameraRig;
        [SerializeField] private FirstPersonViewModel viewModel;

        private CharacterController _controller;
        private float _verticalVelocity;
        private float _pitch;
        private float _bobTimer;
        private float _bobBlend;
        private float _strafeTilt;
        private float _landDip;
        private float _currentFov = 94f;
        private bool _wasGrounded = true;
        private Camera _mainCamera;
        private float _currentStamina;
        private bool _isExhausted;
        private Vector3 _lastSafePosition;
        private float _fovPunch;
        private float _pitchPunch;

        public float CurrentStamina => _currentStamina;
        public float MaxStamina => maxStamina;
        public bool IsExhausted => _isExhausted;
        public float SprintResumeThreshold => sprintResumeThreshold;
        public Transform CameraRig => cameraRig;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (_controller == null)
            {
                Debug.LogError("PlayerController requires a CharacterController component.", this);
            }

            if (cameraRig == null)
            {
                Debug.LogError("PlayerController: cameraRig is not assigned.", this);
            }
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Start()
        {
            _currentStamina = maxStamina;
            _lastSafePosition = transform.position;
            if (cameraRig != null)
            {
                Vector3 rigPos = cameraRig.localPosition;
                rigPos.y = eyeHeight;
                cameraRig.localPosition = rigPos;

                Camera[] cams = cameraRig.GetComponentsInChildren<Camera>(true);
                for (int i = 0; i < cams.Length; i++)
                {
                    if (cams[i] == null) continue;
                    bool isVm = cams[i].name == "ViewModelCamera";
                    cams[i].fieldOfView = isVm ? 76f : 94f;
                    if (!isVm) _mainCamera = cams[i];
                }
            }
            _wasGrounded = _controller != null && _controller.isGrounded;
        }

        public void SetMinSafeY(float y)
        {
            minSafeY = y;
        }

        public void SetViewModel(FirstPersonViewModel newViewModel)
        {
            viewModel = newViewModel;
        }

        public void LookAtWorldPoint(Vector3 targetWorldPos)
        {
            Vector3 flat = targetWorldPos - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
            }

            if (cameraRig != null)
            {
                Vector3 toTarget = targetWorldPos - cameraRig.position;
                float horiz = new Vector2(toTarget.x, toTarget.z).magnitude;
                if (horiz > 0.01f)
                {
                    float pitchDeg = -Mathf.Atan2(toTarget.y, horiz) * Mathf.Rad2Deg;
                    _pitch = Mathf.Clamp(pitchDeg, -65f, 65f);
                    cameraRig.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
                }
            }
        }

        public void SmoothLookAtWorldPoint(Vector3 targetWorldPos, float dt, float turnSpeed = 7.5f, float targetFov = 78f)
        {
            if (dt <= 0f) return;

            Vector3 flat = targetWorldPos - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.001f)
            {
                Quaternion desiredBodyRot = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredBodyRot, Mathf.Clamp01(dt * turnSpeed));
            }

            _fovPunch = Mathf.Lerp(_fovPunch, 0f, dt * 11f);
            _pitchPunch = Mathf.Lerp(_pitchPunch, 0f, dt * 12f);

            if (cameraRig != null)
            {
                Vector3 toTarget = targetWorldPos - cameraRig.position;
                float horiz = new Vector2(toTarget.x, toTarget.z).magnitude;
                if (horiz > 0.01f)
                {
                    float targetPitch = Mathf.Clamp(-Mathf.Atan2(toTarget.y, horiz) * Mathf.Rad2Deg, -65f, 65f);
                    _pitch = Mathf.Lerp(_pitch, targetPitch, Mathf.Clamp01(dt * turnSpeed));
                }

                float breathPitch = Mathf.Sin(Time.time * 1.9f) * 0.42f;
                float breathRoll = Mathf.Sin(Time.time * 1.35f) * 0.35f;
                cameraRig.localRotation = Quaternion.Euler(_pitch + _pitchPunch + breathPitch, 0f, breathRoll);
            }

            if (_mainCamera != null)
            {
                _currentFov = Mathf.Lerp(_currentFov, targetFov + _fovPunch, Mathf.Clamp01(dt * 6.5f));
                _mainCamera.fieldOfView = _currentFov;
            }
        }

        public void NudgeCameraPunch(float fovKick, float pitchKick)
        {
            _fovPunch = Mathf.Clamp(_fovPunch + fovKick, -12f, 12f);
            _pitchPunch = Mathf.Clamp(_pitchPunch + pitchKick, -10f, 10f);
        }

        public void ResetTameFocus()
        {
            _fovPunch = 0f;
            _pitchPunch = 0f;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (keyboard == null || mouse == null)
            {
                return;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                HandleLook(mouse);
                if (mouse.leftButton.wasPressedThisFrame && viewModel != null)
                {
                    viewModel.TriggerFreeSwing();
                }
            }
            else if (viewModel != null)
            {
                viewModel.SetLookInput(Vector2.zero);
            }

            HandleMovement(keyboard);

            if (_controller != null && _controller.isGrounded && transform.position.y > minSafeY + 1f)
            {
                _lastSafePosition = transform.position;
            }
            else if (transform.position.y < minSafeY)
            {
                RecoverFromFall();
            }
        }

        private void RecoverFromFall()
        {
            if (_controller != null) _controller.enabled = false;
            transform.position = _lastSafePosition + Vector3.up * 0.5f;
            _verticalVelocity = 0f;
            if (_controller != null) _controller.enabled = true;
        }

        private void HandleLook(Mouse mouse)
        {
            if (cameraRig == null)
            {
                return;
            }

            Vector2 delta = mouse.delta.ReadValue();
            float yaw = delta.x * mouseSensitivity;
            float pitchDelta = delta.y * mouseSensitivity;

            transform.Rotate(Vector3.up * yaw);

            _pitch = Mathf.Clamp(_pitch - pitchDelta, -85f, 85f);
            cameraRig.localRotation = Quaternion.Euler(_pitch, 0f, _strafeTilt);

            if (viewModel != null)
            {
                viewModel.SetLookInput(delta);
            }
        }

        private void HandleMovement(Keyboard keyboard)
        {
            if (_controller == null)
            {
                return;
            }

            float forward = 0f;
            if (keyboard.wKey.isPressed) forward += 1f;
            if (keyboard.sKey.isPressed) forward -= 1f;

            float strafe = 0f;
            if (keyboard.dKey.isPressed) strafe += 1f;
            if (keyboard.aKey.isPressed) strafe -= 1f;

            Vector3 moveInput = transform.right * strafe + transform.forward * forward;
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            bool hasMoveInput = moveInput.sqrMagnitude > 0.01f;
            bool wantsSprint = keyboard.leftShiftKey.isPressed && hasMoveInput;
            if (_isExhausted && _currentStamina >= sprintResumeThreshold)
            {
                _isExhausted = false;
            }

            bool isSprinting = wantsSprint && !_isExhausted && _currentStamina > 0f;
            if (isSprinting)
            {
                _currentStamina = Mathf.Max(0f, _currentStamina - staminaDrainRate * Time.deltaTime);
                if (_currentStamina <= 0.001f)
                {
                    _currentStamina = 0f;
                    _isExhausted = true;
                    isSprinting = false;
                }
            }
            else
            {
                _currentStamina = Mathf.Min(maxStamina, _currentStamina + staminaRegenRate * Time.deltaTime);
                if (_isExhausted && _currentStamina >= sprintResumeThreshold)
                {
                    _isExhausted = false;
                }
            }
            float currentSpeed = isSprinting ? sprintSpeed : (_isExhausted ? exhaustedMoveSpeed : moveSpeed);

            bool isGrounded = _controller.isGrounded;
            if (isGrounded && !_wasGrounded)
            {
                _landDip = -0.095f;
                if (viewModel != null) viewModel.TriggerLand();
            }

            if (isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            if (isGrounded && keyboard.spaceKey.wasPressedThisFrame)
            {
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                viewModel?.TriggerJump();
            }

            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = moveInput * currentSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
            _wasGrounded = _controller.isGrounded;

            float targetTilt = -strafe * 1.45f;
            _strafeTilt = Mathf.Lerp(_strafeTilt, targetTilt, Time.deltaTime * 10f);
            _landDip = Mathf.Lerp(_landDip, 0f, Time.deltaTime * 12f);

            if (_mainCamera != null)
            {
                float targetFov = isSprinting ? 100f : (_isExhausted && hasMoveInput ? 91f : 94f);
                _currentFov = Mathf.Lerp(_currentFov, targetFov, Time.deltaTime * 7f);
                _mainCamera.fieldOfView = _currentFov;
            }

            bool isMoving = moveInput.sqrMagnitude > 0.01f;
            float speedRatio = isMoving ? (isSprinting ? 1.35f : (_isExhausted ? 0.68f : 1f)) : 0f;

            UpdateHeadBob(isMoving, _wasGrounded, speedRatio);

            if (viewModel != null)
            {
                viewModel.SetMovementState(isMoving, _wasGrounded, speedRatio);
            }
        }

        private void UpdateHeadBob(bool isMoving, bool isGrounded, float speedRatio)
        {
            if (cameraRig == null)
            {
                return;
            }

            float targetBlend = (headBobStrength > 0f && isMoving && isGrounded) ? 1f : 0f;
            _bobBlend = Mathf.Lerp(_bobBlend, targetBlend, Time.deltaTime * 10f);
            if (isMoving && isGrounded)
            {
                _bobTimer += Time.deltaTime * headBobSpeed * speedRatio;
            }

            float bobY = Mathf.Sin(_bobTimer) * headBobStrength * _bobBlend;
            Vector3 rigPos = cameraRig.localPosition;
            rigPos.y = eyeHeight + bobY + _landDip;
            cameraRig.localPosition = rigPos;
            cameraRig.localRotation = Quaternion.Euler(_pitch, 0f, _strafeTilt);
        }
    }
}
