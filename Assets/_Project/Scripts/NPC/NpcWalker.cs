using UnityEngine;

namespace Project.NPC
{
    [RequireComponent(typeof(CharacterController))]
    public class NpcWalker : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2.1f;
        [SerializeField] private float wanderRadius = 22f;
        [SerializeField] private float minWaitTime = 0.6f;
        [SerializeField] private float maxWaitTime = 1.8f;
        [SerializeField] private float rotationSpeed = 6f;
        [SerializeField] private float gravity = -19.62f;

        [Header("Map Scout Bounds")]
        [SerializeField] private bool useScoutBounds;
        [SerializeField] private Vector3 scoutBoundsMin;
        [SerializeField] private Vector3 scoutBoundsMax;

        [Header("Procedural Walk")]
        [SerializeField] private float limbSwingSpeed = 7f;
        [SerializeField] private float legSwingAngle = 26f;
        [SerializeField] private float armSwingAmount = 0.45f;

        [Header("Equipped Stick")]
        [SerializeField] private GameObject heldStickPrefab;

        private CharacterController _controller;
        private Animator _animator;
        private GameObject _heldStickInstance;
        private Project.Player.RealisticHandRig _handRig;
        private float _stickSwingTimer;
        private Vector3 _homePosition;
        private Vector3 _targetPosition;
        private float _waitTimer;
        private float _verticalVelocity;
        private float _walkCycle;
        private float _stuckTimer;
        private Vector3 _lastCheckPos;
        private Vector3 _lastSafePosition;
        private bool _isWaiting;
        private bool _isTalking;
        private Transform _talkTarget;
        private float _ambientTalkTimer;
        private float _talkAnimPhase;
        private float _walkBlend;
        private float _idleLookTimer;
        private float _idleLookYaw;
        private float _idleLookTargetYaw;
        private float _waveTimer;
        private float _waveCooldown;
        private float _idleSeed;
        private Transform _playerTransform;
        private int _groundCheckCounter;

        private Transform _headBone;
        private Transform _neckBone;
        private Transform _spineBone;
        private Quaternion _headBind;
        private Quaternion _neckBind;
        private Quaternion _spineBind;

        private Transform _leftUpperLeg;
        private Transform _leftLowerLeg;
        private Transform _rightUpperLeg;
        private Transform _rightLowerLeg;
        private Transform _leftUpperArm;
        private Transform _leftLowerArm;
        private Transform _leftHand;
        private Transform _rightUpperArm;
        private Transform _rightLowerArm;
        private Transform _rightHand;

        private Quaternion _leftUpperLegBind;
        private Quaternion _leftLowerLegBind;
        private Quaternion _rightUpperLegBind;
        private Quaternion _rightLowerLegBind;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _animator = GetComponentInChildren<Animator>();
            _homePosition = transform.position;
            _lastCheckPos = transform.position;
            _lastSafePosition = transform.position;
            _idleSeed = Random.Range(0f, Mathf.PI * 2f);
            _idleLookTimer = Random.Range(1.5f, 4.0f);
            _waveCooldown = Random.Range(1f, 5f);
            GameObject pObj = GameObject.Find("Player");
            if (pObj != null) _playerTransform = pObj.transform;
            CacheBones();
            InitRealisticHands();
            EquipStick(heldStickPrefab);
            PickNewWaypoint();
        }

        private void InitRealisticHands()
        {
            _handRig = gameObject.GetComponent<Project.Player.RealisticHandRig>();
            if (_handRig == null) _handRig = gameObject.AddComponent<Project.Player.RealisticHandRig>();
            float warmth = Mathf.Sin(_idleSeed) * 0.06f;
            _handRig.Initialize(_leftLowerArm, _leftHand, _rightLowerArm, _rightHand, gameObject.layer, 1.05f, warmth);
        }

        public void EquipStick(GameObject stickPrefab)
        {
            if (stickPrefab != null) heldStickPrefab = stickPrefab;
            if (heldStickPrefab == null || _heldStickInstance != null) return;

            _heldStickInstance = Instantiate(heldStickPrefab, transform);
            _heldStickInstance.name = "NpcHeldStick";
            Collider[] cols = _heldStickInstance.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                if (cols[i] != null) Destroy(cols[i]);
            }

            float rootScale = Mathf.Max(0.25f, transform.localScale.y);
            _heldStickInstance.transform.localScale = Vector3.one * (0.95f / rootScale);
        }

        public void TriggerStickSwing()
        {
            _stickSwingTimer = 0.35f;
        }

        public void SetScoutBounds(Vector3 min, Vector3 max)
        {
            useScoutBounds = true;
            scoutBoundsMin = min;
            scoutBoundsMax = max;
        }

        private void CacheBones()
        {
            if (_animator == null) return;

            _leftUpperLeg = _animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            _leftLowerLeg = _animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            _rightUpperLeg = _animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            _rightLowerLeg = _animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            _leftUpperArm = _animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            _leftLowerArm = _animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            _leftHand = _animator.GetBoneTransform(HumanBodyBones.LeftHand);
            _rightUpperArm = _animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            _rightLowerArm = _animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            _rightHand = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            _headBone = _animator.GetBoneTransform(HumanBodyBones.Head);
            _neckBone = _animator.GetBoneTransform(HumanBodyBones.Neck);
            _spineBone = _animator.GetBoneTransform(HumanBodyBones.Spine);

            if (_leftUpperLeg != null) _leftUpperLegBind = _leftUpperLeg.localRotation;
            if (_leftLowerLeg != null) _leftLowerLegBind = _leftLowerLeg.localRotation;
            if (_rightUpperLeg != null) _rightUpperLegBind = _rightUpperLeg.localRotation;
            if (_rightLowerLeg != null) _rightLowerLegBind = _rightLowerLeg.localRotation;
            if (_headBone != null) _headBind = _headBone.localRotation;
            if (_neckBone != null) _neckBind = _neckBone.localRotation;
            if (_spineBone != null) _spineBind = _spineBone.localRotation;
        }

        public void TriggerAmbientTalk(float duration)
        {
            _ambientTalkTimer = Mathf.Max(_ambientTalkTimer, duration);
        }

        public void SetTalking(bool talking, Transform target)
        {
            _isTalking = talking;
            _talkTarget = target;
        }

        public void SetPriorityTarget(Vector3 worldPos)
        {
            _isWaiting = false;
            _targetPosition = worldPos;
            _stuckTimer = 0f;
            _lastCheckPos = transform.position;
        }

        private void Update()
        {
            if (!Project.UI.MainMenuController.IsGameStarted || Time.timeScale <= 0f) return;
            if (_controller == null) return;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
                _lastSafePosition = transform.position;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            if (useScoutBounds && transform.position.y < scoutBoundsMin.y - 12f)
            {
                _controller.enabled = false;
                transform.position = _lastSafePosition + Vector3.up * 0.5f;
                _verticalVelocity = 0f;
                _controller.enabled = true;
                PickNewWaypoint();
                return;
            }

            if (_ambientTalkTimer > 0f)
            {
                _ambientTalkTimer = Mathf.Max(0f, _ambientTalkTimer - Time.deltaTime);
            }

            if (++_groundCheckCounter >= 15)
            {
                _groundCheckCounter = 0;
                EnsureOnSafeDryGround();
            }

            if (_isTalking)
            {
                FaceTarget(_talkTarget);
                _controller.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
                return;
            }

            if (_isWaiting)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0f)
                {
                    PickNewWaypoint();
                }
                _controller.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
                return;
            }

            Vector3 toTarget = _targetPosition - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.6f)
            {
                _isWaiting = true;
                _waitTimer = Random.Range(minWaitTime, maxWaitTime);
                _controller.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
                return;
            }

            Vector3 moveDir = toTarget.normalized;
            if (IsObstacleOrWaterAhead(moveDir))
            {
                PickNewWaypoint();
                _controller.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
                return;
            }

            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

            Vector3 velocity = moveDir * walkSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
            _walkCycle += Time.deltaTime * limbSwingSpeed;

            _stuckTimer += Time.deltaTime;
            if (_stuckTimer >= 2.5f)
            {
                if ((transform.position - _lastCheckPos).sqrMagnitude < 0.08f)
                {
                    PickNewWaypoint();
                }
                _lastCheckPos = transform.position;
                _stuckTimer = 0f;
            }
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (_stickSwingTimer > 0f) _stickSwingTimer = Mathf.Max(0f, _stickSwingTimer - dt);
            if (_waveTimer > 0f) _waveTimer = Mathf.Max(0f, _waveTimer - dt);
            if (_waveCooldown > 0f) _waveCooldown = Mathf.Max(0f, _waveCooldown - dt);

            bool walking = !_isTalking && !_isWaiting;
            _walkBlend = Mathf.Lerp(_walkBlend, walking ? 1f : 0f, dt * 8f);

            if (!walking && !_isTalking && _playerTransform != null && _waveCooldown <= 0f)
            {
                float sq = (_playerTransform.position - transform.position).sqrMagnitude;
                if (sq <= 6.2f * 6.2f)
                {
                    _waveTimer = 1.6f;
                    _waveCooldown = Random.Range(9f, 15f);
                }
            }

            if (_isWaiting && !_isTalking)
            {
                _idleLookTimer -= dt;
                if (_idleLookTimer <= 0f)
                {
                    _idleLookTimer = Random.Range(2.0f, 4.5f);
                    _idleLookTargetYaw = Random.Range(-22f, 22f);
                }
                _idleLookYaw = Mathf.Lerp(_idleLookYaw, _idleLookTargetYaw, dt * 3.5f);
            }
            else
            {
                _idleLookYaw = Mathf.Lerp(_idleLookYaw, 0f, dt * 6f);
            }

            float swing = Mathf.Sin(_walkCycle) * _walkBlend;
            float legAngle = swing * legSwingAngle;

            if (_leftUpperLeg != null) _leftUpperLeg.localRotation = _leftUpperLegBind * Quaternion.Euler(legAngle, 0f, 0f);
            if (_rightUpperLeg != null) _rightUpperLeg.localRotation = _rightUpperLegBind * Quaternion.Euler(-legAngle, 0f, 0f);

            float leftKnee = Mathf.Max(0f, -legAngle * 0.65f);
            float rightKnee = Mathf.Max(0f, legAngle * 0.65f);
            if (_leftLowerLeg != null) _leftLowerLeg.localRotation = _leftLowerLegBind * Quaternion.Euler(-leftKnee, 0f, 0f);
            if (_rightLowerLeg != null) _rightLowerLeg.localRotation = _rightLowerLegBind * Quaternion.Euler(-rightKnee, 0f, 0f);

            float armSwing = swing * armSwingAmount;
            bool talkingPose = _isTalking || _ambientTalkTimer > 0f;
            float breathe = Mathf.Sin(Time.time * 2.2f + _idleSeed);

            if (talkingPose)
            {
                _talkAnimPhase += dt * 8.5f;
                float nod = Mathf.Sin(_talkAnimPhase) * 6.5f + Mathf.Cos(_talkAnimPhase * 0.63f) * 3.5f;
                float tilt = Mathf.Sin(_talkAnimPhase * 0.47f) * 5.0f;
                float sway = Mathf.Sin(_talkAnimPhase * 0.35f) * 2.5f;

                if (_headBone != null) _headBone.localRotation = _headBind * Quaternion.Euler(nod, tilt, 0f);
                if (_neckBone != null) _neckBone.localRotation = _neckBind * Quaternion.Euler(nod * 0.4f, tilt * 0.35f, 0f);
                if (_spineBone != null) _spineBone.localRotation = _spineBind * Quaternion.Euler(sway, 0f, 0f);

                float gesture = Mathf.Sin(_talkAnimPhase * 0.85f) * 0.45f;
                PoseTalkingArm(_leftUpperArm, _leftLowerArm, _leftHand, -0.22f, gesture);
            }
            else
            {
                float walkLean = 4.0f * _walkBlend + breathe * 1.6f * (1f - _walkBlend);
                float walkTwist = swing * 5.5f;
                if (_headBone != null) _headBone.localRotation = _headBind * Quaternion.Euler(breathe * 1.2f, _idleLookYaw * 0.65f, 0f);
                if (_neckBone != null) _neckBone.localRotation = _neckBind * Quaternion.Euler(0f, _idleLookYaw * 0.35f, 0f);
                if (_spineBone != null) _spineBone.localRotation = _spineBind * Quaternion.Euler(walkLean, walkTwist, 0f);

                if (_waveTimer > 0f)
                {
                    PoseGreetingWaveArm(_leftUpperArm, _leftLowerArm, _leftHand, Time.time);
                }
                else
                {
                    PoseNaturalArm(_leftUpperArm, _leftLowerArm, _leftHand, -0.16f, -armSwing, false);
                }
            }
            PoseNaturalArm(_rightUpperArm, _rightLowerArm, _rightHand, 0.16f, armSwing, _heldStickInstance != null);
            PoseRealisticHands(talkingPose, dt);
            PoseHeldStick();
        }

        private void PoseRealisticHands(bool talkingPose, float dt)
        {
            if (_handRig == null) return;

            Vector3 leftBackHint;
            Project.Player.HandPoseMode leftPose;
            float leftIntensity = 0f;

            if (_waveTimer > 0f)
            {
                leftBackHint = -transform.forward * 0.90f - transform.right * 0.25f;
                leftPose = Project.Player.HandPoseMode.WaveOpen;
                leftIntensity = 1f;
            }
            else if (talkingPose)
            {
                leftBackHint = -transform.right * 0.70f - transform.up * 0.45f;
                leftPose = Project.Player.HandPoseMode.TalkGesture;
                leftIntensity = _talkAnimPhase;
            }
            else
            {
                leftBackHint = -transform.right * 0.92f - transform.forward * 0.18f;
                leftPose = Project.Player.HandPoseMode.Relaxed;
            }

            Vector3 rightBackHint = transform.right * 0.92f + transform.up * 0.15f;
            Project.Player.HandPoseMode rightPose = _heldStickInstance != null
                ? Project.Player.HandPoseMode.GripHandle
                : Project.Player.HandPoseMode.Relaxed;
            float rightIntensity = _stickSwingTimer > 0f ? 1f : 0.15f;

            _handRig.UpdateHands(
                leftBackHint,
                leftPose,
                leftIntensity,
                rightBackHint,
                rightPose,
                rightIntensity,
                Time.time + _idleSeed,
                dt);
        }

        private void PoseGreetingWaveArm(Transform upperArm, Transform lowerArm, Transform hand, float t)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;
            float wave = Mathf.Sin(t * 10.5f);
            Vector3 upperDesired = transform.TransformDirection(new Vector3(-0.78f, 0.25f, 0.26f)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);
            Vector3 lowerDesired = transform.TransformDirection(new Vector3(-0.28f + wave * 0.35f, 0.92f, 0.20f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private void PoseTalkingArm(Transform upperArm, Transform lowerArm, Transform hand, float sideOffset, float gesture)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;
            Vector3 upperDesired = transform.TransformDirection(new Vector3(sideOffset, -0.78f, 0.42f + gesture * 0.3f)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);
            Vector3 lowerDesired = transform.TransformDirection(new Vector3(sideOffset * 0.1f, -0.12f + gesture * 0.55f, 0.92f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private void PoseNaturalArm(Transform upperArm, Transform lowerArm, Transform hand, float sideOffset, float forwardSwing, bool holdingStick)
        {
            if (upperArm == null || lowerArm == null || hand == null) return;

            if (holdingStick)
            {
                float poke = _stickSwingTimer > 0f ? Mathf.Sin((_stickSwingTimer / 0.35f) * Mathf.PI) * 0.45f : 0f;
                Vector3 uDir = transform.TransformDirection(new Vector3(sideOffset * 1.05f, -0.88f, 0.22f + forwardSwing * 0.35f + poke * 0.4f)).normalized;
                AimBoneToward(upperArm, lowerArm, uDir);

                Vector3 lDir = transform.TransformDirection(new Vector3(sideOffset * 0.15f, -0.42f, 0.86f + forwardSwing * 0.25f + poke)).normalized;
                AimBoneToward(lowerArm, hand, lDir);
                return;
            }

            Vector3 upperDesired = transform.TransformDirection(new Vector3(sideOffset, -1f, forwardSwing)).normalized;
            AimBoneToward(upperArm, lowerArm, upperDesired);

            Vector3 lowerDesired = transform.TransformDirection(new Vector3(sideOffset * 0.35f, -0.92f, 0.28f + forwardSwing * 1.15f)).normalized;
            AimBoneToward(lowerArm, hand, lowerDesired);
        }

        private void PoseHeldStick()
        {
            if (_heldStickInstance == null || _rightHand == null) return;

            float poke = _stickSwingTimer > 0f ? Mathf.Sin((_stickSwingTimer / 0.35f) * Mathf.PI) * 28f : 0f;
            Vector3 stickUpDir = transform.TransformDirection(new Vector3(-0.08f, 0.68f, 0.72f)).normalized;

            if (_handRig != null)
            {
                _heldStickInstance.transform.position = _handRig.RightGripWorldPosition - stickUpDir * 0.06f;
            }
            else
            {
                Vector3 handForward = _rightLowerArm != null
                    ? (_rightHand.position - _rightLowerArm.position).normalized
                    : transform.forward;
                _heldStickInstance.transform.position = _rightHand.position + handForward * 0.03f;
            }

            Vector3 forwardProj = Vector3.ProjectOnPlane(transform.forward, stickUpDir);
            Vector3 forwardRef = forwardProj.sqrMagnitude > 0.001f ? forwardProj.normalized : transform.forward;
            _heldStickInstance.transform.rotation = Quaternion.LookRotation(forwardRef, stickUpDir) * Quaternion.Euler(poke, 0f, 0f);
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

        private void FaceTarget(Transform target)
        {
            if (target == null) return;
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotationSpeed * Time.deltaTime);
            }
        }

        private void EnsureOnSafeDryGround()
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 2.2f;
            RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 40f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            bool standingBad = false;
            bool recovered = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i].collider;
                if (col == null || col.transform.IsChildOf(transform)) continue;
                if (col.transform.root.name == "MapBoundaryWalls") continue;

                if (IsTreeOrObstacle(col.gameObject) || IsWaterName(col.gameObject))
                {
                    standingBad = true;
                    continue;
                }

                if (hits[i].normal.y > 0.6f && (standingBad || transform.position.y - hits[i].point.y > 1.0f))
                {
                    _controller.enabled = false;
                    transform.position = _lastSafePosition.y <= hits[i].point.y + 1.0f
                        ? _lastSafePosition + Vector3.up * 0.05f
                        : hits[i].point + Vector3.up * 0.05f;
                    _verticalVelocity = 0f;
                    _controller.enabled = true;
                    PickNewWaypoint();
                    recovered = true;
                }
                break;
            }

            if (standingBad && !recovered)
            {
                _controller.enabled = false;
                transform.position = _lastSafePosition + Vector3.up * 0.05f;
                _verticalVelocity = 0f;
                _controller.enabled = true;
                PickNewWaypoint();
            }
        }

        private static bool IsWaterName(GameObject obj)
        {
            Transform cur = obj != null ? obj.transform : null;
            for (int depth = 0; depth < 4 && cur != null; depth++, cur = cur.parent)
            {
                string n = cur.name;
                if (n.IndexOf("Lake", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Water", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("River", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stream", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pond", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pool", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsTreeOrObstacle(GameObject obj)
        {
            Transform cur = obj != null ? obj.transform : null;
            for (int depth = 0; depth < 4 && cur != null; depth++, cur = cur.parent)
            {
                string n = cur.name;
                if (n.IndexOf("Tree", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bush", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Leaf", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Leaves", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Branch", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pine", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Oak", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Palm", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Foliage", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Rock", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stone", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("House", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Barn", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Roof", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Fence", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Car", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Crate", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Barrel", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mountain", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Doghouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Warehouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mill", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Tent", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Watch Tower", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Fram", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Gate", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Traffic", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Cart", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Basket", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Well", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bridge", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stairs", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("GagambaShop", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("ShopStall", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Shopkeeper", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsObstacleOrWaterAhead(Vector3 dir)
        {
            float[] aheadDists = { 1.3f, 2.5f };
            for (int d = 0; d < aheadDists.Length; d++)
            {
                Vector3 probeOrigin = transform.position + dir * aheadDists[d] + Vector3.up * 3f;
                RaycastHit[] downHits = Physics.RaycastAll(probeOrigin, Vector3.down, 10f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                if (downHits.Length == 0) return true;
                System.Array.Sort(downHits, (a, b) => a.distance.CompareTo(b.distance));

                bool foundGround = false;
                for (int i = 0; i < downHits.Length; i++)
                {
                    Collider col = downHits[i].collider;
                    if (col == null || col.transform.IsChildOf(transform)) continue;
                    if (col.transform.root.name == "MapBoundaryWalls") continue;
                    if (IsWaterName(col.gameObject) || IsTreeOrObstacle(col.gameObject)) return true;
                    if (downHits[i].normal.y > 0.6f)
                    {
                        if (downHits[i].point.y < transform.position.y - 1.5f) return true;
                        foundGround = true;
                        break;
                    }
                }
                if (!foundGround) return true;
            }

            RaycastHit[] forwardHits = Physics.SphereCastAll(
                transform.position + Vector3.up * 0.75f,
                0.42f,
                dir,
                1.55f,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < forwardHits.Length; i++)
            {
                Collider col = forwardHits[i].collider;
                if (col == null || col.transform.IsChildOf(transform)) continue;
                if (forwardHits[i].normal.y > 0.75f && col.transform.root.name != "MapBoundaryWalls") continue;
                return true;
            }
            return false;
        }

        private void PickNewWaypoint()
        {
            _isWaiting = false;
            _stuckTimer = 0f;
            _lastCheckPos = transform.position;

            float rayTop = useScoutBounds ? Mathf.Max(scoutBoundsMax.y, transform.position.y) + 25f : transform.position.y + 25f;

            // Occasionally have neighborhood kids stroll over and browse near the Tindahan ng Gagamba
            Project.Gagamba.GagambaShopStall shop = Object.FindAnyObjectByType<Project.Gagamba.GagambaShopStall>();
            bool visitShop = shop != null && Random.value < 0.14f && Vector3.Distance(_homePosition, shop.transform.position) <= 36f;

            for (int i = 0; i < 24; i++)
            {
                float candX;
                float candZ;
                if (visitShop && i < 6)
                {
                    Vector2 jitter = Random.insideUnitCircle * 1.4f;
                    candX = shop.NpcVisitPosition.x + jitter.x;
                    candZ = shop.NpcVisitPosition.z + jitter.y;
                }
                else if (useScoutBounds)
                {
                    float minX = Mathf.Max(scoutBoundsMin.x, _homePosition.x - wanderRadius);
                    float maxX = Mathf.Min(scoutBoundsMax.x, _homePosition.x + wanderRadius);
                    float minZ = Mathf.Max(scoutBoundsMin.z, _homePosition.z - wanderRadius);
                    float maxZ = Mathf.Min(scoutBoundsMax.z, _homePosition.z + wanderRadius);
                    candX = Random.Range(minX, maxX);
                    candZ = Random.Range(minZ, maxZ);
                }
                else
                {
                    Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
                    candX = _homePosition.x + randomCircle.x;
                    candZ = _homePosition.z + randomCircle.y;
                }

                Vector3 candidate = new Vector3(candX, rayTop, candZ);
                RaycastHit[] hits = Physics.RaycastAll(candidate, Vector3.down, 90f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                for (int h = 0; h < hits.Length; h++)
                {
                    Collider col = hits[h].collider;
                    if (col == null || col.transform.IsChildOf(transform)) continue;
                    if (col.transform.root.name == "MapBoundaryWalls") continue;
                    if (IsWaterName(col.gameObject) || IsTreeOrObstacle(col.gameObject)) break;
                    if (hits[h].normal.y >= 0.82f)
                    {
                        Vector3 pt = hits[h].point;
                        Collider[] near = Physics.OverlapSphere(pt + Vector3.up * 0.9f, 1.1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        bool blocked = false;
                        for (int n = 0; n < near.Length; n++)
                        {
                            if (near[n] == null || near[n] == col || near[n].transform.IsChildOf(transform)) continue;
                            if (IsWaterName(near[n].gameObject) || IsTreeOrObstacle(near[n].gameObject))
                            {
                                blocked = true;
                                break;
                            }
                        }
                        if (blocked) break;

                        RaycastHit[] upHits = Physics.RaycastAll(pt + Vector3.up * 0.25f, Vector3.up, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        for (int u = 0; u < upHits.Length; u++)
                        {
                            if (upHits[u].collider != null && IsTreeOrObstacle(upHits[u].collider.gameObject))
                            {
                                blocked = true;
                                break;
                            }
                        }
                        if (blocked) break;

                        _targetPosition = pt;
                        return;
                    }
                    break;
                }
            }

            _targetPosition = _homePosition;
            _isWaiting = true;
            _waitTimer = 1.5f;
        }
    }
}
