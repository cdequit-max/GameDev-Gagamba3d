using UnityEngine;

namespace Project.Player
{
    public class FirstPersonViewModel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform cameraRig;
        [SerializeField] private GameObject heldItem;

        [Header("Hand Framing (Relative to Camera)")]
        [SerializeField] private Vector3 leftHandOffset = new Vector3(-0.24f, -0.22f, 0.45f);
        [SerializeField] private Vector3 rightHandOffset = new Vector3(0.24f, -0.22f, 0.45f);
        [SerializeField] private Vector3 leftHandEulerOffset = Vector3.zero;
        [SerializeField] private Vector3 rightHandEulerOffset = Vector3.zero;

        [Header("Equipped Weapon Framing")]
        [SerializeField] private Vector3 heldItemPositionOffset = new Vector3(0f, 0.02f, 0.06f);
        [SerializeField] private Vector3 heldItemBladeDirection = new Vector3(-0.18f, 0.78f, 0.60f);
        [SerializeField] private Vector3 heldItemRotationOffset = Vector3.zero;

        [Header("Idle Sway & Walk Bob")]
        [SerializeField] private float idleSwayAmount = 0.012f;
        [SerializeField] private float idleSwaySpeed = 1.5f;
        [SerializeField] private float walkBobAmount = 0.03f;
        [SerializeField] private float walkBobSpeed = 10f;

        [Header("Legs & Feet")]
        [SerializeField] private bool hideLegs = false;
        [SerializeField] private float legSwingAngle = 28f;

        private Transform _leftUpperArm;
        private Transform _leftLowerArm;
        private Transform _leftHand;
        private Transform _rightUpperArm;
        private Transform _rightLowerArm;
        private Transform _rightHand;
        private Transform _leftUpperLeg;
        private Transform _leftLowerLeg;
        private Transform _rightUpperLeg;
        private Transform _rightLowerLeg;
        private Transform _headBone;

        private Quaternion _leftUpperLegBind;
        private Quaternion _leftLowerLegBind;
        private Quaternion _rightUpperLegBind;
        private Quaternion _rightLowerLegBind;

        private float _swayTimer;
        private float _bobTimer;
        private float _moveBlend;
        private float _legSwingSmooth;
        private Vector2 _lookSway;
        private float _verticalOffset;
        private float _verticalVel;
        private float _equipTimer;
        private float _freeSwingTimer;
        private float _useItemTimer;
        private bool _isTaming;
        private float _tameBlend;
        private float _tameSnapTimer;
        private float _tameScoopTimer;
        private float _tameScoopDuration = 0.42f;
        private bool _tameScoopCritical;
        private bool _tameScoopParry;
        private float _tameFlinchTimer;
        private float _captureFinaleTimer;
        private bool _isMoving;
        private bool _isGrounded = true;
        private float _speedRatio;

        private int _stickTier = 1;
        private bool _isNetEquipped;
        private GameObject _stickVfxRoot;
        private Transform _stickOrbitalRing;
        private Transform _stickOrbitalRing2;
        private Transform[] _stickWisps;
        private Light _stickTipLight;
        private Material _stickBaseMat;
        private Material _netHoopMat;
        private Material _netBagMat;
        private Transform _netBagTransform;
        private Vector3 _prevNetBagWorldPos;
        private bool _hasPrevNetBagPos;
        private Vector3 _smoothedNetVel;
        private GameObject _tamePosporoProp;
        private RealisticHandRig _handRig;
        private readonly System.Collections.Generic.List<Material> _ownedFxMats = new System.Collections.Generic.List<Material>();
        private Color _stickEmissionBase;
        private float _upgradeBurstTimer;

        public Vector3 CaptureNetWorldPosition
        {
            get
            {
                if (_netBagTransform != null) return _netBagTransform.position;
                if (heldItem != null) return heldItem.transform.position;
                if (cameraRig != null) return cameraRig.position + cameraRig.forward * 0.55f - cameraRig.up * 0.08f;
                return transform.position + transform.forward * 0.55f + Vector3.up * 1.35f;
            }
        }

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (animator == null)
            {
                Debug.LogError("FirstPersonViewModel: Animator is not assigned or found.", this);
                return;
            }

            EnableOffscreenRendering();
            CacheBones();
            InitRealisticHands();
            AlignShouldersToCamera();
            AttachHeldItem();
        }

        private void Start()
        {
            AlignShouldersToCamera();
            EnsureHandsVisible();
        }

        private void InitRealisticHands()
        {
            _handRig = gameObject.GetComponent<RealisticHandRig>();
            if (_handRig == null) _handRig = gameObject.AddComponent<RealisticHandRig>();
            _handRig.Initialize(_leftLowerArm, _leftHand, _rightLowerArm, _rightHand, gameObject.layer, 1.05f, 0f);
        }

        public void EnsureHandsVisible()
        {
            if (_handRig != null) _handRig.EnsureVisibleAndLayer(gameObject.layer);
        }

        public void SetCameraRig(Transform rig)
        {
            cameraRig = rig;
            AlignShouldersToCamera();
        }

        private void AlignShouldersToCamera()
        {
            if (cameraRig == null || transform.parent == null || _leftUpperArm == null || _rightUpperArm == null)
            {
                return;
            }

            if (transform.localScale != Vector3.one)
            {
                transform.localScale = Vector3.one;
            }

            Vector3 curShoulder = transform.parent.InverseTransformPoint((_leftUpperArm.position + _rightUpperArm.position) * 0.5f);
            Vector3 targetShoulder = cameraRig.localPosition + new Vector3(0f, -0.22f, -0.10f);
            transform.localPosition += (targetShoulder - curShoulder);
        }

        private void EnableOffscreenRendering()
        {
            SkinnedMeshRenderer[] renderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer smr in renderers)
            {
                if (smr != null)
                {
                    smr.updateWhenOffscreen = true;
                }
            }
        }

        private void CacheBones()
        {
            _leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            _leftLowerArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            _leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);

            _rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            _rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            _rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);

            _leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            _leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            _rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            _rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            _headBone = animator.GetBoneTransform(HumanBodyBones.Head);

            if (_leftUpperLeg != null) _leftUpperLegBind = _leftUpperLeg.localRotation;
            if (_leftLowerLeg != null) _leftLowerLegBind = _leftLowerLeg.localRotation;
            if (_rightUpperLeg != null) _rightUpperLegBind = _rightUpperLeg.localRotation;
            if (_rightLowerLeg != null) _rightLowerLegBind = _rightLowerLeg.localRotation;

            if (_leftUpperArm == null || _leftLowerArm == null || _rightUpperArm == null || _rightLowerArm == null)
            {
                Debug.LogError("FirstPersonViewModel: Failed to cache one or more arm bones from Humanoid Avatar.", this);
            }
        }

        private void AttachHeldItem()
        {
            if (heldItem == null)
            {
                return;
            }

            if (heldItem.transform.parent != transform)
            {
                heldItem.transform.SetParent(transform, false);
                heldItem.transform.localPosition = Vector3.zero;
                heldItem.transform.localRotation = Quaternion.identity;
            }
        }

        public void EquipWeapon(GameObject weaponPrefab)
        {
            UnequipWeapon();

            if (weaponPrefab == null || _rightHand == null)
            {
                return;
            }

            heldItem = Instantiate(weaponPrefab, transform, false);
            heldItem.name = weaponPrefab.name;
            heldItem.transform.localPosition = Vector3.zero;
            heldItem.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            SetLayerRecursively(heldItem.transform, gameObject.layer);

            _equipTimer = 0.34f;
            Project.Gagamba.PosporoManager pm = Object.FindAnyObjectByType<Project.Gagamba.PosporoManager>();
            int tier = pm != null ? pm.StickTier : _stickTier;
            ApplyStickTierVisuals(tier, false);
        }

        public void ApplyStickTierVisuals(int tier, bool playUpgradeBurst = false)
        {
            _stickTier = Mathf.Max(1, tier);
            if (heldItem == null) return;

            if (_stickVfxRoot != null)
            {
                Destroy(_stickVfxRoot);
                _stickVfxRoot = null;
            }
            _stickOrbitalRing = null;
            _stickOrbitalRing2 = null;
            _stickWisps = null;
            _stickTipLight = null;

            // Compute stick shaft local Y bounds from MeshFilter
            float minY = 0f;
            float maxY = 0.62f;
            MeshFilter mf = heldItem.GetComponentInChildren<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                Bounds mb = mf.sharedMesh.bounds;
                Vector3 ls = mf.transform.localScale;
                minY = mf.transform.localPosition.y + mb.min.y * Mathf.Abs(ls.y);
                maxY = mf.transform.localPosition.y + mb.max.y * Mathf.Abs(ls.y);
                if (maxY - minY < 0.1f)
                {
                    minY = 0f;
                    maxY = 0.62f;
                }
            }
            float span = maxY - minY;

            // Tier palette
            Color baseCol;
            Color ringCol;
            Color accentCol;
            float smoothness;
            float metallic;
            switch (_stickTier)
            {
                case 1:
                    baseCol = new Color(0.48f, 0.30f, 0.14f, 1f);
                    ringCol = baseCol;
                    accentCol = Color.black;
                    smoothness = 0.25f;
                    metallic = 0.0f;
                    _stickEmissionBase = Color.black;
                    break;
                case 2:
                    baseCol = new Color(0.24f, 0.14f, 0.07f, 1f);
                    ringCol = new Color(0.88f, 0.66f, 0.18f, 1f);
                    accentCol = new Color(1.0f, 0.68f, 0.18f, 1f);
                    smoothness = 0.55f;
                    metallic = 0.25f;
                    _stickEmissionBase = accentCol * 0.45f;
                    break;
                case 3:
                    baseCol = new Color(0.11f, 0.40f, 0.24f, 1f);
                    ringCol = new Color(0.24f, 0.92f, 0.62f, 1f);
                    accentCol = new Color(0.18f, 0.96f, 0.52f, 1f);
                    smoothness = 0.72f;
                    metallic = 0.45f;
                    _stickEmissionBase = accentCol * 0.75f;
                    break;
                case 4:
                    baseCol = new Color(0.12f, 0.24f, 0.62f, 1f);
                    ringCol = new Color(0.82f, 0.92f, 1.0f, 1f);
                    accentCol = new Color(0.24f, 0.80f, 1.0f, 1f);
                    smoothness = 0.85f;
                    metallic = 0.70f;
                    _stickEmissionBase = accentCol * 1.15f;
                    break;
                default:
                    baseCol = new Color(0.86f, 0.60f, 0.12f, 1f);
                    ringCol = new Color(1.0f, 0.28f, 0.16f, 1f);
                    accentCol = new Color(1.0f, 0.78f, 0.18f, 1f);
                    smoothness = 0.92f;
                    metallic = 0.85f;
                    _stickEmissionBase = accentCol * 1.45f;
                    break;
            }

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null) litShader = Shader.Find("Standard");
            if (_stickBaseMat == null && litShader != null)
            {
                _stickBaseMat = new Material(litShader);
            }

            bool isNetPrefab = heldItem.transform.Find("SmoothSilkNetV2") != null || heldItem.transform.Find("NetHoop") != null;
            _isNetEquipped = isNetPrefab;
            _netBagTransform = null;
            if (isNetPrefab)
            {
                _netBagTransform = heldItem.transform.Find("NetHoop/NetBag");
                if (_netBagTransform == null) _netBagTransform = heldItem.transform.Find("NetHoop");
            }
            _hasPrevNetBagPos = false;
            _smoothedNetVel = Vector3.zero;
            if (_stickBaseMat != null)
            {
                _stickBaseMat.color = baseCol;
                if (_stickBaseMat.HasProperty("_BaseColor")) _stickBaseMat.SetColor("_BaseColor", baseCol);
                if (_stickBaseMat.HasProperty("_Smoothness")) _stickBaseMat.SetFloat("_Smoothness", smoothness);
                if (_stickBaseMat.HasProperty("_Metallic")) _stickBaseMat.SetFloat("_Metallic", metallic);
                if (_stickTier >= 2)
                {
                    _stickBaseMat.EnableKeyword("_EMISSION");
                    if (_stickBaseMat.HasProperty("_EmissionColor")) _stickBaseMat.SetColor("_EmissionColor", _stickEmissionBase * 0.22f);
                }
                else
                {
                    _stickBaseMat.DisableKeyword("_EMISSION");
                }

                if (!isNetPrefab)
                {
                    Renderer[] baseRends = heldItem.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < baseRends.Length; i++)
                    {
                        if (baseRends[i] != null) baseRends[i].sharedMaterial = _stickBaseMat;
                    }
                }
                else
                {
                    Transform handleTr = heldItem.transform.Find("NetHandle");
                    Renderer handleRend = handleTr != null ? handleTr.GetComponent<Renderer>() : null;
                    if (handleRend != null) handleRend.sharedMaterial = _stickBaseMat;

                    Color rimColor = _stickTier <= 1 ? new Color(0.84f, 0.89f, 0.95f, 1f) : ringCol;
                    Color rimEmit = _stickTier <= 1 ? Color.black : accentCol * 0.85f;
                    Color silkTint = _stickTier <= 1
                        ? new Color(0.93f, 0.97f, 1f, 0.86f)
                        : Color.Lerp(new Color(0.94f, 0.98f, 1f, 0.90f), accentCol, 0.20f);
                    Color silkRim = _stickTier <= 1 ? new Color(0.42f, 0.94f, 0.78f, 1f) : accentCol;
                    float glowStr = _stickTier <= 1 ? 0.28f : Mathf.Min(1.5f, 0.35f + (_stickTier - 1) * 0.28f);

                    if (_netHoopMat == null && litShader != null)
                    {
                        _netHoopMat = new Material(litShader);
                        _ownedFxMats.Add(_netHoopMat);
                    }
                    if (_netHoopMat != null)
                    {
                        _netHoopMat.color = rimColor;
                        if (_netHoopMat.HasProperty("_BaseColor")) _netHoopMat.SetColor("_BaseColor", rimColor);
                        if (_netHoopMat.HasProperty("_Smoothness")) _netHoopMat.SetFloat("_Smoothness", 0.84f);
                        if (_netHoopMat.HasProperty("_Metallic")) _netHoopMat.SetFloat("_Metallic", 0.78f);
                        if (rimEmit.maxColorComponent > 0.01f)
                        {
                            _netHoopMat.EnableKeyword("_EMISSION");
                            if (_netHoopMat.HasProperty("_EmissionColor")) _netHoopMat.SetColor("_EmissionColor", rimEmit);
                        }
                        else
                        {
                            _netHoopMat.DisableKeyword("_EMISSION");
                        }
                    }

                    Shader silkShader = Shader.Find("Project/URP/CatchNetSilk");
                    if (silkShader == null) silkShader = Shader.Find("Sprites/Default");
                    if (_netBagMat == null && silkShader != null)
                    {
                        _netBagMat = new Material(silkShader);
                        _ownedFxMats.Add(_netBagMat);
                    }
                    if (_netBagMat != null)
                    {
                        _netBagMat.color = silkTint;
                        if (_netBagMat.HasProperty("_BaseColor")) _netBagMat.SetColor("_BaseColor", silkTint);
                        if (_netBagMat.HasProperty("_RimColor")) _netBagMat.SetColor("_RimColor", silkRim);
                        if (_netBagMat.HasProperty("_GlowStrength")) _netBagMat.SetFloat("_GlowStrength", glowStr);
                        if (_netBagMat.HasProperty("_MeshDensity")) _netBagMat.SetFloat("_MeshDensity", 18f);
                    }

                    Renderer[] allRends = heldItem.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < allRends.Length; i++)
                    {
                        Renderer rend = allRends[i];
                        if (rend == null) continue;
                        string rName = rend.gameObject.name;
                        if (rName == "NetCollar" || rName.StartsWith("HoopSeg") || rName == "NetHoop")
                        {
                            if (_netHoopMat != null) rend.sharedMaterial = _netHoopMat;
                        }
                        else if (rName == "NetBag" || rName.StartsWith("NetRib") || rName == "NetBagBottom" || rName == "NetBasket")
                        {
                            if (_netBagMat != null) rend.sharedMaterial = _netBagMat;
                        }
                    }
                }
            }

            if (_stickTier <= 1) return;

            _stickVfxRoot = new GameObject("StickVfxRoot");
            _stickVfxRoot.transform.SetParent(heldItem.transform, false);

            if (isNetPrefab)
            {
                Vector3 collarPos = new Vector3(0f, 0.56f, 0f);
                GameObject netTipOrb = GameObject.CreatePrimitive(_stickTier >= 4 ? PrimitiveType.Cube : PrimitiveType.Sphere);
                netTipOrb.name = "StickTipCrystal";
                netTipOrb.transform.SetParent(_stickVfxRoot.transform, false);
                Destroy(netTipOrb.GetComponent<Collider>());
                netTipOrb.transform.localPosition = collarPos + new Vector3(0f, 0.02f, 0.025f);
                netTipOrb.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                float netOrbScale = 0.038f + (_stickTier - 2) * 0.009f;
                netTipOrb.transform.localScale = Vector3.one * netOrbScale;
                ApplySimpleStickMat(netTipOrb, accentCol, accentCol * 2.2f, 0.95f, 0.4f);

                if (_stickTier >= 3)
                {
                    GameObject netLightObj = new GameObject("StickTipLight");
                    netLightObj.transform.SetParent(_stickVfxRoot.transform, false);
                    netLightObj.transform.localPosition = collarPos + new Vector3(0f, 0.14f, 0f);
                    _stickTipLight = netLightObj.AddComponent<Light>();
                    _stickTipLight.type = LightType.Point;
                    _stickTipLight.color = accentCol;
                    _stickTipLight.range = 1.8f + (_stickTier - 3) * 0.65f;
                    _stickTipLight.intensity = 1.2f + (_stickTier - 3) * 0.55f;
                }
                if (_stickTier >= 4)
                {
                    GameObject netHalo1 = CreateStickHaloRing("StickOrbitalRing", _stickVfxRoot.transform, collarPos, 0.068f, accentCol);
                    _stickOrbitalRing = netHalo1.transform;
                }
                if (_stickTier >= 5)
                {
                    GameObject netHalo2 = CreateStickHaloRing("StickOrbitalRing2", _stickVfxRoot.transform, collarPos, 0.092f, ringCol);
                    netHalo2.transform.localRotation = Quaternion.Euler(55f, 0f, 25f);
                    _stickOrbitalRing2 = netHalo2.transform;
                }
                CreateStickParticles(_stickVfxRoot.transform, collarPos + new Vector3(0f, 0.12f, 0f), accentCol, ringCol, _stickTier);
                if (playUpgradeBurst)
                {
                    _upgradeBurstTimer = 0.65f;
                    ParticleSystem psNet = _stickVfxRoot.GetComponentInChildren<ParticleSystem>();
                    if (psNet != null) psNet.Emit(24);
                }
                SetLayerRecursively(_stickVfxRoot.transform, gameObject.layer);
                return;
            }

            // Grip & shaft metallic bands
            int ringCount = Mathf.Min(4, _stickTier);
            for (int r = 0; r < ringCount; r++)
            {
                float frac = 0.18f + r * (0.62f / Mathf.Max(1, ringCount - 1));
                GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                band.name = $"StickRing_{r}";
                band.transform.SetParent(_stickVfxRoot.transform, false);
                Destroy(band.GetComponent<Collider>());
                band.transform.localPosition = new Vector3(0f, minY + span * frac, 0f);
                band.transform.localScale = new Vector3(0.054f, 0.014f, 0.054f);
                ApplySimpleStickMat(band, ringCol, accentCol * 0.45f, 0.85f, 0.85f);
            }

            // Glowing crystal / orb tip
            Vector3 tipPos = new Vector3(0f, maxY + 0.015f, 0f);
            GameObject tipOrb = GameObject.CreatePrimitive(_stickTier >= 4 ? PrimitiveType.Cube : PrimitiveType.Sphere);
            tipOrb.name = "StickTipCrystal";
            tipOrb.transform.SetParent(_stickVfxRoot.transform, false);
            Destroy(tipOrb.GetComponent<Collider>());
            tipOrb.transform.localPosition = tipPos;
            tipOrb.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            float orbScale = 0.052f + (_stickTier - 2) * 0.012f;
            tipOrb.transform.localScale = Vector3.one * orbScale;
            ApplySimpleStickMat(tipOrb, accentCol, accentCol * 2.2f, 0.95f, 0.4f);

            // Point Light on Tier 3+
            if (_stickTier >= 3)
            {
                GameObject lightObj = new GameObject("StickTipLight");
                lightObj.transform.SetParent(_stickVfxRoot.transform, false);
                lightObj.transform.localPosition = tipPos;
                _stickTipLight = lightObj.AddComponent<Light>();
                _stickTipLight.type = LightType.Point;
                _stickTipLight.color = accentCol;
                _stickTipLight.range = 1.6f + (_stickTier - 3) * 0.65f;
                _stickTipLight.intensity = 1.2f + (_stickTier - 3) * 0.55f;
            }

            // Spinning Halo Ring on Tier 4+
            if (_stickTier >= 4)
            {
                GameObject halo1 = CreateStickHaloRing("StickOrbitalRing", _stickVfxRoot.transform, tipPos, 0.078f, accentCol);
                _stickOrbitalRing = halo1.transform;
            }
            if (_stickTier >= 5)
            {
                GameObject halo2 = CreateStickHaloRing("StickOrbitalRing2", _stickVfxRoot.transform, tipPos, 0.105f, ringCol);
                halo2.transform.localRotation = Quaternion.Euler(55f, 0f, 25f);
                _stickOrbitalRing2 = halo2.transform;
            }

            // Orbiting energy wisps on Tier 4+
            if (_stickTier >= 4)
            {
                int wispCount = _stickTier >= 5 ? 3 : 2;
                _stickWisps = new Transform[wispCount];
                for (int w = 0; w < wispCount; w++)
                {
                    GameObject wisp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    wisp.name = $"StickWisp_{w}";
                    wisp.transform.SetParent(_stickVfxRoot.transform, false);
                    Destroy(wisp.GetComponent<Collider>());
                    wisp.transform.localPosition = tipPos;
                    wisp.transform.localScale = Vector3.one * 0.022f;
                    ApplySimpleStickMat(wisp, Color.white, accentCol * 2.6f, 0.95f, 0.2f);
                    _stickWisps[w] = wisp.transform;
                }
            }

            // Particle Aura on Tier 2+
            CreateStickParticles(_stickVfxRoot.transform, tipPos, accentCol, ringCol, _stickTier);

            if (playUpgradeBurst)
            {
                _upgradeBurstTimer = 0.65f;
                ParticleSystem ps = _stickVfxRoot.GetComponentInChildren<ParticleSystem>();
                if (ps != null) ps.Emit(24);
            }

            SetLayerRecursively(_stickVfxRoot.transform, gameObject.layer);
        }

        private static void ApplyNetMeshMat(GameObject go, Color baseCol, Color emissionCol)
        {
            Renderer r = go.GetComponent<Renderer>();
            if (r == null) return;
            Shader s = Shader.Find("Sprites/Default");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            if (s == null) return;
            Material m = new Material(s);
            m.color = baseCol;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseCol);
            if (emissionCol.maxColorComponent > 0.01f && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emissionCol);
            }
            r.sharedMaterial = m;
        }

        private static void ApplySimpleStickMat(GameObject go, Color baseCol, Color emissionCol, float smoothness, float metallic)
        {
            Renderer r = go.GetComponent<Renderer>();
            if (r == null) return;
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            if (s == null) return;
            Material m = new Material(s);
            m.color = baseCol;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseCol);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (emissionCol.maxColorComponent > 0.01f)
            {
                m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emissionCol);
            }
            r.sharedMaterial = m;
        }

        private static GameObject CreateStickHaloRing(string name, Transform parent, Vector3 localPos, float radius, Color col)
        {
            GameObject ring = new GameObject(name);
            ring.transform.SetParent(parent, false);
            ring.transform.localPosition = localPos;
            int segs = 12;
            for (int i = 0; i < segs; i++)
            {
                float a = (i / (float)segs) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seg.name = $"Seg_{i}";
                seg.transform.SetParent(ring.transform, false);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                seg.transform.localScale = new Vector3(0.010f, 0.008f, (2f * Mathf.PI * radius / segs) * 0.85f);
                ApplySimpleStickMat(seg, col, col * 2.1f, 0.9f, 0.5f);
            }
            return ring;
        }

        private static void CreateStickParticles(Transform parent, Vector3 tipPos, Color c1, Color c2, int tier)
        {
            GameObject psObj = new GameObject("StickAuraParticles");
            psObj.transform.SetParent(parent, false);
            psObj.transform.localPosition = tipPos;
            ParticleSystem ps = psObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.55f + tier * 0.08f;
            main.startSpeed = 0.14f + tier * 0.05f;
            main.startSize = 0.018f + tier * 0.004f;
            main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 40;

            var emission = ps.emission;
            emission.rateOverTime = 8f + (tier - 2) * 7f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.045f;

            ParticleSystemRenderer psr = psObj.GetComponent<ParticleSystemRenderer>();
            Shader pShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (pShader == null) pShader = Shader.Find("Particles/Standard Unlit");
            if (psr != null && pShader != null)
            {
                Material pm = new Material(pShader);
                pm.color = c1;
                if (pm.HasProperty("_BaseColor")) pm.SetColor("_BaseColor", c1);
                psr.sharedMaterial = pm;
            }
        }

        public void UnequipWeapon()
        {
            if (heldItem != null)
            {
                Destroy(heldItem);
                heldItem = null;
            }
            _isNetEquipped = false;
            _netBagTransform = null;
            _hasPrevNetBagPos = false;
            _stickVfxRoot = null;
            _stickOrbitalRing = null;
            _stickOrbitalRing2 = null;
            _stickWisps = null;
            _stickTipLight = null;
        }

        private void OnDestroy()
        {
            if (_stickBaseMat != null)
            {
                Destroy(_stickBaseMat);
                _stickBaseMat = null;
            }
            for (int i = 0; i < _ownedFxMats.Count; i++)
            {
                if (_ownedFxMats[i] != null) Destroy(_ownedFxMats[i]);
            }
            _ownedFxMats.Clear();
            _netHoopMat = null;
            _netBagMat = null;
            if (_tamePosporoProp != null)
            {
                Destroy(_tamePosporoProp);
                _tamePosporoProp = null;
            }
        }

        private static void SetLayerRecursively(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            foreach (Transform child in root)
            {
                SetLayerRecursively(child, layer);
            }
        }

        public void SetMovementState(bool isMoving, bool isGrounded, float speedRatio)
        {
            _isMoving = isMoving;
            _isGrounded = isGrounded;
            _speedRatio = speedRatio;
        }

        public void SetLookInput(Vector2 lookDelta)
        {
            Vector2 target = new Vector2(
                Mathf.Clamp(-lookDelta.x * 0.0022f, -0.045f, 0.045f),
                Mathf.Clamp(-lookDelta.y * 0.0018f, -0.04f, 0.04f));
            _lookSway = Vector2.Lerp(_lookSway, target, Time.deltaTime * 14f);
        }

        public void TriggerJump()
        {
            _verticalVel = -0.35f;
        }

        public void TriggerLand()
        {
            _verticalVel = -0.58f;
        }

        public void TriggerFreeSwing()
        {
            if (_freeSwingTimer <= 0.05f && !_isTaming)
            {
                _freeSwingTimer = 0.32f;
            }
        }

        public void TriggerUseOrPickup()
        {
            _useItemTimer = 0.36f;
        }

        public void SetTaming(bool taming)
        {
            _isTaming = taming;
            if (taming)
            {
                EnsureTamePosporoProp();
            }
            else
            {
                _tameScoopTimer = 0f;
                _tameFlinchTimer = 0f;
                _captureFinaleTimer = 0f;
            }
        }

        public void TriggerTameSnap()
        {
            TriggerNetScoop(true, false, false);
        }

        public void TriggerStickPinch(bool critical)
        {
            TriggerNetScoop(true, critical, false);
        }

        public void TriggerNetScoop(bool hit, bool critical, bool counterParry)
        {
            _tameScoopDuration = counterParry ? 0.44f : (critical ? 0.40f : 0.36f);
            _tameScoopTimer = _tameScoopDuration;
            _tameScoopCritical = critical;
            _tameScoopParry = counterParry;
            _tameSnapTimer = _tameScoopDuration;
            if (!hit)
            {
                _verticalVel = -0.25f;
            }
        }

        public void TriggerBiteFlinch()
        {
            _tameFlinchTimer = 0.36f;
            _verticalVel = -0.55f;
        }

        public void TriggerCaptureFinale()
        {
            _captureFinaleTimer = 0.56f;
            _tameScoopTimer = 0f;
            _tameFlinchTimer = 0f;
        }

        private void EnsureTamePosporoProp()
        {
            if (_tamePosporoProp != null || _leftHand == null) return;

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            if (lit == null) return;

            Material boxMat = new Material(lit) { color = new Color(0.84f, 0.24f, 0.20f, 1f) };
            Material trayMat = new Material(lit) { color = new Color(0.80f, 0.65f, 0.40f, 1f) };
            Material labelMat = new Material(lit) { color = new Color(0.96f, 0.78f, 0.22f, 1f) };
            _ownedFxMats.Add(boxMat);
            _ownedFxMats.Add(trayMat);
            _ownedFxMats.Add(labelMat);

            _tamePosporoProp = new GameObject("TamePosporoProp");
            Transform posporoParent = _handRig != null && _handRig.LeftPalmAnchor != null
                ? _handRig.LeftPalmAnchor
                : (_leftHand != null ? _leftHand : transform);
            _tamePosporoProp.transform.SetParent(posporoParent, false);
            _tamePosporoProp.transform.localPosition = _handRig != null && _handRig.LeftPalmAnchor != null
                ? new Vector3(0f, -0.015f, 0.008f)
                : new Vector3(0.015f, 0.03f, 0.02f);
            _tamePosporoProp.transform.localRotation = _handRig != null && _handRig.LeftPalmAnchor != null
                ? Quaternion.Euler(6f, 12f, 0f)
                : Quaternion.Euler(14f, 24f, -12f);

            GameObject sleeve = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(sleeve.GetComponent<Collider>());
            sleeve.name = "PosporoSleeve";
            sleeve.transform.SetParent(_tamePosporoProp.transform, false);
            sleeve.transform.localScale = new Vector3(0.072f, 0.032f, 0.105f);
            sleeve.GetComponent<MeshRenderer>().sharedMaterial = boxMat;

            GameObject tray = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(tray.GetComponent<Collider>());
            tray.name = "PosporoTray";
            tray.transform.SetParent(_tamePosporoProp.transform, false);
            tray.transform.localPosition = new Vector3(0f, 0.002f, 0.028f);
            tray.transform.localScale = new Vector3(0.064f, 0.025f, 0.088f);
            tray.GetComponent<MeshRenderer>().sharedMaterial = trayMat;

            GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(band.GetComponent<Collider>());
            band.name = "PosporoLabel";
            band.transform.SetParent(_tamePosporoProp.transform, false);
            band.transform.localPosition = new Vector3(0f, 0.017f, -0.008f);
            band.transform.localScale = new Vector3(0.060f, 0.004f, 0.070f);
            band.GetComponent<MeshRenderer>().sharedMaterial = labelMat;

            SetLayerRecursively(_tamePosporoProp.transform, gameObject.layer);
            _tamePosporoProp.SetActive(false);
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            _tameBlend = Mathf.MoveTowards(_tameBlend, _isTaming ? 1f : 0f, dt / 0.24f);
            if (_tameSnapTimer > 0f) _tameSnapTimer = Mathf.Max(0f, _tameSnapTimer - dt);
            if (_tameScoopTimer > 0f) _tameScoopTimer = Mathf.Max(0f, _tameScoopTimer - dt);
            if (_tameFlinchTimer > 0f) _tameFlinchTimer = Mathf.Max(0f, _tameFlinchTimer - dt);
            if (_captureFinaleTimer > 0f) _captureFinaleTimer = Mathf.Max(0f, _captureFinaleTimer - dt);
            if (_upgradeBurstTimer > 0f) _upgradeBurstTimer = Mathf.Max(0f, _upgradeBurstTimer - dt);
            if (_equipTimer > 0f) _equipTimer = Mathf.Max(0f, _equipTimer - dt);
            if (_freeSwingTimer > 0f) _freeSwingTimer = Mathf.Max(0f, _freeSwingTimer - dt);
            if (_useItemTimer > 0f) _useItemTimer = Mathf.Max(0f, _useItemTimer - dt);

            _verticalVel += (-_verticalOffset * 68f - _verticalVel * 11f) * dt;
            _verticalOffset = Mathf.Clamp(_verticalOffset + _verticalVel * dt, -0.09f, 0.07f);
            _lookSway = Vector2.Lerp(_lookSway, Vector2.zero, dt * 8f);

            if (_tamePosporoProp != null)
            {
                bool showPosporo = _tameBlend > 0.06f;
                if (_tamePosporoProp.activeSelf != showPosporo) _tamePosporoProp.SetActive(showPosporo);
            }

            Vector3 swayOffset = ComputeSwayAndBobOffset();
            PoseArmsRelativeToCamera(swayOffset);
            PoseRealisticHands(dt);
            PoseHeldItem();
            UpdateNetClothPhysics(dt);
            AnimateStickVfx();
            AnimateOrHideLegs();
            HideHeadBone();
        }

        private void PoseRealisticHands(float dt)
        {
            if (_handRig == null) return;

            Transform refTransform = cameraRig != null ? cameraRig : transform;
            bool sprinting = _isMoving && _isGrounded && _speedRatio > 1.15f;
            float tameSmooth = _tameBlend * _tameBlend * (3f - 2f * _tameBlend);

            Vector3 leftRelaxedHint = refTransform.up * 0.65f - refTransform.right * 0.76f;
            Vector3 leftTameHint = -refTransform.up * 0.85f - refTransform.right * 0.45f;
            Vector3 leftBackHint = Vector3.Slerp(leftRelaxedHint, leftTameHint, tameSmooth);

            HandPoseMode leftPose = _tameBlend > 0.25f
                ? HandPoseMode.HoldMatchbox
                : (sprinting ? HandPoseMode.SprintClench : HandPoseMode.Relaxed);

            Vector3 rightBackHint = heldItem != null
                ? (refTransform.right * 0.84f + refTransform.up * 0.36f)
                : (refTransform.up * 0.65f + refTransform.right * 0.76f);

            HandPoseMode rightPose = heldItem != null
                ? HandPoseMode.GripHandle
                : (sprinting ? HandPoseMode.SprintClench : HandPoseMode.Relaxed);

            float rightIntensity = (_tameScoopTimer > 0f || _freeSwingTimer > 0f || _captureFinaleTimer > 0f) ? 1.0f : 0.2f;

            _handRig.UpdateHands(
                leftBackHint,
                leftPose,
                tameSmooth,
                rightBackHint,
                rightPose,
                rightIntensity,
                Time.time,
                dt);
        }

        private void UpdateNetClothPhysics(float dt)
        {
            if (_netBagTransform == null || _netBagMat == null || dt <= 0.0001f) return;

            Vector3 curWorld = _netBagTransform.position;
            if (!_hasPrevNetBagPos)
            {
                _prevNetBagWorldPos = curWorld;
                _hasPrevNetBagPos = true;
            }

            Vector3 worldVel = (curWorld - _prevNetBagWorldPos) / dt;
            _prevNetBagWorldPos = curWorld;

            Vector3 localVel = _netBagTransform.InverseTransformDirection(worldVel);
            Vector3 targetLag = Vector3.ClampMagnitude(-localVel * 0.14f, 0.34f);

            if (_tameScoopTimer > 0f)
            {
                float u = 1f - (_tameScoopTimer / Mathf.Max(0.01f, _tameScoopDuration));
                targetLag += new Vector3(0.08f * Mathf.Sin(u * Mathf.PI * 2f), -0.05f, -0.22f * Mathf.Sin(u * Mathf.PI));
            }
            else if (_captureFinaleTimer > 0f)
            {
                float u = 1f - (_captureFinaleTimer / 0.56f);
                targetLag += new Vector3(-0.12f * Mathf.Sin(u * Mathf.PI), 0.08f, -0.26f * Mathf.Sin(u * Mathf.PI));
            }

            _smoothedNetVel = Vector3.Lerp(_smoothedNetVel, targetLag, Mathf.Clamp01(dt * 12f));
            if (_netBagMat.HasProperty("_NetSwayVel"))
            {
                _netBagMat.SetVector("_NetSwayVel", new Vector4(_smoothedNetVel.x, _smoothedNetVel.y, _smoothedNetVel.z, 0f));
            }
        }

        private void AnimateStickVfx()
        {
            if (_stickVfxRoot == null) return;
            float t = Time.time;

            if (_stickOrbitalRing != null)
            {
                _stickOrbitalRing.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.2f) * 18f, t * 145f, Mathf.Cos(t * 1.8f) * 12f);
            }
            if (_stickOrbitalRing2 != null)
            {
                _stickOrbitalRing2.localRotation = Quaternion.Euler(55f + Mathf.Cos(t * 2f) * 14f, -t * 110f, 25f);
            }
            if (_stickWisps != null)
            {
                for (int i = 0; i < _stickWisps.Length; i++)
                {
                    if (_stickWisps[i] == null) continue;
                    float a = t * 4.2f + i * (Mathf.PI * 2f / _stickWisps.Length);
                    float r = 0.085f;
                    _stickWisps[i].localPosition = new Vector3(Mathf.Cos(a) * r, _stickOrbitalRing != null ? _stickOrbitalRing.localPosition.y + Mathf.Sin(a * 2f) * 0.025f : 0.62f, Mathf.Sin(a) * r);
                }
            }
            if (_stickTipLight != null)
            {
                float boost = _isTaming ? 1.55f : 1.0f;
                float burst = _upgradeBurstTimer > 0f ? 2.2f : 0f;
                _stickTipLight.intensity = (1.1f + (_stickTier - 3) * 0.5f) * boost + Mathf.Sin(t * 5.5f) * 0.25f + burst;
            }
        }

        private void PoseHeldItem()
        {
            if (heldItem == null || _rightHand == null || _rightLowerArm == null)
            {
                return;
            }

            Transform refTransform = cameraRig != null ? cameraRig : transform;
            Vector3 bladeDir = refTransform.TransformDirection(heldItemBladeDirection).normalized;
            if (_handRig != null)
            {
                heldItem.transform.position = _handRig.RightGripWorldPosition
                    - bladeDir * 0.075f
                    + refTransform.up * (heldItemPositionOffset.y * 0.35f)
                    + refTransform.right * (heldItemPositionOffset.x * 0.5f);
            }
            else
            {
                Vector3 handForward = (_rightHand.position - _rightLowerArm.position).normalized;
                heldItem.transform.position = _rightHand.position
                    + handForward * heldItemPositionOffset.z
                    + refTransform.up * heldItemPositionOffset.y
                    + refTransform.right * heldItemPositionOffset.x;
            }
            Quaternion baseRot;
            if (_isNetEquipped)
            {
                // Project forward look direction onto plane perpendicular to bamboo shaft so open hoop faces ahead & bag trails back
                Vector3 aimHint = refTransform.TransformDirection(new Vector3(-0.08f, -0.15f, 1.0f));
                Vector3 hoopForward = Vector3.ProjectOnPlane(aimHint, bladeDir);
                if (hoopForward.sqrMagnitude < 0.001f) hoopForward = refTransform.forward;
                baseRot = Quaternion.LookRotation(hoopForward.normalized, bladeDir) * Quaternion.Euler(heldItemRotationOffset);
            }
            else
            {
                Vector3 forwardDir = refTransform.TransformDirection(Vector3.right);
                baseRot = Quaternion.LookRotation(forwardDir, bladeDir) * Quaternion.Euler(heldItemRotationOffset);
            }

            float tameSmooth = _tameBlend * _tameBlend * (3f - 2f * _tameBlend);
            Quaternion idleRot = _isNetEquipped
                ? baseRot * Quaternion.Euler(4f, -8f, -6f)
                : baseRot;
            Quaternion tameReadyRot = baseRot * Quaternion.Euler(
                6f + Mathf.Cos(Time.time * 2.6f) * 3.5f,
                -8f + Mathf.Sin(Time.time * 3.1f) * 4.5f,
                Mathf.Sin(Time.time * 2.1f) * 5.0f);
            Quaternion finalRot = Quaternion.Slerp(idleRot, tameReadyRot, tameSmooth);

            if (_captureFinaleTimer > 0f)
            {
                float u = 1f - (_captureFinaleTimer / 0.56f);
                float scoop = Mathf.Sin(Mathf.Min(1f, u * 1.45f) * Mathf.PI);
                float closeTwist = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.35f) / 0.50f));
                finalRot *= Quaternion.Euler(scoop * 38f, scoop * -36f, closeTwist * -78f);
            }
            else if (_tameScoopTimer > 0f)
            {
                float u = 1f - (_tameScoopTimer / Mathf.Max(0.01f, _tameScoopDuration));
                float boost = _tameScoopParry ? 1.25f : (_tameScoopCritical ? 1.15f : 1.0f);
                if (u < 0.18f)
                {
                    float w = Mathf.Sin((u / 0.18f) * Mathf.PI * 0.5f);
                    finalRot *= Quaternion.Euler(-16f * w, 14f * w, 16f * w);
                }
                else if (u < 0.55f)
                {
                    float s = (u - 0.18f) / 0.37f;
                    float arc = Mathf.Sin(s * Mathf.PI * 0.5f);
                    finalRot *= Quaternion.Euler(Mathf.Lerp(-16f, 44f * boost, arc), Mathf.Lerp(14f, -34f * boost, arc), Mathf.Lerp(16f, -24f, arc));
                }
                else
                {
                    float r = (u - 0.55f) / 0.45f;
                    float twist = Mathf.Sin(r * Mathf.PI) * -58f;
                    float easeBack = 1f - (r * r * (3f - 2f * r));
                    finalRot *= Quaternion.Euler(44f * boost * easeBack, -34f * boost * easeBack, -24f * easeBack + twist);
                }
            }
            else if (_tameFlinchTimer > 0f)
            {
                float f = Mathf.Sin((_tameFlinchTimer / 0.36f) * Mathf.PI);
                finalRot *= Quaternion.Euler(-22f * f, 12f * f, 18f * f);
            }
            else if (_freeSwingTimer > 0f)
            {
                float u = 1f - (_freeSwingTimer / 0.32f);
                float arc = Mathf.Sin(u * Mathf.PI);
                finalRot *= Quaternion.Euler(arc * 52f - 10f, arc * -24f, arc * -34f);
            }
            else if (_equipTimer > 0f)
            {
                float e = 1f - (_equipTimer / 0.34f);
                finalRot *= Quaternion.Euler(Mathf.Lerp(-42f, 0f, e), 0f, 0f);
            }
            else if (_speedRatio > 1.15f)
            {
                finalRot *= Quaternion.Euler(14f + Mathf.Sin(_bobTimer * 2f) * 5f, 0f, -12f);
            }
            heldItem.transform.rotation = finalRot;
        }

        private Vector3 ComputeSwayAndBobOffset()
        {
            Vector3 offset = Vector3.zero;
            float dt = Time.deltaTime;

            if (idleSwayAmount > 0f)
            {
                _swayTimer += dt * idleSwaySpeed;
                offset.x += Mathf.Cos(_swayTimer * 0.5f) * idleSwayAmount;
                offset.y += Mathf.Sin(_swayTimer) * idleSwayAmount;
            }

            float targetBlend = (_isMoving && _isGrounded && walkBobAmount > 0f) ? 1f : 0f;
            _moveBlend = Mathf.Lerp(_moveBlend, targetBlend, dt * 10f);
            if (_isMoving && _isGrounded)
            {
                _bobTimer += dt * walkBobSpeed * Mathf.Max(0.5f, _speedRatio);
            }

            float bobScale = _speedRatio > 1.15f ? 1.3f : (_speedRatio < 0.85f && _speedRatio > 0.1f ? 0.65f : 1f);
            offset.x += Mathf.Cos(_bobTimer * 0.5f) * walkBobAmount * bobScale * _moveBlend;
            offset.y += Mathf.Abs(Mathf.Sin(_bobTimer)) * walkBobAmount * bobScale * _moveBlend;

            offset.x += _lookSway.x;
            offset.y += _lookSway.y + _verticalOffset;

            return offset;
        }

        private void PoseArmsRelativeToCamera(Vector3 swayOffset)
        {
            Transform refTransform = cameraRig != null ? cameraRig : transform;

            bool sprinting = _isMoving && _isGrounded && _speedRatio > 1.15f;
            bool exhausted = _isMoving && _isGrounded && _speedRatio > 0.1f && _speedRatio < 0.85f;

            Vector3 leftExtra = Vector3.zero;
            Vector3 rightExtra = Vector3.zero;

            if (sprinting)
            {
                float pump = Mathf.Sin(_bobTimer);
                leftExtra += new Vector3(0.03f, -0.02f + pump * 0.035f, 0.05f - pump * 0.055f);
                rightExtra += new Vector3(-0.02f, -0.025f - pump * 0.03f, 0.04f + pump * 0.045f);
            }
            else if (exhausted)
            {
                float sag = Mathf.Sin(_bobTimer) * 0.015f;
                leftExtra += new Vector3(0f, -0.045f + sag, -0.03f);
                rightExtra += new Vector3(0f, -0.045f - sag, -0.03f);
            }

            if (_useItemTimer > 0f)
            {
                float reach = Mathf.Sin((_useItemTimer / 0.36f) * Mathf.PI);
                leftExtra += new Vector3(0.07f * reach, 0.08f * reach, 0.14f * reach);
            }

            if (_equipTimer > 0f)
            {
                float lift = Mathf.Pow(_equipTimer / 0.34f, 1.5f);
                rightExtra += new Vector3(0f, -0.18f * lift, -0.10f * lift);
            }

            if (_freeSwingTimer > 0f)
            {
                float u = 1f - (_freeSwingTimer / 0.32f);
                float arc = Mathf.Sin(u * Mathf.PI);
                rightExtra += new Vector3(-0.14f * arc, 0.06f * Mathf.Cos(u * Mathf.PI), 0.18f * arc);
            }

            float tameSmooth = _tameBlend * _tameBlend * (3f - 2f * _tameBlend);
            if (tameSmooth > 0.001f)
            {
                Vector3 leftTameReady = new Vector3(
                    -0.01f + Mathf.Sin(Time.time * 2.2f) * 0.012f,
                    -0.01f + Mathf.Cos(Time.time * 2.8f) * 0.010f,
                    0.09f);
                if (_captureFinaleTimer > 0f)
                {
                    float cLift = Mathf.Sin((1f - _captureFinaleTimer / 0.56f) * Mathf.PI);
                    leftTameReady += new Vector3(0.09f * cLift, 0.06f * cLift, 0.08f * cLift);
                }
                else if (_tameFlinchTimer > 0f)
                {
                    float f = Mathf.Sin((_tameFlinchTimer / 0.36f) * Mathf.PI);
                    leftTameReady += new Vector3(-0.05f * f, -0.05f * f, -0.06f * f);
                }
                leftExtra += leftTameReady * tameSmooth;
            }

            PoseArmSide(
                _leftUpperArm,
                _leftLowerArm,
                _leftHand,
                refTransform,
                leftHandOffset + swayOffset + leftExtra,
                new Vector3(-0.22f, -0.32f, 0.12f),
                leftHandEulerOffset);

            if (tameSmooth > 0.001f)
            {
                Vector3 rightTameReady = new Vector3(
                    -0.05f + Mathf.Sin(Time.time * 2.4f) * 0.022f,
                    0.02f + Mathf.Cos(Time.time * 3.4f) * 0.015f,
                    0.12f);

                if (_captureFinaleTimer > 0f)
                {
                    float u = 1f - (_captureFinaleTimer / 0.56f);
                    float arc = Mathf.Sin(u * Mathf.PI);
                    rightTameReady += new Vector3(-0.14f * arc, 0.04f * arc, 0.22f * arc);
                }
                else if (_tameScoopTimer > 0f)
                {
                    float u = 1f - (_tameScoopTimer / Mathf.Max(0.01f, _tameScoopDuration));
                    float boost = _tameScoopParry ? 1.25f : (_tameScoopCritical ? 1.15f : 1.0f);
                    if (u < 0.18f)
                    {
                        float w = Mathf.Sin((u / 0.18f) * Mathf.PI * 0.5f);
                        rightTameReady += new Vector3(0.07f * w, 0.04f * w, -0.06f * w);
                    }
                    else if (u < 0.55f)
                    {
                        float s = (u - 0.18f) / 0.37f;
                        float arc = Mathf.Sin(s * Mathf.PI * 0.5f);
                        rightTameReady += new Vector3(
                            Mathf.Lerp(0.07f, -0.15f * boost, arc),
                            Mathf.Lerp(0.04f, -0.02f, arc),
                            Mathf.Lerp(-0.06f, 0.28f * boost, arc));
                    }
                    else
                    {
                        float r = (u - 0.55f) / 0.45f;
                        float easeBack = 1f - (r * r * (3f - 2f * r));
                        rightTameReady += new Vector3(-0.15f * boost * easeBack, -0.02f * easeBack, 0.28f * boost * easeBack);
                    }
                }
                else if (_tameFlinchTimer > 0f)
                {
                    float f = Mathf.Sin((_tameFlinchTimer / 0.36f) * Mathf.PI);
                    rightTameReady += new Vector3(0.07f * f, -0.05f * f, -0.09f * f);
                }

                rightExtra += rightTameReady * tameSmooth;
            }

            PoseArmSide(
                _rightUpperArm,
                _rightLowerArm,
                _rightHand,
                refTransform,
                rightHandOffset + swayOffset + rightExtra,
                new Vector3(0.22f, -0.32f, 0.12f),
                rightHandEulerOffset);
        }

        private static void PoseArmSide(
            Transform upperArm,
            Transform lowerArm,
            Transform hand,
            Transform refTransform,
            Vector3 handLocalTarget,
            Vector3 elbowLocalTarget,
            Vector3 handEulerOffset)
        {
            if (upperArm == null || lowerArm == null || hand == null)
            {
                return;
            }

            Vector3 elbowWorld = refTransform.TransformPoint(elbowLocalTarget);
            Vector3 handWorld = refTransform.TransformPoint(handLocalTarget);

            AimBoneToward(upperArm, lowerArm, elbowWorld);
            AimBoneToward(lowerArm, hand, handWorld);

            if (handEulerOffset != Vector3.zero)
            {
                hand.localRotation *= Quaternion.Euler(handEulerOffset);
            }
        }

        private static void AimBoneToward(Transform bone, Transform child, Vector3 worldTarget)
        {
            Vector3 currentDir = child.position - bone.position;
            Vector3 desiredDir = worldTarget - bone.position;

            if (currentDir.sqrMagnitude < 0.0001f || desiredDir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion delta = Quaternion.FromToRotation(currentDir.normalized, desiredDir.normalized);
            bone.rotation = delta * bone.rotation;
        }

        private void AnimateOrHideLegs()
        {
            if (hideLegs)
            {
                if (_leftUpperLeg != null) _leftUpperLeg.localScale = Vector3.zero;
                if (_rightUpperLeg != null) _rightUpperLeg.localScale = Vector3.zero;
                return;
            }

            if (_leftUpperLeg != null) _leftUpperLeg.localScale = Vector3.one;
            if (_rightUpperLeg != null) _rightUpperLeg.localScale = Vector3.one;

            float targetSwing = (_isMoving && _isGrounded)
                ? Mathf.Sin(_bobTimer) * legSwingAngle * (_speedRatio > 1.15f ? 1.25f : 1f)
                : 0f;
            _legSwingSmooth = Mathf.Lerp(_legSwingSmooth, targetSwing, Time.deltaTime * 12f);

            float airTuckUpper = !_isGrounded ? 18f : 0f;
            float airTuckKnee = !_isGrounded ? 26f : 0f;

            if (_leftUpperLeg != null)
            {
                _leftUpperLeg.localRotation = _leftUpperLegBind * Quaternion.Euler(_legSwingSmooth + airTuckUpper, 0f, 0f);
            }
            if (_rightUpperLeg != null)
            {
                _rightUpperLeg.localRotation = _rightUpperLegBind * Quaternion.Euler(-_legSwingSmooth + airTuckUpper * 0.5f, 0f, 0f);
            }

            float leftKnee = Mathf.Max(0f, -_legSwingSmooth * 0.7f) + airTuckKnee;
            float rightKnee = Mathf.Max(0f, _legSwingSmooth * 0.7f) + airTuckKnee * 0.5f;
            if (_leftLowerLeg != null)
            {
                _leftLowerLeg.localRotation = _leftLowerLegBind * Quaternion.Euler(-leftKnee, 0f, 0f);
            }
            if (_rightLowerLeg != null)
            {
                _rightLowerLeg.localRotation = _rightLowerLegBind * Quaternion.Euler(-rightKnee, 0f, 0f);
            }
        }

        private void HideHeadBone()
        {
            if (_headBone != null)
            {
                _headBone.localScale = Vector3.zero;
            }
        }
    }
}
