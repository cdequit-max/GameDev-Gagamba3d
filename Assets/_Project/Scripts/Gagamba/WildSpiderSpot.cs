using System.Collections.Generic;
using Project.Audio;
using UnityEngine;

namespace Project.Gagamba
{
    public class WildSpiderSpot : MonoBehaviour
    {
        private enum SpiderBehaviorState
        {
            Perched,
            Crawling,
            Hanging,
            ClimbingUp,
            Alert
        }

        [SerializeField] private SpiderSpeciesId speciesId = SpiderSpeciesId.Bahay;
        [SerializeField] private int level = 1;
        [SerializeField] private float interactRange = 4.2f;
        [SerializeField] private float respawnDuration = 28f;

        private GameObject _visualRoot;
        private Transform _spiderTransform;
        private Transform _webQuadTransform;
        private Transform _draglineTransform;
        private Transform _beaconTransform;
        private GameObject _tameAuraRoot;
        private GameObject _vfxAuraRoot;
        private Animator _spiderAnimator;
        private Transform _tamerTransform;
        private Transform _playerTransform;

        private float _animResetTimer;
        private readonly List<Transform> _legs = new List<Transform>();
        private readonly List<Spark> _sparks = new List<Spark>();
        private readonly List<WaveRing> _waves = new List<WaveRing>();
        private readonly List<Material> _ownedMaterials = new List<Material>();
        private Texture2D _webTexture;

        private Vector3 _baseLocalPos;
        private Vector3 _spiderBaseScale = Vector3.one;
        private float _webRadius = 0.72f;
        private bool _isActive = true;
        private bool _isBeingTamed;
        private float _respawnTimer;
        private float _phase;
        private float _recoilTimer;
        private float _ambientSparkTimer;
        private bool _announcedInitial;
        private float _playElapsed;

        private SpiderBehaviorState _behaviorState = SpiderBehaviorState.Perched;
        private Vector2 _spiderWebPos;
        private Vector2 _spiderTargetWebPos;
        private Vector2 _spiderHeading = new Vector2(0f, -1f);
        private float _webSide = 1f;
        private float _stateTimer;
        private float _hangDepth;
        private float _hangTargetDepth;
        private float _hangPauseTimer;
        private float _webShakeEnergy;
        private float _tameMoveTimer;
        private float _twitchTimer;
        private bool _wasMoving;
        private bool _isTelegraphing;
        private float _telegraphProgress;
        private float _resistanceRatio = 1f;
        private Vector2 _tameVel;
        private float _tamePauseTimer;
        private bool _isCapturing;
        private float _captureTimer;
        private const float CaptureDuration = 0.52f;
        private Vector3 _captureStartWorld;
        private Vector3 _captureTargetWorld;

        private class Spark
        {
            public GameObject go;
            public Vector3 vel;
            public Vector3 baseScale;
            public float gravityScale = 1f;
            public float life;
            public float maxLife;
        }

        private class WaveRing
        {
            public GameObject root;
            public float life;
            public float maxLife;
            public float maxScale;
        }

        public SpiderSpeciesId SpeciesId => speciesId;
        public int Level => level;
        public float InteractRange => interactRange;
        public bool IsActive => _isActive;
        public Vector3 SpiderWorldPosition => GetSpiderWorldOrigin();

        public void Configure(SpiderSpeciesId newSpecies, int newLevel)
        {
            speciesId = newSpecies;
            level = Mathf.Max(1, newLevel);
        }

        private void Start()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            BuildVisual();
        }

        private void OnDestroy()
        {
            CleanupOwnedAssets();
        }

        private void CleanupOwnedAssets()
        {
            for (int i = 0; i < _ownedMaterials.Count; i++)
            {
                if (_ownedMaterials[i] != null)
                {
                    Destroy(_ownedMaterials[i]);
                }
            }
            _ownedMaterials.Clear();

            if (_webTexture != null)
            {
                Destroy(_webTexture);
                _webTexture = null;
            }
        }

        private Material TrackMaterial(Material mat)
        {
            if (mat != null) _ownedMaterials.Add(mat);
            return mat;
        }

        private void BuildVisual()
        {
            if (_visualRoot != null) Destroy(_visualRoot);
            CleanupOwnedAssets();
            _legs.Clear();

            _visualRoot = new GameObject("Visual");
            _visualRoot.transform.SetParent(transform, false);
            _baseLocalPos = new Vector3(0f, 1.35f, 0f);
            _visualRoot.transform.localPosition = _baseLocalPos;
            _visualRoot.transform.rotation = ComputeNaturalWebRotation();

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(speciesId);
            float realScale = sp.isKing ? 0.56f : 0.40f;
            float fallbackScale = sp.isKing ? 0.86f : 0.62f;
            GameObject spider = SpiderModelBuilder.BuildSpeciesSpider(
                speciesId,
                $"Wild_{sp.displayName}",
                realScale,
                fallbackScale,
                out List<Transform> builtLegs,
                out _spiderAnimator);
            spider.transform.SetParent(_visualRoot.transform, false);
            _spiderTransform = spider.transform;
            _spiderBaseScale = _spiderTransform.localScale;
            _legs.AddRange(builtLegs);

            // Soft rim/fill light so spider facets and eyes stay visible under tree shade
            GameObject fillObj = new GameObject("SpiderFillLight");
            fillObj.transform.SetParent(_visualRoot.transform, false);
            fillObj.transform.localPosition = new Vector3(0f, 0.15f, 0.85f);
            Light fill = fillObj.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = Color.Lerp(Color.white, sp.auraColor, 0.45f);
            fill.range = 4.2f;
            fill.intensity = sp.isKing ? 2.8f : 1.9f;

            // Anchored orb cobweb plane
            GameObject web = GameObject.CreatePrimitive(PrimitiveType.Quad);
            web.name = "RadialWeb";
            Destroy(web.GetComponent<Collider>());
            web.transform.SetParent(_visualRoot.transform, false);
            float webScale = sp.isKing ? 2.25f : 1.75f;
            _webRadius = webScale * 0.43f;
            web.transform.localScale = new Vector3(webScale, webScale, 1f);
            web.transform.localPosition = Vector3.zero;
            _webQuadTransform = web.transform;

            Shader spriteShader = Shader.Find("Sprites/Default");
            _webTexture = BuildRadialWebTexture(sp.auraColor, sp.isKing || sp.hasNeonAura);
            Material webMat = TrackMaterial(new Material(spriteShader));
            webMat.mainTexture = _webTexture;
            web.GetComponent<MeshRenderer>().sharedMaterial = webMat;

            BuildWebAnchorThreads(webScale);

            // Vertical silk dragline shown only when dropping or climbing back up
            GameObject dragline = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dragline.name = "SilkDragline";
            Destroy(dragline.GetComponent<Collider>());
            dragline.transform.SetParent(_visualRoot.transform, false);
            Material dragMat = TrackMaterial(new Material(spriteShader) { color = new Color(0.96f, 0.98f, 1f, 0.72f) });
            dragline.GetComponent<MeshRenderer>().sharedMaterial = dragMat;
            dragline.SetActive(false);
            _draglineTransform = dragline.transform;

            // Subtle ambient orbital frame for neon/king spiders (pulses gently instead of spinning)
            if (sp.hasNeonAura || sp.isKing)
            {
                _vfxAuraRoot = new GameObject("VfxAura");
                _vfxAuraRoot.transform.SetParent(_visualRoot.transform, false);
                Material auraMat = TrackMaterial(new Material(spriteShader) { color = new Color(sp.auraColor.r, sp.auraColor.g, sp.auraColor.b, 0.55f) });
                int segCount = sp.isKing ? 12 : 8;
                float ringRad = sp.isKing ? 1.15f : 0.92f;
                for (int i = 0; i < segCount; i++)
                {
                    float a = (i / (float)segCount) * Mathf.PI * 2f;
                    GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(seg.GetComponent<Collider>());
                    seg.transform.SetParent(_vfxAuraRoot.transform, false);
                    seg.transform.localPosition = new Vector3(Mathf.Cos(a) * ringRad, Mathf.Sin(a) * ringRad, -0.04f);
                    seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                    seg.transform.localScale = sp.isKing ? new Vector3(0.024f, 0.18f, 0.024f) : new Vector3(0.02f, 0.14f, 0.02f);
                    seg.GetComponent<MeshRenderer>().sharedMaterial = auraMat;
                }
            }

            // Golden capture halo shown only while taming
            _tameAuraRoot = new GameObject("TameMotes");
            _tameAuraRoot.transform.SetParent(_visualRoot.transform, false);
            Material moteMat = TrackMaterial(new Material(spriteShader) { color = new Color(1f, 0.86f, 0.24f, 0.92f) });
            for (int i = 0; i < 12; i++)
            {
                float a = (i / 12f) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(_tameAuraRoot.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.86f, Mathf.Sin(a) * 0.86f, 0.06f);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                seg.transform.localScale = new Vector3(0.024f, 0.14f, 0.024f);
                seg.GetComponent<MeshRenderer>().sharedMaterial = moteMat;
            }
            _tameAuraRoot.SetActive(false);

            // Subtle stationary marker diamond above web
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beacon.name = "SpiderBeacon";
            Destroy(beacon.GetComponent<Collider>());
            beacon.transform.SetParent(_visualRoot.transform, false);
            beacon.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            beacon.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            beacon.transform.localScale = Vector3.one * 0.16f;
            beacon.GetComponent<MeshRenderer>().sharedMaterial = TrackMaterial(new Material(spriteShader) { color = sp.auraColor });
            _beaconTransform = beacon.transform;

            ResetIdleBehaviorState();
            ApplySpiderTransform(0f);
        }

        private void ResetIdleBehaviorState()
        {
            _behaviorState = SpiderBehaviorState.Perched;
            _spiderWebPos = Vector2.zero;
            _spiderTargetWebPos = Vector2.zero;
            float angleJitter = Random.Range(-0.35f, 0.35f);
            _spiderHeading = new Vector2(Mathf.Sin(angleJitter), -Mathf.Cos(angleJitter));
            _webSide = 1f;
            _hangDepth = 0f;
            _hangTargetDepth = 0f;
            _stateTimer = Random.Range(1.8f, 4.8f);
            _twitchTimer = Random.Range(1.2f, 3.2f);
            _wasMoving = false;
            if (_draglineTransform != null) _draglineTransform.gameObject.SetActive(false);
        }

        private Quaternion ComputeNaturalWebRotation()
        {
            Vector3 worldCenter = transform.position + _baseLocalPos;
            Vector3 awaySum = Vector3.zero;
            float bestHitDist = float.MaxValue;
            Vector3 nearestDir = Vector3.zero;

            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                if (TryRaycastEnvironmentAnchor(worldCenter, dir, 5.0f, out RaycastHit hit))
                {
                    float weight = 1f / Mathf.Max(0.4f, hit.distance);
                    awaySum -= dir * weight;
                    if (hit.distance < bestHitDist)
                    {
                        bestHitDist = hit.distance;
                        nearestDir = dir;
                    }
                }
            }

            if (awaySum.sqrMagnitude > 0.01f)
            {
                Vector3 outward = awaySum.normalized;
                float baseYaw = Mathf.Atan2(outward.x, outward.z) * Mathf.Rad2Deg;
                float tiltYaw = Mathf.Sin(transform.position.x * 1.7f + transform.position.z * 2.3f) * 14f;
                if (nearestDir.sqrMagnitude > 0.1f && Vector3.Dot(outward, nearestDir) > 0.5f)
                {
                    baseYaw += 180f;
                }
                return Quaternion.Euler(0f, baseYaw + tiltYaw, 0f);
            }

            float seededYaw = Mathf.Abs(Mathf.Sin(transform.position.x * 12.9898f + transform.position.z * 78.233f) * 43758.5453f) % 360f;
            return Quaternion.Euler(0f, seededYaw, 0f);
        }

        private void BuildWebAnchorThreads(float webScale)
        {
            Shader spriteShader = Shader.Find("Sprites/Default");
            Material threadMat = TrackMaterial(new Material(spriteShader) { color = new Color(0.95f, 0.97f, 1f, 0.46f) });

            float edgeRadius = webScale * 0.44f;
            float[] edgeAnglesDeg = { 32f, 90f, 148f, 212f, 270f, 328f };

            GameObject threadsRoot = new GameObject("WebAnchorThreads");
            threadsRoot.transform.SetParent(_visualRoot.transform, false);

            for (int i = 0; i < edgeAnglesDeg.Length; i++)
            {
                float rad = edgeAnglesDeg[i] * Mathf.Deg2Rad;
                Vector3 localEdge = new Vector3(Mathf.Cos(rad) * edgeRadius, Mathf.Sin(rad) * edgeRadius, 0f);
                Vector3 worldEdge = _visualRoot.transform.TransformPoint(localEdge);

                Vector3 outDirLocal = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad) * 0.85f - 0.15f, -0.35f).normalized;
                Vector3 outDirWorld = _visualRoot.transform.TransformDirection(outDirLocal);

                Vector3 worldTarget;
                if (TryRaycastEnvironmentAnchor(worldEdge, outDirWorld, 4.2f, out RaycastHit hit))
                {
                    worldTarget = hit.point;
                }
                else if (Mathf.Sin(rad) <= 0.15f)
                {
                    Vector3 downDir = (outDirWorld * 0.6f + Vector3.down * 0.8f).normalized;
                    if (TryRaycastEnvironmentAnchor(worldEdge, downDir, 4.5f, out RaycastHit groundHit))
                    {
                        worldTarget = groundHit.point;
                    }
                    else
                    {
                        continue;
                    }
                }
                else
                {
                    Vector3 upLocal = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad) + 0.5f, -0.25f).normalized;
                    Vector3 upWorld = _visualRoot.transform.TransformDirection(upLocal);
                    if (TryRaycastEnvironmentAnchor(worldEdge, upWorld, 5.5f, out RaycastHit canopyHit))
                    {
                        worldTarget = canopyHit.point;
                    }
                    else
                    {
                        continue;
                    }
                }

                float len = Vector3.Distance(worldEdge, worldTarget);
                if (len < 0.08f) continue;

                GameObject thread = GameObject.CreatePrimitive(PrimitiveType.Cube);
                thread.name = $"AnchorSilk_{i}";
                Destroy(thread.GetComponent<Collider>());
                thread.transform.SetParent(threadsRoot.transform, true);
                thread.transform.position = (worldEdge + worldTarget) * 0.5f;
                thread.transform.rotation = Quaternion.FromToRotation(Vector3.up, (worldTarget - worldEdge).normalized);
                thread.transform.localScale = new Vector3(0.007f, len, 0.007f);
                thread.GetComponent<MeshRenderer>().sharedMaterial = threadMat;
            }
        }

        private bool TryRaycastEnvironmentAnchor(Vector3 origin, Vector3 dir, float maxDistance, out RaycastHit bestHit)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, dir.normalized, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];
                if (hit.collider == null || hit.distance < 0.05f) continue;
                Transform root = hit.collider.transform.root;
                string rootName = root.name;
                if (root == transform.root
                    || rootName == "MapGrass"
                    || rootName == "GrassContainer"
                    || rootName == "MapBoundaryWalls"
                    || rootName == "CharacterPreviewStage"
                    || rootName == "WildSpiders"
                    || rootName == "NPCs"
                    || rootName == "Player")
                {
                    continue;
                }

                bestHit = hit;
                return true;
            }

            bestHit = default;
            return false;
        }

        public void PlayCounterAttack(Vector3 playerPos)
        {
            _recoilTimer = 0.25f;
            _webShakeEnergy = 1f;
            if (_spiderAnimator != null)
            {
                _spiderAnimator.CrossFadeInFixedTime("Attack", 0.06f);
                _animResetTimer = 0.65f;
            }
            Color col = new Color(0.95f, 0.22f, 0.30f, 1f);
            Material mat = TrackMaterial(new Material(Shader.Find("Sprites/Default")) { color = col });
            Vector3 origin = GetSpiderWorldOrigin();
            Vector3 toPlayer = (playerPos + Vector3.up * 1.3f - origin).normalized;

            SpawnTameShockwave(origin, col, 1.15f);
            for (int i = 0; i < 10; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());
                cube.transform.position = origin;
                Vector3 s = Vector3.one * 0.08f;
                cube.transform.localScale = s;
                cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
                Vector3 vel = toPlayer * Random.Range(3.4f, 5.4f) + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(-0.4f, 0.8f), Random.Range(-0.8f, 0.8f));
                _sparks.Add(new Spark { go = cube, vel = vel, baseScale = s, gravityScale = 0.7f, life = 0.45f, maxLife = 0.45f });
            }
        }

        public void SetBeingTamed(bool taming, Transform tamer = null)
        {
            _isBeingTamed = taming;
            _tamerTransform = tamer;
            if (_tameAuraRoot != null) _tameAuraRoot.SetActive(taming);

            if (taming)
            {
                _hangDepth = 0f;
                if (_draglineTransform != null) _draglineTransform.gameObject.SetActive(false);
                _tameMoveTimer = 0.35f;
                _tamePauseTimer = 0f;
                _tameVel = Vector2.zero;
                _isTelegraphing = false;
                _telegraphProgress = 0f;
                _isCapturing = false;
                _resistanceRatio = 1f;
                _spiderTargetWebPos = Vector2.zero;
                _behaviorState = SpiderBehaviorState.Alert;

                if (_tamerTransform != null && _visualRoot != null)
                {
                    Vector3 toTamer = _tamerTransform.position - _visualRoot.transform.position;
                    _webSide = Vector3.Dot(_visualRoot.transform.forward, toTamer) >= 0f ? 1f : -1f;
                }
            }
            else
            {
                _isTelegraphing = false;
                _telegraphProgress = 0f;
                _isCapturing = false;
                if (_spiderTransform != null) _spiderTransform.localScale = _spiderBaseScale;
                _behaviorState = SpiderBehaviorState.Perched;
                _stateTimer = Random.Range(1.8f, 3.6f);
            }

            if (_spiderAnimator != null)
            {
                _spiderAnimator.CrossFadeInFixedTime(taming ? "Walk" : "Idle", 0.15f);
            }
        }

        public void SetResistanceRatio(float ratio)
        {
            _resistanceRatio = Mathf.Clamp01(ratio);
        }

        public void SetTelegraphingAttack(bool active, float progress)
        {
            _isTelegraphing = active;
            _telegraphProgress = active ? Mathf.Clamp01(progress) : 0f;
            if (active)
            {
                _webShakeEnergy = Mathf.Max(_webShakeEnergy, 0.55f);
            }
        }

        public void BeginCaptureSequence(Vector3 targetWorldPos)
        {
            if (_spiderTransform == null) return;
            _isTelegraphing = false;
            _telegraphProgress = 0f;
            _isCapturing = true;
            _captureTimer = 0f;
            _captureStartWorld = _spiderTransform.position;
            _captureTargetWorld = targetWorldPos;
            PlayCaptureEffect(true);
        }

        public void PlayPinchRecoil(bool critical, bool counterParry = false)
        {
            _recoilTimer = (critical || counterParry) ? 0.34f : 0.22f;
            _webShakeEnergy = (critical || counterParry) ? 1f : 0.72f;
            _isTelegraphing = false;
            _telegraphProgress = 0f;
            if (_spiderAnimator != null)
            {
                _spiderAnimator.CrossFadeInFixedTime("TakeDamage", 0.05f);
                _animResetTimer = 0.45f;
            }
            Color col = counterParry
                ? new Color(0.28f, 0.92f, 1.0f, 1f)
                : (critical ? new Color(1f, 0.86f, 0.24f, 1f) : new Color(0.28f, 0.94f, 0.56f, 1f));
            Shader fx = Shader.Find("Sprites/Default");
            Material mat = TrackMaterial(new Material(fx) { color = col });
            Material whiteMat = TrackMaterial(new Material(fx) { color = Color.white });
            Vector3 origin = GetSpiderWorldOrigin();

            SpawnTameShockwave(origin, col, counterParry ? 1.65f : (critical ? 1.45f : 1.05f));

            Quaternion slashBasis = _visualRoot != null ? _visualRoot.transform.rotation : Quaternion.identity;
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject slash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(slash.GetComponent<Collider>());
                slash.transform.position = origin + (_visualRoot != null ? _visualRoot.transform.forward * (_webSide * 0.25f) : Vector3.zero);
                slash.transform.rotation = slashBasis * Quaternion.Euler(0f, 0f, side * 42f);
                Vector3 ss = new Vector3(critical ? 0.95f : 0.72f, critical ? 0.055f : 0.04f, 0.03f);
                slash.transform.localScale = ss;
                slash.GetComponent<MeshRenderer>().sharedMaterial = critical ? mat : whiteMat;
                _sparks.Add(new Spark { go = slash, vel = Vector3.up * 0.25f, baseScale = ss, gravityScale = 0f, life = 0.20f, maxLife = 0.20f });
            }

            int count = critical ? 14 : 9;
            for (int i = 0; i < count; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());
                cube.transform.position = origin;
                Vector3 s = Vector3.one * (critical ? 0.075f : 0.06f);
                cube.transform.localScale = s;
                cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
                Vector3 vel = new Vector3(Random.Range(-2.4f, 2.4f), Random.Range(0.9f, 2.9f), Random.Range(-2.4f, 2.4f));
                _sparks.Add(new Spark { go = cube, vel = vel, baseScale = s, gravityScale = 1f, life = 0.42f, maxLife = 0.42f });
            }
        }

        public void PlayCaptureEffect(bool success)
        {
            Color col = success ? new Color(0.25f, 0.95f, 0.55f, 1f) : new Color(0.95f, 0.35f, 0.35f, 1f);
            Material mat = TrackMaterial(new Material(Shader.Find("Sprites/Default")) { color = col });
            Vector3 origin = GetSpiderWorldOrigin();

            SpawnTameShockwave(origin, col, 1.8f);
            for (int i = 0; i < 16; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());
                cube.transform.position = origin;
                Vector3 s = Vector3.one * 0.085f;
                cube.transform.localScale = s;
                cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
                Vector3 vel = new Vector3(Random.Range(-2.8f, 2.8f), Random.Range(0.8f, 3.6f), Random.Range(-2.8f, 2.8f));
                _sparks.Add(new Spark { go = cube, vel = vel, baseScale = s, gravityScale = 0.85f, life = 0.55f, maxLife = 0.55f });
            }
        }

        private Vector3 GetSpiderWorldOrigin()
        {
            if (_spiderTransform != null) return _spiderTransform.position;
            if (_visualRoot != null) return _visualRoot.transform.position;
            return transform.position + Vector3.up * 1.35f;
        }

        private void SpawnTameShockwave(Vector3 origin, Color col, float maxScale)
        {
            GameObject ring = new GameObject("TameShockwave");
            ring.transform.position = origin;
            ring.transform.rotation = _visualRoot != null ? _visualRoot.transform.rotation : Quaternion.identity;
            ring.transform.localScale = Vector3.one * 0.3f;

            Material mat = TrackMaterial(new Material(Shader.Find("Sprites/Default")) { color = col });
            const int segs = 12;
            for (int i = 0; i < segs; i++)
            {
                float a = (i / (float)segs) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(ring.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.55f, Mathf.Sin(a) * 0.55f, 0.08f);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                seg.transform.localScale = new Vector3(0.03f, 0.16f, 0.03f);
                seg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            _waves.Add(new WaveRing { root = ring, life = 0.28f, maxLife = 0.28f, maxScale = maxScale });
        }

        private void Update()
        {
            if (!Project.UI.MainMenuController.IsGameStarted) return;

            UpdateSparks();

            if (!_isActive)
            {
                _respawnTimer -= Time.deltaTime;
                if (_respawnTimer <= 0f)
                {
                    _isActive = true;
                    ResetIdleBehaviorState();
                    ApplySpiderTransform(0f);
                    if (_visualRoot != null) _visualRoot.SetActive(true);
                    AnnounceIfKing();
                }
                return;
            }

            _playElapsed += Time.deltaTime;
            SpiderSpeciesData spData = GagambaCatalog.GetSpecies(speciesId);
            if (!_announcedInitial && spData.isKing && _playElapsed > 5f)
            {
                _announcedInitial = true;
                AnnounceIfKing();
            }

            if (_vfxAuraRoot != null)
            {
                float auraPulse = 0.96f + Mathf.Sin((Time.time + _phase) * 2.1f) * 0.05f;
                _vfxAuraRoot.transform.localScale = Vector3.one * auraPulse;
            }

            if (_beaconTransform != null)
            {
                float beaconBob = Mathf.Sin((Time.time + _phase) * 1.8f) * 0.05f;
                _beaconTransform.localPosition = new Vector3(0f, 1.55f + beaconBob, 0f);
                float beaconScale = 0.15f + Mathf.Sin((Time.time + _phase) * 2.5f) * 0.015f;
                _beaconTransform.localScale = Vector3.one * beaconScale;
            }

            if (spData.isKing || spData.hasNeonAura || _isBeingTamed)
            {
                _ambientSparkTimer -= Time.deltaTime;
                if (_ambientSparkTimer <= 0f)
                {
                    _ambientSparkTimer = _isBeingTamed ? 0.25f : (spData.isKing ? 0.35f : 0.70f);
                    SpawnAmbientVfxMote(spData.auraColor);
                }
            }

            if (_spiderAnimator != null && _animResetTimer > 0f)
            {
                _animResetTimer -= Time.deltaTime;
                if (_animResetTimer <= 0f)
                {
                    bool movingNow = _isBeingTamed
                        || _behaviorState == SpiderBehaviorState.Crawling
                        || _behaviorState == SpiderBehaviorState.ClimbingUp;
                    _wasMoving = movingNow;
                    SetSpiderAnimState(movingNow);
                }
            }

            if (_visualRoot != null)
            {
                float dt = Time.deltaTime;
                if (_recoilTimer > 0f) _recoilTimer = Mathf.Max(0f, _recoilTimer - dt);
                _webShakeEnergy = Mathf.Max(0f, _webShakeEnergy - dt * 2.6f);

                float webZFlex = UpdateCobwebBreezeAndShake();
                UpdateNaturalSpiderBehavior(dt, webZFlex);
            }
        }

        private float UpdateCobwebBreezeAndShake()
        {
            if (_webQuadTransform == null) return 0f;

            float t = Time.time + _phase;
            float breezeZ = Mathf.Sin(t * 0.9f) * 0.012f;
            float breezePitch = Mathf.Sin(t * 0.75f) * 1.4f;
            float breezeYaw = Mathf.Cos(t * 0.62f) * 1.2f;

            float shakeZ = _webShakeEnergy > 0.001f ? Mathf.Sin(Time.time * 42f) * 0.032f * _webShakeEnergy : 0f;
            float shakeRoll = _webShakeEnergy > 0.001f ? Mathf.Cos(Time.time * 38f) * 2.8f * _webShakeEnergy : 0f;

            _webQuadTransform.localPosition = new Vector3(0f, 0f, breezeZ + shakeZ);
            _webQuadTransform.localRotation = Quaternion.Euler(breezePitch, breezeYaw, shakeRoll);
            return breezeZ + shakeZ;
        }

        private void UpdateNaturalSpiderBehavior(float dt, float webZOffset)
        {
            if (_spiderTransform == null) return;

            bool isMoving = false;
            if (_isBeingTamed)
            {
                isMoving = UpdateTamingSpiderMotion(dt);
            }
            else
            {
                isMoving = UpdateIdleOrbWeaverMotion(dt);
            }

            if (_animResetTimer <= 0f && isMoving != _wasMoving)
            {
                _wasMoving = isMoving;
                SetSpiderAnimState(isMoving);
            }

            ApplySpiderTransform(webZOffset);
            UpdateDraglineVisual();
            UpdateTameAuraVisual(dt);
            AnimateFallbackLegs(isMoving);
        }

        private bool UpdateTamingSpiderMotion(float dt)
        {
            if (_isCapturing)
            {
                _captureTimer += dt;
                return true;
            }

            if (_tamerTransform != null && _visualRoot != null)
            {
                Vector3 toTamer = _tamerTransform.position - _visualRoot.transform.position;
                _webSide = Vector3.Dot(_visualRoot.transform.forward, toTamer) >= 0f ? 1f : -1f;
            }

            if (_isTelegraphing)
            {
                _tameVel = Vector2.Lerp(_tameVel, Vector2.zero, dt * 12f);
                Vector2 pullBack = -_spiderHeading * (0.08f * dt);
                _spiderWebPos = Vector2.ClampMagnitude(_spiderWebPos + pullBack, 0.26f);
                _webShakeEnergy = Mathf.Max(_webShakeEnergy, 0.32f + _telegraphProgress * 0.45f);
                return false;
            }

            // Agitation decreases progressively as spider tires & calms
            float calmFactor = Mathf.Lerp(0.45f, 1.0f, _resistanceRatio);

            if (_tamePauseTimer > 0f)
            {
                _tamePauseTimer -= dt;
                _tameVel = Vector2.Lerp(_tameVel, Vector2.zero, dt * 10f);
                _spiderWebPos += _tameVel * dt;
                return _tameVel.magnitude > 0.05f;
            }

            _tameMoveTimer -= dt;
            if (_tameMoveTimer <= 0f)
            {
                _tameMoveTimer = Random.Range(0.55f, 1.15f);
                _tamePauseTimer = Random.Range(0.14f, 0.34f);
                float a = Random.Range(0f, Mathf.PI * 2f);
                float r = Random.Range(0.08f, 0.24f) * calmFactor;
                _spiderTargetWebPos = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }

            Vector2 toTarget = _spiderTargetWebPos - _spiderWebPos;
            float dist = toTarget.magnitude;
            Vector2 desiredVel = dist > 0.015f ? (toTarget / dist) * (0.72f * calmFactor) : Vector2.zero;
            _tameVel = Vector2.Lerp(_tameVel, desiredVel, dt * 8.5f);
            _spiderWebPos += _tameVel * dt;

            if (_tameVel.sqrMagnitude > 0.004f)
            {
                _spiderHeading = RotateHeadingToward(_spiderHeading, _tameVel.normalized, 340f * dt);
                _webShakeEnergy = Mathf.Max(_webShakeEnergy, 0.14f * calmFactor);
                return true;
            }

            return false;
        }

        private bool UpdateIdleOrbWeaverMotion(float dt)
        {
            if (_playerTransform == null)
            {
                GameObject playerObj = GameObject.Find("Player");
                if (playerObj != null) _playerTransform = playerObj.transform;
            }

            float alertDist = interactRange * 1.35f;
            bool playerNearby = _playerTransform != null
                && Vector3.Distance(_playerTransform.position, transform.position) <= alertDist;

            if (playerNearby)
            {
                if (_behaviorState == SpiderBehaviorState.Hanging)
                {
                    _behaviorState = SpiderBehaviorState.ClimbingUp;
                }
                else if (_behaviorState != SpiderBehaviorState.ClimbingUp)
                {
                    _behaviorState = SpiderBehaviorState.Alert;
                }
            }
            else if (_behaviorState == SpiderBehaviorState.Alert)
            {
                _behaviorState = SpiderBehaviorState.Perched;
                _stateTimer = Random.Range(1.8f, 3.8f);
            }

            switch (_behaviorState)
            {
                case SpiderBehaviorState.Alert:
                {
                    if (_playerTransform != null && _visualRoot != null)
                    {
                        Vector3 localToPlayer = _visualRoot.transform.InverseTransformDirection(_playerTransform.position - _visualRoot.transform.position);
                        Vector2 look2D = new Vector2(localToPlayer.x, localToPlayer.y);
                        if (look2D.sqrMagnitude > 0.01f)
                        {
                            _spiderHeading = RotateHeadingToward(_spiderHeading, look2D.normalized, 220f * dt);
                        }
                    }

                    _twitchTimer -= dt;
                    if (_twitchTimer <= 0f)
                    {
                        _twitchTimer = Random.Range(0.9f, 1.8f);
                        _webShakeEnergy = Mathf.Max(_webShakeEnergy, 0.14f);
                    }
                    return false;
                }

                case SpiderBehaviorState.Perched:
                {
                    _stateTimer -= dt;
                    _twitchTimer -= dt;
                    if (_twitchTimer <= 0f)
                    {
                        _twitchTimer = Random.Range(1.8f, 4.0f);
                        float nudge = Random.Range(-0.18f, 0.18f);
                        _spiderHeading = RotateVector2(_spiderHeading, nudge);
                    }

                    if (_stateTimer <= 0f)
                    {
                        if (_spiderWebPos.magnitude <= 0.25f && Random.value < 0.22f)
                        {
                            _behaviorState = SpiderBehaviorState.Hanging;
                            _hangTargetDepth = Random.Range(0.36f, 0.62f);
                            _hangPauseTimer = Random.Range(1.4f, 2.5f);
                            if (_draglineTransform != null) _draglineTransform.gameObject.SetActive(true);
                        }
                        else
                        {
                            _behaviorState = SpiderBehaviorState.Crawling;
                            if (_spiderWebPos.magnitude > _webRadius * 0.55f)
                            {
                                _spiderTargetWebPos = new Vector2(Random.Range(-0.12f, 0.12f), Random.Range(-0.12f, 0.12f));
                            }
                            else
                            {
                                float spokeIdx = Random.Range(0, 14);
                                float a = (spokeIdx / 14f) * Mathf.PI * 2f + Random.Range(-0.12f, 0.12f);
                                float r = Random.Range(0.18f, 0.44f) * _webRadius * 2f;
                                r = Mathf.Min(r, _webRadius * 0.88f);
                                _spiderTargetWebPos = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
                            }
                        }
                    }
                    return false;
                }

                case SpiderBehaviorState.Crawling:
                {
                    Vector2 toTarget = _spiderTargetWebPos - _spiderWebPos;
                    float dist = toTarget.magnitude;
                    if (dist < 0.025f)
                    {
                        _spiderWebPos = _spiderTargetWebPos;
                        _behaviorState = SpiderBehaviorState.Perched;
                        _stateTimer = Random.Range(2.4f, 5.4f);
                        return false;
                    }

                    Vector2 desiredDir = toTarget / dist;
                    _spiderHeading = RotateHeadingToward(_spiderHeading, desiredDir, 260f * dt);
                    float alignment = Vector2.Dot(_spiderHeading, desiredDir);
                    if (alignment > 0.88f)
                    {
                        float burst = 0.72f + 0.28f * Mathf.Sin(Time.time * 12f + _phase);
                        float speed = Mathf.Lerp(0.42f, 0.78f, burst);
                        float step = Mathf.Min(dist, speed * dt);
                        _spiderWebPos += desiredDir * step;
                        _webShakeEnergy = Mathf.Max(_webShakeEnergy, 0.16f);
                    }
                    return true;
                }

                case SpiderBehaviorState.Hanging:
                {
                    _spiderHeading = RotateHeadingToward(_spiderHeading, new Vector2(0f, -1f), 200f * dt);
                    if (_hangDepth < _hangTargetDepth - 0.01f)
                    {
                        _hangDepth = Mathf.Min(_hangTargetDepth, _hangDepth + 0.32f * dt);
                        return false;
                    }

                    _hangPauseTimer -= dt;
                    if (_hangPauseTimer <= 0f)
                    {
                        _behaviorState = SpiderBehaviorState.ClimbingUp;
                    }
                    return false;
                }

                case SpiderBehaviorState.ClimbingUp:
                {
                    _spiderHeading = RotateHeadingToward(_spiderHeading, new Vector2(0f, 1f), 320f * dt);
                    _hangDepth = Mathf.Max(0f, _hangDepth - 0.48f * dt);
                    if (_hangDepth <= 0.005f)
                    {
                        _hangDepth = 0f;
                        if (_draglineTransform != null) _draglineTransform.gameObject.SetActive(false);
                        if (playerNearby)
                        {
                            _behaviorState = SpiderBehaviorState.Alert;
                        }
                        else
                        {
                            _behaviorState = SpiderBehaviorState.Perched;
                            _stateTimer = Random.Range(2.4f, 5.0f);
                        }
                        return false;
                    }
                    return true;
                }
            }

            return false;
        }

        private void ApplySpiderTransform(float webZOffset)
        {
            if (_spiderTransform == null) return;

            if (_isCapturing)
            {
                float u = Mathf.Clamp01(_captureTimer / CaptureDuration);
                float ease = 1f - Mathf.Pow(1f - u, 2.2f);
                Vector3 arcPos = Vector3.Lerp(_captureStartWorld, _captureTargetWorld, ease);
                arcPos.y += Mathf.Sin(u * Mathf.PI) * 0.42f;
                arcPos += (_visualRoot != null ? _visualRoot.transform.right : Vector3.right) * (Mathf.Sin(u * Mathf.PI * 2.5f) * 0.16f * (1f - u));
                _spiderTransform.position = arcPos;
                _spiderTransform.Rotate(new Vector3(240f, 540f, 180f) * Time.deltaTime, Space.Self);
                _spiderTransform.localScale = _spiderBaseScale * Mathf.Lerp(1f, 0.10f, ease * ease);
                return;
            }

            _spiderTransform.localScale = _spiderBaseScale;
            float recoilShake = _recoilTimer > 0f ? Mathf.Sin(Time.time * 55f) * 0.08f : 0f;
            float telegraphVib = _isTelegraphing ? Mathf.Sin(Time.time * 68f) * 0.014f * _telegraphProgress : 0f;
            float telegraphLift = _isTelegraphing ? 0.045f * _telegraphProgress : 0f;
            float breath = _behaviorState == SpiderBehaviorState.Perched
                ? Mathf.Sin((Time.time + _phase) * 1.9f) * 0.006f
                : 0f;

            float swayX = 0f;
            float swayZ = 0f;
            if (_hangDepth > 0.01f)
            {
                float t = Time.time + _phase;
                swayX = Mathf.Sin(t * 2.1f) * 0.045f * _hangDepth;
                swayZ = Mathf.Cos(t * 1.65f) * 0.03f * _hangDepth;
            }

            _spiderTransform.localPosition = new Vector3(
                _spiderWebPos.x + recoilShake + telegraphVib + swayX,
                _spiderWebPos.y - _hangDepth,
                _webSide * (0.06f + telegraphLift) + webZOffset + breath + swayZ);

            Vector3 forwardLocal = new Vector3(_spiderHeading.x, _spiderHeading.y, 0f);
            if (forwardLocal.sqrMagnitude < 0.001f) forwardLocal = Vector3.down;
            Vector3 upLocal = new Vector3(0f, 0f, _webSide);
            Quaternion baseLook = Quaternion.LookRotation(forwardLocal.normalized, upLocal);
            float rearPitch = _isTelegraphing ? -28f * _telegraphProgress : 0f;
            float turnBank = _isBeingTamed ? Mathf.Clamp(-_tameVel.x * 16f, -14f, 14f) : 0f;
            _spiderTransform.localRotation = baseLook * Quaternion.Euler(rearPitch, 0f, turnBank);
        }

        private void UpdateDraglineVisual()
        {
            if (_draglineTransform == null) return;
            bool show = _hangDepth > 0.008f;
            if (_draglineTransform.gameObject.activeSelf != show)
            {
                _draglineTransform.gameObject.SetActive(show);
            }
            if (!show || _spiderTransform == null) return;

            Vector3 start = new Vector3(_spiderWebPos.x, _spiderWebPos.y, _webSide * 0.03f);
            Vector3 end = _spiderTransform.localPosition + new Vector3(0f, 0.04f, -_webSide * 0.02f);
            Vector3 delta = end - start;
            float len = delta.magnitude;
            if (len < 0.005f) return;

            _draglineTransform.localPosition = (start + end) * 0.5f;
            _draglineTransform.localRotation = Quaternion.FromToRotation(Vector3.up, delta / len);
            _draglineTransform.localScale = new Vector3(0.006f, len, 0.006f);
        }

        private void UpdateTameAuraVisual(float dt)
        {
            if (!_isBeingTamed || _tameAuraRoot == null || _spiderTransform == null) return;

            _tameAuraRoot.transform.localPosition = new Vector3(_spiderTransform.localPosition.x, _spiderTransform.localPosition.y, 0f);
            if (_tamerTransform != null && _visualRoot != null)
            {
                Vector3 toTamerLocal = _visualRoot.transform.InverseTransformDirection(_tamerTransform.position - _visualRoot.transform.position);
                toTamerLocal.y = 0f;
                if (toTamerLocal.sqrMagnitude > 0.001f)
                {
                    _tameAuraRoot.transform.localRotation = Quaternion.LookRotation(toTamerLocal.normalized, Vector3.up);
                }
            }

            _tameAuraRoot.transform.Rotate(Vector3.forward, (_isTelegraphing ? -340f : -120f) * dt, Space.Self);
            float pulse = _isTelegraphing
                ? (1.05f + Mathf.Sin(Time.time * 18f) * 0.14f)
                : (0.94f + Mathf.Sin(Time.time * 6.5f) * 0.09f);
            _tameAuraRoot.transform.localScale = Vector3.one * pulse;
        }

        private void AnimateFallbackLegs(bool isMoving)
        {
            if (_legs.Count == 0) return;

            float t = Time.time + _phase;
            float legSpeed = _isTelegraphing ? 22f : (_isBeingTamed ? Mathf.Lerp(9f, 15f, _resistanceRatio) : (isMoving ? 11f : 1.8f));
            float legAmp = _isTelegraphing ? 12f : (_isBeingTamed ? Mathf.Lerp(5.5f, 9.5f, _resistanceRatio) : (isMoving ? 7.5f : (_behaviorState == SpiderBehaviorState.Alert ? 1.8f : 0.9f)));

            for (int i = 0; i < _legs.Count; i++)
            {
                if (_legs[i] == null) continue;
                Vector3 e = _legs[i].localEulerAngles;
                e.z = Mathf.Sin(t * legSpeed + i * 1.1f) * legAmp;
                _legs[i].localEulerAngles = e;
            }
        }

        private void SetSpiderAnimState(bool isMoving)
        {
            if (_spiderAnimator == null) return;
            _spiderAnimator.CrossFadeInFixedTime(isMoving ? "Walk" : "Idle", 0.14f);
        }

        private static Vector2 RotateHeadingToward(Vector2 current, Vector2 target, float maxDegrees)
        {
            float angle = Vector2.SignedAngle(current, target);
            float step = Mathf.Clamp(angle, -maxDegrees, maxDegrees);
            return RotateVector2(current, step * Mathf.Deg2Rad).normalized;
        }

        private static Vector2 RotateVector2(Vector2 v, float rad)
        {
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }

        private void UpdateSparks()
        {
            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                Spark s = _sparks[i];
                s.life -= Time.deltaTime;
                if (s.life <= 0f || s.go == null)
                {
                    if (s.go != null) Destroy(s.go);
                    _sparks.RemoveAt(i);
                    continue;
                }
                s.vel.y -= 7.5f * s.gravityScale * Time.deltaTime;
                s.go.transform.position += s.vel * Time.deltaTime;
                s.go.transform.localScale = s.baseScale * Mathf.Clamp01(s.life / Mathf.Max(0.01f, s.maxLife));
            }

            for (int i = _waves.Count - 1; i >= 0; i--)
            {
                WaveRing w = _waves[i];
                w.life -= Time.deltaTime;
                if (w.life <= 0f || w.root == null)
                {
                    if (w.root != null) Destroy(w.root);
                    _waves.RemoveAt(i);
                    continue;
                }
                float p = 1f - Mathf.Clamp01(w.life / Mathf.Max(0.01f, w.maxLife));
                float sc = Mathf.Lerp(0.35f, w.maxScale, p);
                w.root.transform.localScale = Vector3.one * sc;
            }
        }

        public void MarkTamed()
        {
            _isActive = false;
            _isBeingTamed = false;
            _isTelegraphing = false;
            _telegraphProgress = 0f;
            _isCapturing = false;
            if (_spiderTransform != null) _spiderTransform.localScale = _spiderBaseScale;
            _tamerTransform = null;
            _hangDepth = 0f;
            _spiderWebPos = Vector2.zero;
            _behaviorState = SpiderBehaviorState.Perched;
            _respawnTimer = respawnDuration;
            if (_draglineTransform != null) _draglineTransform.gameObject.SetActive(false);
            if (_visualRoot != null) _visualRoot.SetActive(false);
            for (int i = 0; i < _waves.Count; i++) if (_waves[i].root != null) Destroy(_waves[i].root);
            _waves.Clear();
        }

        private void AnnounceIfKing()
        {
            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(speciesId);
            if (!sp.isKing) return;

            PosporoManager pm = Object.FindAnyObjectByType<PosporoManager>();
            if (pm != null)
            {
                pm.ShowToast($"LUMITAW ANG HARI: {sp.displayName} (Antas {level})! [Kailangan: Lambat A{sp.requiredStickTier}]");
            }
            GameAudioManager.Instance?.PlayKingSpawn();
        }

        private void SpawnAmbientVfxMote(Color col)
        {
            Vector3 origin = GetSpiderWorldOrigin();
            origin += new Vector3(Random.Range(-0.55f, 0.55f), Random.Range(-0.35f, 0.35f), Random.Range(-0.55f, 0.55f));
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(cube.GetComponent<Collider>());
            cube.transform.position = origin;
            Vector3 s = Vector3.one * 0.055f;
            cube.transform.localScale = s;
            cube.GetComponent<MeshRenderer>().sharedMaterial = TrackMaterial(new Material(Shader.Find("Sprites/Default")) { color = col });
            _sparks.Add(new Spark { go = cube, vel = new Vector3(0f, Random.Range(0.7f, 1.3f), 0f), baseScale = s, gravityScale = 0f, life = 0.65f, maxLife = 0.65f });
        }

        private static Texture2D BuildRadialWebTexture(Color tint, bool showSpeciesTint)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Color[] px = new Color[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;

            float cx = size * 0.5f;
            float cy = size * 0.5f;
            Color silkCore = new Color(0.95f, 0.97f, 1f, 0.80f);
            Color silkSpiral = new Color(0.92f, 0.95f, 1f, 0.64f);
            Color outerAccent = showSpeciesTint
                ? Color.Lerp(silkCore, new Color(tint.r, tint.g, tint.b, 0.78f), 0.45f)
                : silkCore;

            const int spokeCount = 14;
            float[] spokeAngles = new float[spokeCount];
            for (int s = 0; s < spokeCount; s++)
            {
                float jitter = Mathf.Sin(s * 2.17f) * 0.05f;
                spokeAngles[s] = (s / (float)spokeCount) * Mathf.PI * 2f + jitter;
            }

            void DrawPixel(int x, int y, Color col)
            {
                if (x < 0 || x >= size || y < 0 || y >= size) return;
                int idx = y * size + x;
                if (col.a > px[idx].a) px[idx] = col;
            }

            void DrawSegment(Vector2 p0, Vector2 p1, Color col)
            {
                float dist = Vector2.Distance(p0, p1);
                int steps = Mathf.Max(1, Mathf.CeilToInt(dist * 1.6f));
                for (int i = 0; i <= steps; i++)
                {
                    Vector2 p = Vector2.Lerp(p0, p1, i / (float)steps);
                    DrawPixel(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), col);
                }
            }

            // Radial spokes reaching edge anchor zone
            float maxRadius = size * 0.46f;
            for (int s = 0; s < spokeCount; s++)
            {
                float a = spokeAngles[s];
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float spokeLen = maxRadius * (0.94f + 0.06f * Mathf.Cos(s * 3.1f));
                DrawSegment(new Vector2(cx, cy), new Vector2(cx, cy) + dir * spokeLen, silkCore);
            }

            // Concentric orb rings with natural inward catenary sag between spokes
            float[] ringRadii = { 16f, 26f, 38f, 51f, 65f, 80f, 95f, 110f };
            for (int rIdx = 0; rIdx < ringRadii.Length; rIdx++)
            {
                float rBase = ringRadii[rIdx];
                Color col = rIdx >= ringRadii.Length - 1 ? outerAccent : silkSpiral;
                for (int s = 0; s < spokeCount; s++)
                {
                    float a0 = spokeAngles[s];
                    float a1 = s + 1 < spokeCount ? spokeAngles[s + 1] : spokeAngles[0] + Mathf.PI * 2f;
                    const int arcSteps = 10;
                    Vector2 prev = Vector2.zero;
                    for (int k = 0; k <= arcSteps; k++)
                    {
                        float u = k / (float)arcSteps;
                        float a = Mathf.Lerp(a0, a1, u);
                        float sag = Mathf.Sin(u * Mathf.PI) * (0.065f * rBase);
                        float r = rBase - sag;
                        Vector2 pt = new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r);
                        if (k > 0) DrawSegment(prev, pt, col);
                        prev = pt;
                    }
                }
            }

            // Subtle glistening dewdrop highlights at a few silk intersections
            for (int i = 0; i < 9; i++)
            {
                float a = spokeAngles[(i * 3) % spokeCount];
                float r = ringRadii[2 + (i % (ringRadii.Length - 2))];
                int dx = Mathf.RoundToInt(cx + Mathf.Cos(a) * r);
                int dy = Mathf.RoundToInt(cy + Mathf.Sin(a) * r);
                Color dew = new Color(1f, 1f, 1f, 0.95f);
                DrawPixel(dx, dy, dew);
                DrawPixel(dx + 1, dy, new Color(1f, 1f, 1f, 0.65f));
                DrawPixel(dx, dy + 1, new Color(1f, 1f, 1f, 0.65f));
            }

            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }
    }
}
