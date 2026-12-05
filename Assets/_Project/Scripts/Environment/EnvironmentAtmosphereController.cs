using Project.Audio;
using Project.Gagamba;
using Project.Inventory;
using Project.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Project.Environment
{
    /// <summary>
    /// Controls continuous Day/Night sky, lighting, fog, drifting low-poly clouds, flocks, and evening sky lightning.
    /// </summary>
    [ExecuteAlways]
    public class EnvironmentAtmosphereController : MonoBehaviour
    {
        public static EnvironmentAtmosphereController Instance { get; private set; }

        [Header("Scene & Sky References")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Material skyboxMaterial;
        [SerializeField] private Material cloudMaterial;
        [SerializeField] private Transform cloudsRoot;
        [SerializeField] private SkyBirdFlock birdFlock;
        [SerializeField] private LineRenderer lightningBolt;

        [Header("Day / Night Progression")]
        [SerializeField] private float timeOfDayHours = 8.25f;
        [SerializeField] private int dayNumber = 1;
        [SerializeField] private float minutesPerRealSecond = 4.5f;

        [Header("Clouds & Wind Drift")]
        [SerializeField] private Vector3 driftBoundsCenter;
        [SerializeField] private float driftExtent = 155f;
        [SerializeField] private float cloudDriftSpeed = 2.4f;

        private float _lightningTimer = 24f;
        private float _lightningActiveTimer;
        private float _lightningFlashValue;
        private float _baseLightIntensity = 1.35f;
        private Light _shopLanternLight;
        private float _shopLanternBaseIntensity = 2.4f;
        private Vector3[] _cloudBasePositions;

        private Material _runtimeSkybox;
        private Material _runtimeCloudMat;

        private Transform _menuPanelTransform;
        private TingtingDuelManager _duelMgr;
        private SteadyHandCatchUI _catchUi;
        private InteractiveMapController _mapCtrl;
        private PosporoManager _posporoMgr;
        private BackpackManager _backpackMgr;
        private GagambaShopManager _shopMgr;

        public float TimeOfDayHours => timeOfDayHours;
        public int DayNumber => dayNumber;
        public int Hour24 => Mathf.FloorToInt(Mathf.Repeat(timeOfDayHours, 24f)) % 24;
        public int Minute => Mathf.FloorToInt((Mathf.Repeat(timeOfDayHours, 24f) - Hour24) * 60f) % 60;
        public bool IsNight => timeOfDayHours >= 18.75f || timeOfDayHours < 5.5f;

        public string PeriodLabelTagalog
        {
            get
            {
                float h = Mathf.Repeat(timeOfDayHours, 24f);
                if (h >= 5.25f && h < 7.5f) return "Umaga";
                if (h >= 7.5f && h < 11.75f) return "Maaliwalas";
                if (h >= 11.75f && h < 14.5f) return "Tanghali";
                if (h >= 14.5f && h < 17.25f) return "Hapon";
                if (h >= 17.25f && h < 19.0f) return "Dapithapon";
                return "Gabi";
            }
        }

        private void Awake()
        {
            if (Instance == null || Instance == this) Instance = this;
        }

        private void OnEnable()
        {
            Instance = this;
            CacheCloudPositions();
            if (lightningBolt != null) lightningBolt.enabled = false;

            if (Application.isPlaying)
            {
                CreateRuntimeMaterials();
                CacheUiAndLantern();
            }

            ApplyAtmosphere();
        }

        private void Start()
        {
            if (!Application.isPlaying) return;
            CreateRuntimeMaterials();
            CacheUiAndLantern();
            ApplyAtmosphere();
        }

        private void OnDisable()
        {
            if (Instance == this) Instance = null;
            CleanupRuntimeMaterials();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            CleanupRuntimeMaterials();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                ApplyAtmosphere();
            }
        }

        private void CreateRuntimeMaterials()
        {
            if (!Application.isPlaying) return;

            if (skyboxMaterial != null && _runtimeSkybox == null)
            {
                _runtimeSkybox = new Material(skyboxMaterial)
                {
                    hideFlags = HideFlags.DontSave
                };
                RenderSettings.skybox = _runtimeSkybox;
            }

            if (cloudMaterial != null && _runtimeCloudMat == null)
            {
                _runtimeCloudMat = new Material(cloudMaterial)
                {
                    hideFlags = HideFlags.DontSave
                };
                if (cloudsRoot != null)
                {
                    MeshRenderer[] renderers = cloudsRoot.GetComponentsInChildren<MeshRenderer>(true);
                    for (int i = 0; i < renderers.Length; i++)
                    {
                        if (renderers[i] != null) renderers[i].sharedMaterial = _runtimeCloudMat;
                    }
                }
            }
        }

        private void CleanupRuntimeMaterials()
        {
            if (Application.isPlaying && skyboxMaterial != null && RenderSettings.skybox == _runtimeSkybox)
            {
                RenderSettings.skybox = skyboxMaterial;
            }

            if (cloudsRoot != null && cloudMaterial != null && _runtimeCloudMat != null)
            {
                MeshRenderer[] renderers = cloudsRoot.GetComponentsInChildren<MeshRenderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && renderers[i].sharedMaterial == _runtimeCloudMat)
                    {
                        renderers[i].sharedMaterial = cloudMaterial;
                    }
                }
            }

            if (_runtimeSkybox != null)
            {
                if (Application.isPlaying) Destroy(_runtimeSkybox);
                else DestroyImmediate(_runtimeSkybox);
                _runtimeSkybox = null;
            }

            if (_runtimeCloudMat != null)
            {
                if (Application.isPlaying) Destroy(_runtimeCloudMat);
                else DestroyImmediate(_runtimeCloudMat);
                _runtimeCloudMat = null;
            }
        }

        private void CacheCloudPositions()
        {
            if (cloudsRoot != null)
            {
                int n = cloudsRoot.childCount;
                _cloudBasePositions = new Vector3[n];
                for (int i = 0; i < n; i++)
                {
                    _cloudBasePositions[i] = cloudsRoot.GetChild(i).position;
                }
            }
        }

        private void CacheUiAndLantern()
        {
            GameObject canvasObj = GameObject.Find("MainMenuCanvas");
            if (canvasObj != null)
            {
                _menuPanelTransform = canvasObj.transform.Find("MenuPanel");
                _duelMgr = canvasObj.GetComponent<TingtingDuelManager>();
                _catchUi = canvasObj.GetComponent<SteadyHandCatchUI>();
                _mapCtrl = canvasObj.GetComponent<InteractiveMapController>();
                _posporoMgr = canvasObj.GetComponent<PosporoManager>();
                _backpackMgr = canvasObj.GetComponent<BackpackManager>();
                _shopMgr = canvasObj.GetComponent<GagambaShopManager>();
            }

            if (_shopLanternLight == null)
            {
                GagambaShopStall stall = Object.FindAnyObjectByType<GagambaShopStall>();
                if (stall != null)
                {
                    _shopLanternLight = stall.GetComponentInChildren<Light>(true);
                    if (_shopLanternLight != null) _shopLanternBaseIntensity = _shopLanternLight.intensity;
                }
            }
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            if (!Project.UI.MainMenuController.IsGameStarted || Time.timeScale <= 0f)
            {
                return;
            }

            if (Time.timeScale > 0f && !IsMainMenuOrModalBlocking())
            {
                timeOfDayHours += (minutesPerRealSecond / 60f) * Time.deltaTime;
                if (timeOfDayHours >= 24f)
                {
                    timeOfDayHours -= 24f;
                    dayNumber += 1;
                }

                Keyboard kb = Keyboard.current;
                if (kb != null && kb.oKey.wasPressedThisFrame)
                {
                    CycleTimePreset();
                }
            }

            UpdateCloudDrift(Time.deltaTime);
            UpdateLightning(Time.deltaTime);
            ApplyAtmosphere();
        }

        public void CycleTimePreset()
        {
            float h = Mathf.Repeat(timeOfDayHours, 24f);
            if (h >= 6f && h < 11.5f) timeOfDayHours = 12.5f;
            else if (h >= 11.5f && h < 16.5f) timeOfDayHours = 17.75f;
            else if (h >= 16.5f && h < 19.2f) timeOfDayHours = 21.5f;
            else timeOfDayHours = 8.0f;

            if (timeOfDayHours >= 21f && _lightningTimer > 8f)
            {
                _lightningTimer = 4.5f;
            }

            ApplyAtmosphere();

            if (_posporoMgr != null)
            {
                int hr12 = Hour24 % 12;
                if (hr12 == 0) hr12 = 12;
                string ampm = Hour24 >= 12 ? "PM" : "AM";
                _posporoMgr.ShowToast($"Oras: {hr12:00}:{Minute:00} {ampm} ({PeriodLabelTagalog}) [O]");
            }
        }

        private bool IsMainMenuOrModalBlocking()
        {
            if (_menuPanelTransform != null && _menuPanelTransform.gameObject.activeSelf) return true;
            if (_duelMgr != null && _duelMgr.IsInDuel) return true;
            if (_catchUi != null && _catchUi.IsCatching) return true;
            if (_mapCtrl != null && _mapCtrl.IsOpen) return true;
            if (_posporoMgr != null && _posporoMgr.IsOpen) return true;
            if (_backpackMgr != null && _backpackMgr.IsOpen) return true;
            if (_shopMgr != null && _shopMgr.IsOpen) return true;
            LeaderboardManager lbMgr = _posporoMgr != null ? _posporoMgr.GetComponent<LeaderboardManager>() : null;
            if (lbMgr != null && lbMgr.IsOpen) return true;
            return false;
        }

        private void UpdateCloudDrift(float dt)
        {
            if (cloudsRoot == null || dt <= 0f) return;

            Vector3 windDir = new Vector3(0.85f, 0f, 0.52f).normalized;
            float halfExtent = Mathf.Max(60f, driftExtent);
            int count = cloudsRoot.childCount;
            for (int i = 0; i < count; i++)
            {
                Transform c = cloudsRoot.GetChild(i);
                if (c == null) continue;

                float layerSpeed = cloudDriftSpeed * (0.75f + (i % 4) * 0.18f);
                Vector3 pos = c.position + windDir * (layerSpeed * dt);
                if (_cloudBasePositions != null && i < _cloudBasePositions.Length)
                {
                    pos.y = _cloudBasePositions[i].y + Mathf.Sin(Time.time * 0.45f + i * 1.3f) * 0.45f;
                }

                if (pos.x > driftBoundsCenter.x + halfExtent) pos.x -= halfExtent * 2f;
                if (pos.x < driftBoundsCenter.x - halfExtent) pos.x += halfExtent * 2f;
                if (pos.z > driftBoundsCenter.z + halfExtent) pos.z -= halfExtent * 2f;
                if (pos.z < driftBoundsCenter.z - halfExtent) pos.z += halfExtent * 2f;

                c.position = pos;
            }
        }

        private void UpdateLightning(float dt)
        {
            if (dt <= 0f) return;

            if (_lightningActiveTimer > 0f)
            {
                _lightningActiveTimer -= dt;
                float norm = Mathf.Clamp01(_lightningActiveTimer / 0.26f);
                float flicker = (norm > 0.62f || (norm < 0.36f && norm > 0.10f)) ? 1f : 0.25f;
                _lightningFlashValue = flicker * Mathf.Lerp(0.45f, 1.0f, norm);

                if (lightningBolt != null)
                {
                    lightningBolt.enabled = flicker > 0.5f;
                }

                if (_lightningActiveTimer <= 0f)
                {
                    _lightningFlashValue = 0f;
                    if (lightningBolt != null) lightningBolt.enabled = false;
                }
                return;
            }

            float h = Mathf.Repeat(timeOfDayHours, 24f);
            bool allowLightning = h >= 17.5f || h < 5.0f;
            if (!allowLightning)
            {
                _lightningFlashValue = 0f;
                if (lightningBolt != null && lightningBolt.enabled) lightningBolt.enabled = false;
                return;
            }

            _lightningTimer -= dt;
            if (_lightningTimer <= 0f)
            {
                _lightningTimer = Random.Range(32f, 65f);
                TriggerLightningBolt();
            }
        }

        private void TriggerLightningBolt()
        {
            _lightningActiveTimer = 0.26f;
            _lightningFlashValue = 1f;

            if (lightningBolt != null)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float dist = Random.Range(58f, 108f);
                Vector3 top = driftBoundsCenter + new Vector3(Mathf.Cos(ang) * dist, Random.Range(48f, 60f), Mathf.Sin(ang) * dist);
                Vector3 bottom = top + new Vector3(Random.Range(-6f, 6f), -Random.Range(34f, 44f), Random.Range(-6f, 6f));

                const int segs = 10;
                lightningBolt.positionCount = segs;
                for (int i = 0; i < segs; i++)
                {
                    float t = i / (float)(segs - 1);
                    Vector3 p = Vector3.Lerp(top, bottom, t);
                    if (i > 0 && i < segs - 1)
                    {
                        p.x += Random.Range(-2.6f, 2.6f);
                        p.z += Random.Range(-2.6f, 2.6f);
                    }
                    lightningBolt.SetPosition(i, p);
                }
                lightningBolt.enabled = true;
            }

            GameAudioManager.Instance?.PlayThunder();
        }

        private void ApplyAtmosphere()
        {
            float h = Mathf.Repeat(timeOfDayHours, 24f);

            float sunAngleRad = ((h - 6f) / 24f) * Mathf.PI * 2f;
            Vector3 sunDir = new Vector3(Mathf.Cos(sunAngleRad), Mathf.Sin(sunAngleRad), 0.32f).normalized;
            Vector3 moonDir = (-sunDir).normalized;

            EvaluatePalettes(
                h,
                out Color zenith,
                out Color horizon,
                out Color ground,
                out Color lightCol,
                out float lightIntensity,
                out Color ambSky,
                out Color ambEq,
                out Color ambGround,
                out Color cloudCol,
                out float starVis,
                out Color sunDiscCol,
                out Color sunGlowCol,
                out float nightFactor);

            Material targetSky = Application.isPlaying && _runtimeSkybox != null ? _runtimeSkybox : skyboxMaterial;
            if (targetSky != null)
            {
                targetSky.SetColor("_ZenithColor", zenith);
                targetSky.SetColor("_HorizonColor", horizon);
                targetSky.SetColor("_GroundColor", ground);
                targetSky.SetVector("_SunDir", new Vector4(sunDir.x, sunDir.y, sunDir.z, 0f));
                targetSky.SetVector("_MoonDir", new Vector4(moonDir.x, moonDir.y, moonDir.z, 0f));
                targetSky.SetColor("_SunColor", sunDiscCol);
                targetSky.SetColor("_SunGlowColor", sunGlowCol);
                targetSky.SetFloat("_StarVisibility", starVis);
                targetSky.SetFloat("_LightningFlash", _lightningFlashValue);
                if (RenderSettings.skybox != targetSky) RenderSettings.skybox = targetSky;
            }

            if (sunLight != null)
            {
                Vector3 activeDir = sunDir.y >= -0.05f ? sunDir : moonDir;
                sunLight.transform.rotation = Quaternion.LookRotation(-activeDir, Vector3.up);
                sunLight.color = Color.Lerp(lightCol, new Color(0.84f, 0.92f, 1.0f), _lightningFlashValue * 0.7f);
                _baseLightIntensity = lightIntensity;
                sunLight.intensity = _baseLightIntensity + _lightningFlashValue * 1.15f;
                if (RenderSettings.sun != sunLight) RenderSettings.sun = sunLight;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(ambSky, new Color(0.55f, 0.68f, 0.88f), _lightningFlashValue * 0.45f);
            RenderSettings.ambientEquatorColor = Color.Lerp(ambEq, new Color(0.45f, 0.56f, 0.75f), _lightningFlashValue * 0.45f);
            RenderSettings.ambientGroundColor = ambGround;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = Mathf.Lerp(64f, 44f, nightFactor);
            RenderSettings.fogEndDistance = Mathf.Lerp(245f, 165f, nightFactor);
            RenderSettings.fogColor = Color.Lerp(horizon, new Color(0.60f, 0.72f, 0.90f), _lightningFlashValue * 0.35f);

            Material targetCloud = Application.isPlaying && _runtimeCloudMat != null ? _runtimeCloudMat : cloudMaterial;
            if (targetCloud != null)
            {
                Color tintedCloud = Color.Lerp(cloudCol, new Color(0.75f, 0.86f, 1.0f), _lightningFlashValue * 0.45f);
                targetCloud.SetColor("_BaseColor", tintedCloud);
                targetCloud.color = tintedCloud;
            }

            if (birdFlock != null)
            {
                birdFlock.SetNightFactor(nightFactor);
            }

            if (Application.isPlaying && _shopLanternLight != null)
            {
                float boost = Mathf.Lerp(0.85f, 1.35f, nightFactor);
                _shopLanternLight.range = Mathf.Lerp(8.5f, 13.5f, nightFactor);
                _shopLanternLight.intensity = _shopLanternBaseIntensity * boost;
            }
        }

        private static void EvaluatePalettes(
            float h,
            out Color zenith,
            out Color horizon,
            out Color ground,
            out Color lightCol,
            out float lightIntensity,
            out Color ambSky,
            out Color ambEq,
            out Color ambGround,
            out Color cloudCol,
            out float starVis,
            out Color sunDiscCol,
            out Color sunGlowCol,
            out float nightFactor)
        {
            Color nZenith = new Color(0.03f, 0.05f, 0.14f);
            Color nHorizon = new Color(0.08f, 0.13f, 0.25f);
            Color nGround = new Color(0.04f, 0.06f, 0.10f);
            Color nLight = new Color(0.52f, 0.68f, 0.94f);
            Color nAmbS = new Color(0.16f, 0.22f, 0.36f);
            Color nAmbE = new Color(0.13f, 0.17f, 0.27f);
            Color nAmbG = new Color(0.07f, 0.09f, 0.13f);
            Color nCloud = new Color(0.32f, 0.39f, 0.54f);

            Color dZenith = new Color(0.24f, 0.40f, 0.68f);
            Color dHorizon = new Color(0.96f, 0.68f, 0.46f);
            Color dGround = new Color(0.24f, 0.22f, 0.18f);
            Color dLight = new Color(1.0f, 0.78f, 0.54f);
            Color dAmbS = new Color(0.55f, 0.54f, 0.64f);
            Color dAmbE = new Color(0.68f, 0.54f, 0.44f);
            Color dAmbG = new Color(0.24f, 0.22f, 0.18f);
            Color dCloud = new Color(0.98f, 0.86f, 0.76f);

            Color dayZenith = new Color(0.14f, 0.45f, 0.88f);
            Color dayHorizon = new Color(0.64f, 0.84f, 0.98f);
            Color dayGround = new Color(0.28f, 0.34f, 0.24f);
            Color dayLight = new Color(1.0f, 0.96f, 0.88f);
            Color dayAmbS = new Color(0.48f, 0.66f, 0.90f);
            Color dayAmbE = new Color(0.60f, 0.68f, 0.74f);
            Color dayAmbG = new Color(0.26f, 0.28f, 0.20f);
            Color dayCloud = new Color(0.98f, 0.99f, 1.0f);

            Color sZenith = new Color(0.22f, 0.24f, 0.50f);
            Color sHorizon = new Color(0.96f, 0.48f, 0.28f);
            Color sGround = new Color(0.20f, 0.16f, 0.14f);
            Color sLight = new Color(1.0f, 0.64f, 0.36f);
            Color sAmbS = new Color(0.46f, 0.40f, 0.56f);
            Color sAmbE = new Color(0.64f, 0.44f, 0.34f);
            Color sAmbG = new Color(0.20f, 0.16f, 0.14f);
            Color sCloud = new Color(0.98f, 0.74f, 0.60f);

            if (h < 5.0f)
            {
                zenith = nZenith; horizon = nHorizon; ground = nGround; lightCol = nLight; lightIntensity = 0.44f;
                ambSky = nAmbS; ambEq = nAmbE; ambGround = nAmbG; cloudCol = nCloud;
                starVis = 1f; sunDiscCol = dLight; sunGlowCol = dHorizon; nightFactor = 1f;
            }
            else if (h < 6.5f)
            {
                float t = Mathf.SmoothStep(0f, 1f, (h - 5.0f) / 1.5f);
                zenith = Color.Lerp(nZenith, dZenith, t);
                horizon = Color.Lerp(nHorizon, dHorizon, t);
                ground = Color.Lerp(nGround, dGround, t);
                lightCol = Color.Lerp(nLight, dLight, t);
                lightIntensity = Mathf.Lerp(0.44f, 0.92f, t);
                ambSky = Color.Lerp(nAmbS, dAmbS, t);
                ambEq = Color.Lerp(nAmbE, dAmbE, t);
                ambGround = Color.Lerp(nAmbG, dAmbG, t);
                cloudCol = Color.Lerp(nCloud, dCloud, t);
                starVis = 1f - t;
                sunDiscCol = new Color(1f, 0.88f, 0.64f);
                sunGlowCol = dHorizon;
                nightFactor = 1f - t * 0.7f;
            }
            else if (h < 8.5f)
            {
                float t = Mathf.SmoothStep(0f, 1f, (h - 6.5f) / 2.0f);
                zenith = Color.Lerp(dZenith, dayZenith, t);
                horizon = Color.Lerp(dHorizon, dayHorizon, t);
                ground = Color.Lerp(dGround, dayGround, t);
                lightCol = Color.Lerp(dLight, dayLight, t);
                lightIntensity = Mathf.Lerp(0.92f, 1.38f, t);
                ambSky = Color.Lerp(dAmbS, dayAmbS, t);
                ambEq = Color.Lerp(dAmbE, dayAmbE, t);
                ambGround = Color.Lerp(dAmbG, dayAmbG, t);
                cloudCol = Color.Lerp(dCloud, dayCloud, t);
                starVis = 0f;
                sunDiscCol = Color.Lerp(new Color(1f, 0.88f, 0.64f), new Color(1f, 0.98f, 0.88f), t);
                sunGlowCol = Color.Lerp(dHorizon, new Color(1f, 0.92f, 0.70f), t);
                nightFactor = (1f - t) * 0.3f;
            }
            else if (h < 16.25f)
            {
                zenith = dayZenith; horizon = dayHorizon; ground = dayGround; lightCol = dayLight; lightIntensity = 1.38f;
                ambSky = dayAmbS; ambEq = dayAmbE; ambGround = dayAmbG; cloudCol = dayCloud;
                starVis = 0f; sunDiscCol = new Color(1f, 0.98f, 0.88f); sunGlowCol = new Color(1f, 0.92f, 0.70f); nightFactor = 0f;
            }
            else if (h < 18.25f)
            {
                float t = Mathf.SmoothStep(0f, 1f, (h - 16.25f) / 2.0f);
                zenith = Color.Lerp(dayZenith, sZenith, t);
                horizon = Color.Lerp(dayHorizon, sHorizon, t);
                ground = Color.Lerp(dayGround, sGround, t);
                lightCol = Color.Lerp(dayLight, sLight, t);
                lightIntensity = Mathf.Lerp(1.38f, 0.92f, t);
                ambSky = Color.Lerp(dayAmbS, sAmbS, t);
                ambEq = Color.Lerp(dayAmbE, sAmbE, t);
                ambGround = Color.Lerp(dayAmbG, sAmbG, t);
                cloudCol = Color.Lerp(dayCloud, sCloud, t);
                starVis = t * 0.35f;
                sunDiscCol = Color.Lerp(new Color(1f, 0.98f, 0.88f), new Color(1f, 0.66f, 0.36f), t);
                sunGlowCol = sHorizon;
                nightFactor = t * 0.5f;
            }
            else if (h < 19.75f)
            {
                float t = Mathf.SmoothStep(0f, 1f, (h - 18.25f) / 1.5f);
                zenith = Color.Lerp(sZenith, nZenith, t);
                horizon = Color.Lerp(sHorizon, nHorizon, t);
                ground = Color.Lerp(sGround, nGround, t);
                lightCol = Color.Lerp(sLight, nLight, t);
                lightIntensity = Mathf.Lerp(0.92f, 0.44f, t);
                ambSky = Color.Lerp(sAmbS, nAmbS, t);
                ambEq = Color.Lerp(sAmbE, nAmbE, t);
                ambGround = Color.Lerp(sAmbG, nAmbG, t);
                cloudCol = Color.Lerp(sCloud, nCloud, t);
                starVis = Mathf.Lerp(0.35f, 1f, t);
                sunDiscCol = new Color(1f, 0.66f, 0.36f);
                sunGlowCol = sHorizon;
                nightFactor = Mathf.Lerp(0.5f, 1f, t);
            }
            else
            {
                zenith = nZenith; horizon = nHorizon; ground = nGround; lightCol = nLight; lightIntensity = 0.44f;
                ambSky = nAmbS; ambEq = nAmbE; ambGround = nAmbG; cloudCol = nCloud;
                starVis = 1f; sunDiscCol = sLight; sunGlowCol = sHorizon; nightFactor = 1f;
            }
        }
    }
}
