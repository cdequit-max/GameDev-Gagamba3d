using UnityEngine;

namespace Project.Gagamba
{
    /// <summary>
    /// World interactable shop stall ("Tindahan ng Gagamba") with animated shopkeeper, swaying lantern, and glowing display orbs.
    /// </summary>
    public class GagambaShopStall : MonoBehaviour
    {
        [Header("Shop Identity")]
        [SerializeField] private string shopName = "Tindahan ng Gagamba";
        [SerializeField] private float interactRange = 4.6f;

        [Header("Anchors & Animation")]
        [SerializeField] private Transform interactAnchor;
        [SerializeField] private Transform npcVisitAnchor;
        [SerializeField] private Transform shopkeeperTransform;
        [SerializeField] private Transform lanternTransform;
        [SerializeField] private Light lanternLight;

        private Transform _playerTransform;
        private Vector3 _shopkeeperBaseLocalPos;
        private Quaternion _shopkeeperBaseLocalRot;
        private Quaternion _lanternBaseLocalRot;
        private float _lanternBaseIntensity = 2.4f;
        private bool _hasShopkeeperBase;
        private bool _hasLanternBase;

        private Transform[] _jarOrbs;
        private Vector3[] _jarOrbBasePos;
        private Animator _keeperAnimator;
        private Transform _keeperSpine;
        private Transform _keeperHead;
        private Transform _keeperNeck;
        private Transform _keeperLUpperArm;
        private Transform _keeperLLowerArm;
        private Transform _keeperLHand;
        private Transform _keeperRUpperArm;
        private Transform _keeperRLowerArm;
        private Transform _keeperRHand;
        private Quaternion _keeperSpineBind;
        private Quaternion _keeperHeadBind;
        private Quaternion _keeperNeckBind;

        private bool _wasPlayerNear;
        private float _greetWaveTimer;

        public string ShopName => shopName;
        public float InteractRange => interactRange;
        public Vector3 InteractPosition => interactAnchor != null ? interactAnchor.position : transform.position + transform.forward * 1.4f;
        public Vector3 NpcVisitPosition => npcVisitAnchor != null ? npcVisitAnchor.position : transform.position + transform.forward * 2.4f;

        public bool IsPlayerInRange(Vector3 playerPos)
        {
            Vector3 anchor = InteractPosition;
            float dx = playerPos.x - anchor.x;
            float dz = playerPos.z - anchor.z;
            float horizDistSq = dx * dx + dz * dz;
            float dy = Mathf.Abs(playerPos.y - anchor.y);
            return horizDistSq <= interactRange * interactRange && dy <= 3.0f;
        }

        private void Start()
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) _playerTransform = p.transform;

            if (shopkeeperTransform != null)
            {
                _shopkeeperBaseLocalPos = shopkeeperTransform.localPosition;
                _shopkeeperBaseLocalRot = shopkeeperTransform.localRotation;
                _hasShopkeeperBase = true;
                CacheShopkeeperBones();
            }

            if (lanternTransform != null)
            {
                _lanternBaseLocalRot = lanternTransform.localRotation;
                _hasLanternBase = true;
            }

            if (lanternLight != null)
            {
                _lanternBaseIntensity = lanternLight.intensity;
            }

            CacheJarOrbs();
        }

        private void CacheShopkeeperBones()
        {
            _keeperAnimator = shopkeeperTransform.GetComponentInChildren<Animator>();
            if (_keeperAnimator == null) return;

            _keeperSpine = _keeperAnimator.GetBoneTransform(HumanBodyBones.Spine);
            _keeperHead = _keeperAnimator.GetBoneTransform(HumanBodyBones.Head);
            _keeperNeck = _keeperAnimator.GetBoneTransform(HumanBodyBones.Neck);
            _keeperLUpperArm = _keeperAnimator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            _keeperLLowerArm = _keeperAnimator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            _keeperLHand = _keeperAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
            _keeperRUpperArm = _keeperAnimator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            _keeperRLowerArm = _keeperAnimator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            _keeperRHand = _keeperAnimator.GetBoneTransform(HumanBodyBones.RightHand);

            if (_keeperSpine != null) _keeperSpineBind = _keeperSpine.localRotation;
            if (_keeperHead != null) _keeperHeadBind = _keeperHead.localRotation;
            if (_keeperNeck != null) _keeperNeckBind = _keeperNeck.localRotation;
        }

        private void CacheJarOrbs()
        {
            _jarOrbs = new Transform[4];
            _jarOrbBasePos = new Vector3[4];
            for (int i = 0; i < 4; i++)
            {
                Transform orb = transform.Find($"SpiderJar_Orb_{i}");
                if (orb != null)
                {
                    _jarOrbs[i] = orb;
                    _jarOrbBasePos[i] = orb.localPosition;
                }
            }
        }

        private void Update()
        {
            if (_hasLanternBase && lanternTransform != null)
            {
                float swayZ = Mathf.Sin(Time.time * 1.9f) * 3.8f;
                float swayX = Mathf.Cos(Time.time * 1.35f) * 2.1f;
                lanternTransform.localRotation = _lanternBaseLocalRot * Quaternion.Euler(swayX, 0f, swayZ);
            }

            if (lanternLight != null)
            {
                float pulse = Mathf.Sin(Time.time * 3.3f) * 0.16f + Mathf.Sin(Time.time * 7.1f) * 0.06f;
                lanternLight.intensity = Mathf.Max(0.4f, _lanternBaseIntensity + pulse);
            }

            if (_jarOrbs != null)
            {
                for (int i = 0; i < _jarOrbs.Length; i++)
                {
                    Transform orb = _jarOrbs[i];
                    if (orb == null) continue;
                    float hover = Mathf.Sin(Time.time * 2.8f + i * 1.4f) * 0.025f;
                    orb.localPosition = _jarOrbBasePos[i] + new Vector3(0f, hover, 0f);
                    float s = 0.105f + Mathf.Sin(Time.time * 4.2f + i * 1.1f) * 0.012f;
                    orb.localScale = Vector3.one * s;
                }
            }

            if (_greetWaveTimer > 0f)
            {
                _greetWaveTimer = Mathf.Max(0f, _greetWaveTimer - Time.deltaTime);
            }

            if (_hasShopkeeperBase && shopkeeperTransform != null)
            {
                float bobY = Mathf.Sin(Time.time * 2.4f) * 0.015f;
                shopkeeperTransform.localPosition = _shopkeeperBaseLocalPos + new Vector3(0f, bobY, 0f);

                Quaternion targetLocalRot = _shopkeeperBaseLocalRot;
                bool playerNear = false;
                if (_playerTransform != null)
                {
                    Vector3 toPlayer = _playerTransform.position - shopkeeperTransform.position;
                    toPlayer.y = 0f;
                    if (toPlayer.sqrMagnitude > 0.05f && toPlayer.sqrMagnitude <= 7.5f * 7.5f)
                    {
                        Vector3 localDir = transform.InverseTransformDirection(toPlayer.normalized);
                        float yaw = Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg;
                        float clampedYaw = Mathf.Clamp(yaw, -45f, 45f);
                        targetLocalRot = Quaternion.Euler(0f, clampedYaw, 0f);
                        playerNear = toPlayer.sqrMagnitude <= 6.5f * 6.5f;
                    }
                }

                if (playerNear && !_wasPlayerNear)
                {
                    _greetWaveTimer = 1.8f;
                }
                _wasPlayerNear = playerNear;

                shopkeeperTransform.localRotation = Quaternion.Slerp(
                    shopkeeperTransform.localRotation,
                    targetLocalRot,
                    Time.deltaTime * 5f);
            }
        }

        private void LateUpdate()
        {
            if (shopkeeperTransform == null) return;

            float t = Time.time;
            float breathe = Mathf.Sin(t * 2.3f);

            if (_keeperSpine != null)
            {
                _keeperSpine.localRotation = _keeperSpineBind * Quaternion.Euler(breathe * 1.8f, _wasPlayerNear ? 0f : Mathf.Sin(t * 0.8f) * 2.5f, 0f);
            }
            if (_keeperHead != null)
            {
                float nod = _greetWaveTimer > 0f ? Mathf.Sin(t * 7f) * 4.5f : breathe * 1.5f;
                float glance = _wasPlayerNear ? 0f : Mathf.Sin(t * 0.7f) * 6f;
                _keeperHead.localRotation = _keeperHeadBind * Quaternion.Euler(nod, glance, 0f);
            }
            if (_keeperNeck != null)
            {
                _keeperNeck.localRotation = _keeperNeckBind * Quaternion.Euler(breathe * 0.6f, 0f, 0f);
            }

            // Relaxed counter posture for left arm
            PoseKeeperArm(_keeperLUpperArm, _keeperLLowerArm, _keeperLHand, -0.22f, -0.88f, 0.36f, -0.06f, -0.45f, 0.84f + breathe * 0.04f);

            // Right arm: friendly counter wave when player approaches, else resting on counter
            if (_greetWaveTimer > 0f)
            {
                float wave = Mathf.Sin(t * 10.5f);
                PoseKeeperArm(_keeperRUpperArm, _keeperRLowerArm, _keeperRHand, 0.72f, 0.22f, 0.32f, 0.28f + wave * 0.34f, 0.92f, 0.24f);
            }
            else
            {
                PoseKeeperArm(_keeperRUpperArm, _keeperRLowerArm, _keeperRHand, 0.22f, -0.86f, 0.38f, 0.06f, -0.40f, 0.86f - breathe * 0.04f);
            }
        }

        private void PoseKeeperArm(Transform upper, Transform lower, Transform hand, float ux, float uy, float uz, float lx, float ly, float lz)
        {
            if (upper == null || lower == null || hand == null) return;
            Vector3 upperDir = shopkeeperTransform.TransformDirection(new Vector3(ux, uy, uz)).normalized;
            AimBoneToward(upper, lower, upperDir);
            Vector3 lowerDir = shopkeeperTransform.TransformDirection(new Vector3(lx, ly, lz)).normalized;
            AimBoneToward(lower, hand, lowerDir);
        }

        private static void AimBoneToward(Transform bone, Transform child, Vector3 desiredWorldDir)
        {
            Vector3 currentDir = child.position - bone.position;
            if (currentDir.sqrMagnitude < 0.0001f || desiredWorldDir.sqrMagnitude < 0.0001f) return;
            Quaternion delta = Quaternion.FromToRotation(currentDir.normalized, desiredWorldDir);
            bone.rotation = delta * bone.rotation;
        }
    }
}
