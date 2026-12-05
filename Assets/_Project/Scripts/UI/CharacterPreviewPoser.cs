using UnityEngine;

namespace Project.UI
{
    /// <summary>
    /// Animates main-menu preview kids with relaxed breathing, curious glances, and energetic selection cheers.
    /// </summary>
    public class CharacterPreviewPoser : MonoBehaviour
    {
        private Animator _animator;
        private Transform _spine;
        private Transform _head;
        private Transform _leftUpperArm;
        private Transform _leftLowerArm;
        private Transform _leftHand;
        private Transform _rightUpperArm;
        private Transform _rightLowerArm;
        private Transform _rightHand;
        private Transform _leftUpperLeg;
        private Transform _rightUpperLeg;

        private Quaternion _spineBind;
        private Quaternion _headBind;
        private Quaternion _leftLegBind;
        private Quaternion _rightLegBind;
        private bool _hasSpine;
        private bool _hasHead;
        private bool _hasLegs;
        private float _phase;
        private bool _isSelected;
        private float _cheerTimer;
        private Vector3 _baseLocalPos;
        private Project.Player.RealisticHandRig _handRig;

        public void SetSelected(bool selected)
        {
            if (selected && !_isSelected)
            {
                _cheerTimer = 1.45f;
            }
            _isSelected = selected;
        }

        private void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _baseLocalPos = transform.localPosition;
            _animator = GetComponentInChildren<Animator>();
            if (_animator == null) return;

            _spine = _animator.GetBoneTransform(HumanBodyBones.Spine);
            _head = _animator.GetBoneTransform(HumanBodyBones.Head);
            _leftUpperArm = _animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            _leftLowerArm = _animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            _leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            _rightUpperArm = _animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            _rightLowerArm = _animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            _rightHand = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            _leftUpperLeg = _animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            _rightUpperLeg = _animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);

            if (_spine != null)
            {
                _spineBind = _spine.localRotation;
                _hasSpine = true;
            }
            if (_head != null)
            {
                _headBind = _head.localRotation;
                _hasHead = true;
            }
            if (_leftUpperLeg != null && _rightUpperLeg != null)
            {
                _leftLegBind = _leftUpperLeg.localRotation;
                _rightLegBind = _rightUpperLeg.localRotation;
                _hasLegs = true;
            }

            _handRig = gameObject.GetComponent<Project.Player.RealisticHandRig>();
            if (_handRig == null) _handRig = gameObject.AddComponent<Project.Player.RealisticHandRig>();
            _handRig.Initialize(_leftLowerArm, _leftHand, _rightLowerArm, _rightHand, gameObject.layer, 1.05f, 0f);
        }

        private void LateUpdate()
        {
            if (_cheerTimer > 0f)
            {
                _cheerTimer = Mathf.Max(0f, _cheerTimer - Time.unscaledDeltaTime);
            }

            float t = Time.unscaledTime + _phase;
            float breathe = Mathf.Sin(t * 2.1f);
            bool cheering = _cheerTimer > 0f;

            if (cheering)
            {
                float hop = Mathf.Abs(Mathf.Sin(t * 9.5f)) * 0.04f * Mathf.Clamp01(_cheerTimer / 0.4f);
                transform.localPosition = _baseLocalPos + new Vector3(0f, hop, 0f);
            }
            else
            {
                transform.localPosition = Vector3.Lerp(transform.localPosition, _baseLocalPos, Time.unscaledDeltaTime * 8f);
            }

            if (_hasSpine && _spine != null)
            {
                float yaw = cheering ? Mathf.Sin(t * 6f) * 6f : Mathf.Sin(t * 0.9f) * 2.2f;
                _spine.localRotation = _spineBind * Quaternion.Euler(breathe * 1.8f, yaw, 0f);
            }
            if (_hasHead && _head != null)
            {
                float nod = cheering ? Mathf.Sin(t * 9f) * 5.5f : Mathf.Sin(t * 0.9f) * 1.6f;
                float turn = cheering ? Mathf.Cos(t * 5f) * 7f : Mathf.Sin(t * 0.6f) * 4.5f;
                _head.localRotation = _headBind * Quaternion.Euler(nod, turn, cheering ? Mathf.Sin(t * 6f) * 4f : 0f);
            }
            if (_hasLegs)
            {
                float weight = _isSelected ? Mathf.Sin(t * 3.0f) * 3.0f : Mathf.Sin(t * 1.4f) * 1.2f;
                _leftUpperLeg.localRotation = _leftLegBind * Quaternion.Euler(weight, 0f, 0f);
                _rightUpperLeg.localRotation = _rightLegBind * Quaternion.Euler(-weight, 0f, 0f);
            }

            if (cheering)
            {
                PoseWaveArm(_rightUpperArm, _rightLowerArm, _rightHand, t);
                PoseArm(_leftUpperArm, _leftLowerArm, _leftHand, -1f, breathe);
            }
            else if (_isSelected)
            {
                PoseArm(_leftUpperArm, _leftLowerArm, _leftHand, -1f, breathe * 1.2f);
                PoseReadyArm(_rightUpperArm, _rightLowerArm, _rightHand, t);
            }
            else
            {
                PoseArm(_leftUpperArm, _leftLowerArm, _leftHand, -1f, breathe);
                PoseArm(_rightUpperArm, _rightLowerArm, _rightHand, 1f, breathe);
            }

            if (_handRig != null)
            {
                Vector3 leftBackHint = -transform.right * 0.90f - transform.forward * 0.20f;
                Vector3 rightBackHint = cheering
                    ? (-transform.forward * 0.90f + transform.right * 0.25f)
                    : (transform.right * 0.90f + transform.up * 0.15f);
                Project.Player.HandPoseMode rightPose = cheering
                    ? Project.Player.HandPoseMode.WaveOpen
                    : Project.Player.HandPoseMode.Relaxed;
                _handRig.UpdateHands(
                    leftBackHint,
                    Project.Player.HandPoseMode.Relaxed,
                    0f,
                    rightBackHint,
                    rightPose,
                    cheering ? 1f : 0f,
                    t,
                    Time.unscaledDeltaTime);
            }
        }

        private void PoseWaveArm(Transform upperArm, Transform lowerArm, Transform hand, float t)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;
            float wave = Mathf.Sin(t * 11f);
            Vector3 upperDesired = transform.TransformDirection(new Vector3(0.75f, 0.28f, 0.25f)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);
            Vector3 lowerDesired = transform.TransformDirection(new Vector3(0.32f + wave * 0.36f, 0.92f, 0.22f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private void PoseReadyArm(Transform upperArm, Transform lowerArm, Transform hand, float t)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;
            float bob = Mathf.Sin(t * 2.6f) * 0.05f;
            Vector3 upperDesired = transform.TransformDirection(new Vector3(0.24f, -0.82f, 0.22f)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);
            Vector3 lowerDesired = transform.TransformDirection(new Vector3(0.04f, -0.35f + bob, 0.88f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private void PoseArm(Transform upperArm, Transform lowerArm, Transform hand, float side, float breathe)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;

            Vector3 upperDesired = transform.TransformDirection(new Vector3(side * 0.20f, -1f, 0.04f + breathe * 0.03f)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);

            Vector3 lowerDesired = transform.TransformDirection(new Vector3(side * 0.08f, -0.94f, 0.24f + breathe * 0.04f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private static void AimBoneToward(Transform bone, Transform child, Vector3 desiredWorldDir)
        {
            Vector3 currentDir = child.position - bone.position;
            if (currentDir.sqrMagnitude < 0.0001f || desiredWorldDir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion delta = Quaternion.FromToRotation(currentDir.normalized, desiredWorldDir);
            bone.rotation = delta * bone.rotation;
        }
    }
}
