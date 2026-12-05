using System.Collections.Generic;
using Project.Audio;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Gagamba
{
    public class TingtingDuelManager : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private GameplayHudController gameplayHud;
        [SerializeField] private PosporoManager posporoManager;

        [Header("3D Duel Stage")]
        [SerializeField] private GameObject duelStageRoot;
        [SerializeField] private Camera duelCamera;
        [SerializeField] private Transform playerSpiderAnchor;
        [SerializeField] private Transform rivalSpiderAnchor;

        [Header("Duel HUD")]
        [SerializeField] private GameObject duelHudPanel;
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private Image playerHpFill;
        [SerializeField] private Image playerGripFill;
        [SerializeField] private TextMeshProUGUI rivalNameText;
        [SerializeField] private Image rivalHpFill;
        [SerializeField] private Image rivalGripFill;
        [SerializeField] private RectTransform balancePin;
        [SerializeField] private TextMeshProUGUI combatLogText;

        [Header("Duel Move Buttons")]
        [SerializeField] private Button strikeButton;
        [SerializeField] private Button sapotButton;
        [SerializeField] private Button kapitButton;
        [SerializeField] private Button coaxButton;

        [Header("Duel Animations & Orbs")]
        [SerializeField] private Image playerHpTrail;
        [SerializeField] private Image rivalHpTrail;
        [SerializeField] private TextMeshProUGUI playerHpText;
        [SerializeField] private TextMeshProUGUI playerGripText;
        [SerializeField] private TextMeshProUGUI rivalHpText;
        [SerializeField] private TextMeshProUGUI rivalGripText;
        [SerializeField] private RectTransform playerFighterCard;
        [SerializeField] private RectTransform rivalFighterCard;
        [SerializeField] private RectTransform vsBadgeRect;
        [SerializeField] private TextMeshProUGUI impactPopupText;
        [SerializeField] private DuelSkillOrb strikeOrb;
        [SerializeField] private DuelSkillOrb sapotOrb;
        [SerializeField] private DuelSkillOrb kapitOrb;
        [SerializeField] private DuelSkillOrb coaxOrb;

        [Header("Result Modal")]
        [SerializeField] private GameObject resultModal;
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private TextMeshProUGUI resultBodyText;
        [SerializeField] private Button resultOkButton;

        private bool _inDuel;
        private SpiderInstance _playerSpider;
        private SpiderInstance _rivalSpider;
        private string _rivalOwnerName;
        private int _rewardBarya;

        private GameObject _playerModel;
        private GameObject _rivalModel;
        private Animator _playerAnim;
        private Animator _rivalAnim;
        private float _playerAnimTimer;
        private float _rivalAnimTimer;
        private readonly List<Transform> _playerLegs = new List<Transform>();
        private readonly List<Transform> _rivalLegs = new List<Transform>();

        private float _pX;
        private float _eX;
        private float _pVisualX;
        private float _eVisualX;
        private float _pLungeArc;
        private float _eLungeArc;
        private float _balance;
        private float _coaxBonus;
        private float _pCooldown;
        private float _strikeCd;
        private float _sapotCd;
        private float _kapitCd;
        private float _coaxCd;
        private float _globalGcd;

        private const float StrikeCooldown = 1.15f;
        private const float SapotCooldown = 4.5f;
        private const float KapitCooldown = 5.0f;
        private const float CoaxCooldown = 2.2f;
        private const float GlobalGcd = 0.25f;

        private float _pHpVis = 1f;
        private float _pHpTrailVis = 1f;
        private float _pGripVis = 1f;
        private float _rHpVis = 1f;
        private float _rHpTrailVis = 1f;
        private float _rGripVis = 1f;
        private float _impactTimer;
        private Color _impactColor = Color.white;
        private Vector2 _pCardBasePos;
        private Vector2 _rCardBasePos;
        private bool _hasCardBasePos;

        private float _eTimer;
        private float _sapotSlowTimer;
        private float _kapitBraceTimer;
        private float _pHitShake;
        private float _eHitShake;
        private float _ambientMoteTimer;
        private float _camShakeTimer;
        private float _camShakeMag;
        private Vector3 _duelCamBaseLocalPos;
        private bool _hasCamBasePos;

        private GameObject _playerAuraVisual;
        private GameObject _rivalAuraVisual;
        private GameObject _coaxVisual;
        private GameObject _sapotVisual;
        private GameObject _kapitVisual;

        private readonly List<ParticleCube> _particles = new List<ParticleCube>();
        private readonly List<ShockwaveFx> _shockwaves = new List<ShockwaveFx>();
        private readonly List<ProjectileFx> _projectiles = new List<ProjectileFx>();
        private readonly List<Material> _ownedMaterials = new List<Material>();
        private Shader _fxShader;

        private class ParticleCube
        {
            public GameObject go;
            public Vector3 vel;
            public Vector3 baseScale;
            public float gravityScale = 1f;
            public float life;
            public float maxLife;
        }

        private class ShockwaveFx
        {
            public GameObject root;
            public float life;
            public float maxLife;
            public float maxScale;
            public float startScale;
        }

        private class ProjectileFx
        {
            public GameObject go;
            public Vector3 startPos;
            public Vector3 endPos;
            public Color color;
            public float elapsed;
            public float duration;
            public float trailAccum;
        }

        public bool IsInDuel => _inDuel;

        private void Start()
        {
            if (duelStageRoot != null) duelStageRoot.SetActive(false);
            if (duelCamera != null)
            {
                _duelCamBaseLocalPos = duelCamera.transform.localPosition;
                _hasCamBasePos = true;
                duelCamera.enabled = false;
            }
            if (duelHudPanel != null) duelHudPanel.SetActive(false);
            if (resultModal != null) resultModal.SetActive(false);

            if (strikeButton != null) strikeButton.onClick.AddListener(() => ExecuteMove("STRIKE"));
            if (sapotButton != null) sapotButton.onClick.AddListener(() => ExecuteMove("SAPOT"));
            if (kapitButton != null) kapitButton.onClick.AddListener(() => ExecuteMove("KAPIT"));
            if (coaxButton != null) coaxButton.onClick.AddListener(() => CoaxBalance(0));
            if (resultOkButton != null) resultOkButton.onClick.AddListener(ExitDuel);
        }

        public void StartDuel(string rivalOwner, SpiderSpeciesId rivalSpecies, int rivalLevel, int rewardBarya)
        {
            if (_inDuel || posporoManager == null) return;

            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) mapCtrl.CloseMap();
            Inventory.BackpackManager bm = GetComponent<Inventory.BackpackManager>();
            if (bm != null && bm.IsOpen) bm.CloseBackpack();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();
            if (posporoManager.IsOpen) posporoManager.ClosePosporo();

            _playerSpider = posporoManager.GetActiveSpider();
            if (_playerSpider.hp <= 5) _playerSpider.hp = Mathf.Max(10, Mathf.RoundToInt(_playerSpider.maxHp * 0.5f));
            if (_playerSpider.grip <= 5) _playerSpider.grip = _playerSpider.maxGrip;

            _rivalSpider = GagambaCatalog.CreateInstance(rivalSpecies, rivalLevel);
            _rivalOwnerName = rivalOwner;
            _rewardBarya = rewardBarya;

            _pX = -1.1f;
            _eX = 1.1f;
            _pVisualX = _pX;
            _eVisualX = _eX;
            _pLungeArc = 0f;
            _eLungeArc = 0f;
            _balance = 0.5f;
            _coaxBonus = 1f;
            _pCooldown = 0f;
            _strikeCd = 0f;
            _sapotCd = 0f;
            _kapitCd = 0f;
            _coaxCd = 0f;
            _globalGcd = 0f;
            _pHpVis = (float)_playerSpider.hp / Mathf.Max(1, _playerSpider.maxHp);
            _pHpTrailVis = _pHpVis;
            _pGripVis = (float)_playerSpider.grip / Mathf.Max(1, _playerSpider.maxGrip);
            _rHpVis = 1f;
            _rHpTrailVis = 1f;
            _rGripVis = 1f;
            _impactTimer = 0f;
            _eTimer = 1.25f;
            _sapotSlowTimer = 0f;
            _kapitBraceTimer = 0f;
            _camShakeTimer = 0f;
            _inDuel = true;

            if (!_hasCardBasePos)
            {
                if (playerFighterCard != null) _pCardBasePos = playerFighterCard.anchoredPosition;
                if (rivalFighterCard != null) _rCardBasePos = rivalFighterCard.anchoredPosition;
                _hasCardBasePos = playerFighterCard != null || rivalFighterCard != null;
            }
            if (impactPopupText != null) impactPopupText.gameObject.SetActive(false);

            if (duelCamera != null && !_hasCamBasePos)
            {
                _duelCamBaseLocalPos = duelCamera.transform.localPosition;
                _hasCamBasePos = true;
            }

            SpawnDuelSpiders();

            if (playerController != null) playerController.enabled = false;
            if (gameplayHud != null) gameplayHud.SetVisible(false);
            if (duelStageRoot != null) duelStageRoot.SetActive(true);
            if (playerCamera != null) playerCamera.enabled = false;
            if (duelCamera != null)
            {
                duelCamera.transform.localPosition = _duelCamBaseLocalPos;
                duelCamera.enabled = true;
            }
            if (duelHudPanel != null)
            {
                duelHudPanel.SetActive(true);
                if (playerFighterCard != null) UiPanelAnimator.PlayOpen(playerFighterCard.gameObject, 0.22f, -24f);
                if (rivalFighterCard != null) UiPanelAnimator.PlayOpen(rivalFighterCard.gameObject, 0.22f, -24f);
                Transform botCtrl = duelHudPanel.transform.Find("DuelBottomControls");
                if (botCtrl != null) UiPanelAnimator.PlayOpen(botCtrl.gameObject, 0.24f, -24f);
            }
            if (resultModal != null) resultModal.SetActive(false);

            UpdateSkillOrbs();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GameAudioManager.Instance?.PlayDuelMusic();

            if (playerNameText != null)
            {
                playerNameText.textWrappingMode = TextWrappingModes.NoWrap;
                playerNameText.enableAutoSizing = true;
                playerNameText.fontSizeMin = 12f;
                playerNameText.fontSizeMax = 17f;
                playerNameText.text = $"{_playerSpider.displayName} • Antas {_playerSpider.level}";
            }
            if (rivalNameText != null)
            {
                rivalNameText.textWrappingMode = TextWrappingModes.NoWrap;
                rivalNameText.enableAutoSizing = true;
                rivalNameText.fontSizeMin = 12f;
                rivalNameText.fontSizeMax = 17f;
                rivalNameText.text = $"{_rivalSpider.displayName} ni {_rivalOwnerName} • Antas {_rivalSpider.level}";
            }
            SetCombatLog("Laban sa Tingting! Hataw [Space/J], Sapot [K], Kapit [L], Balanse [A/D]");
            RefreshBars();
        }

        private void SpawnDuelSpiders()
        {
            if (_playerModel != null) Destroy(_playerModel);
            if (_rivalModel != null) Destroy(_rivalModel);
            _playerAuraVisual = null;
            _rivalAuraVisual = null;
            _coaxVisual = null;
            _sapotVisual = null;
            _kapitVisual = null;
            ClearAllFx();
            _playerLegs.Clear();
            _rivalLegs.Clear();
            _playerAnim = null;
            _rivalAnim = null;
            _playerAnimTimer = 0f;
            _rivalAnimTimer = 0f;

            if (playerSpiderAnchor != null)
            {
                SpiderSpeciesData pData = GagambaCatalog.GetSpecies(_playerSpider.speciesId);
                bool pKing = pData.isKing;
                _playerModel = SpiderModelBuilder.BuildSpeciesSpider(
                    _playerSpider.speciesId,
                    "DuelPlayerSpider",
                    pKing ? 0.84f : 0.70f,
                    pKing ? 1.65f : 1.45f,
                    out List<Transform> pLegs,
                    out _playerAnim);
                _playerModel.transform.SetParent(playerSpiderAnchor, false);
                _playerModel.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                _playerLegs.AddRange(pLegs);

                _playerAuraVisual = CreateFighterAura(_playerModel.transform, _playerSpider.auraColor, _playerSpider.hasNeonAura || pKing, pKing);
                _coaxVisual = CreateCoaxAura(_playerModel.transform);
                _coaxVisual.SetActive(false);
                _kapitVisual = CreateKapitAura(_playerModel.transform, new Color(0.22f, 0.94f, 0.56f, 1f));
                _kapitVisual.SetActive(false);
            }

            if (rivalSpiderAnchor != null)
            {
                SpiderSpeciesData eData = GagambaCatalog.GetSpecies(_rivalSpider.speciesId);
                bool eKing = eData.isKing;
                _rivalModel = SpiderModelBuilder.BuildSpeciesSpider(
                    _rivalSpider.speciesId,
                    "DuelRivalSpider",
                    eKing ? 0.84f : 0.70f,
                    eKing ? 1.65f : 1.45f,
                    out List<Transform> eLegs,
                    out _rivalAnim);
                _rivalModel.transform.SetParent(rivalSpiderAnchor, false);
                _rivalModel.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                _rivalLegs.AddRange(eLegs);

                _rivalAuraVisual = CreateFighterAura(_rivalModel.transform, _rivalSpider.auraColor, _rivalSpider.hasNeonAura || eKing, eKing);
                _sapotVisual = CreateSapotStrands(_rivalModel.transform);
                _sapotVisual.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_inDuel) return;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.jKey.wasPressedThisFrame) ExecuteMove("STRIKE");
                else if (kb.kKey.wasPressedThisFrame) ExecuteMove("SAPOT");
                else if (kb.lKey.wasPressedThisFrame) ExecuteMove("KAPIT");
                else if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame) CoaxBalance(-1);
                else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame) CoaxBalance(1);
            }

            float dt = Time.deltaTime;
            _pCooldown = Mathf.Max(0f, _pCooldown - dt);
            _strikeCd = Mathf.Max(0f, _strikeCd - dt);
            _sapotCd = Mathf.Max(0f, _sapotCd - dt);
            _kapitCd = Mathf.Max(0f, _kapitCd - dt);
            _coaxCd = Mathf.Max(0f, _coaxCd - dt);
            _globalGcd = Mathf.Max(0f, _globalGcd - dt);
            _sapotSlowTimer = Mathf.Max(0f, _sapotSlowTimer - dt);
            _kapitBraceTimer = Mathf.Max(0f, _kapitBraceTimer - dt);
            _pHitShake = Mathf.Max(0f, _pHitShake - dt);
            _eHitShake = Mathf.Max(0f, _eHitShake - dt);
            _pLungeArc = Mathf.Max(0f, _pLungeArc - dt * 4.4f);
            _eLungeArc = Mathf.Max(0f, _eLungeArc - dt * 4.4f);

            UpdateSkillOrbs();
            UpdateDuelHudAnimations(dt);

            if (_playerAnim != null && _playerAnimTimer > 0f)
            {
                _playerAnimTimer -= dt;
                if (_playerAnimTimer <= 0f) _playerAnim.CrossFadeInFixedTime("Idle", 0.15f);
            }
            if (_rivalAnim != null && _rivalAnimTimer > 0f)
            {
                _rivalAnimTimer -= dt;
                if (_rivalAnimTimer <= 0f) _rivalAnim.CrossFadeInFixedTime("Idle", 0.15f);
            }

            UpdateAurasAndAmbientVfx(dt);
            UpdateParticles(dt);
            UpdateShockwaves(dt);
            UpdateProjectiles(dt);
            UpdateCameraShake(dt);

            float tierStability = posporoManager != null ? Mathf.Max(0.55f, 1f - (posporoManager.TingtingTier - 1) * 0.12f) : 1f;
            _balance += Mathf.Sin(Time.time * 2.6f) * 0.16f * tierStability * dt;
            _balance = Mathf.Clamp(_balance, 0.04f, 0.96f);

            float aiRate = _sapotSlowTimer > 0f ? 0.5f : 1f;
            _eTimer -= dt * aiRate;
            if (_eTimer <= 0f)
            {
                _eTimer = Random.Range(1.25f, 1.85f);
                float mult = _kapitBraceTimer > 0f ? 0.45f : 1f;
                int dmg = Mathf.Max(4, Mathf.RoundToInt(_rivalSpider.atk * mult));
                _playerSpider.hp = Mathf.Max(0, _playerSpider.hp - dmg);
                _playerSpider.grip = Mathf.Max(0, _playerSpider.grip - Mathf.RoundToInt(dmg * 0.65f));

                Vector3 startWorld = _rivalModel != null ? _rivalModel.transform.position + Vector3.up * 0.25f : Vector3.zero;
                _pX = Mathf.Max(-3.35f, _pX - (_kapitBraceTimer > 0f ? 0.14f : 0.36f));
                _eX = Mathf.Max(_pX + 0.55f, _eX - 0.35f);
                _eLungeArc = 1f;
                _pHitShake = 0.25f;
                if (_rivalAnim != null) { _rivalAnim.CrossFadeInFixedTime("Attack", 0.05f); _rivalAnimTimer = 0.65f; }
                if (_playerAnim != null) { _playerAnim.CrossFadeInFixedTime("TakeDamage", 0.05f); _playerAnimTimer = 0.45f; }

                Vector3 hitPos = _playerModel != null ? _playerModel.transform.position + Vector3.up * 0.28f : Vector3.zero;
                Color strikeCol = Color.Lerp(new Color(0.95f, 0.22f, 0.28f), _rivalSpider.auraColor, 0.35f);
                SpawnDashTrail(startWorld, hitPos + Vector3.right * 0.35f, strikeCol);
                SpawnSlashCross(hitPos, strikeCol, false);
                SpawnShockwaveRing(hitPos, _kapitBraceTimer > 0f ? new Color(0.25f, 0.95f, 0.55f) : strikeCol, 1.15f);
                SpawnBurst(hitPos, strikeCol, 12);
                TriggerCameraShake(0.14f, 0.10f);

                GameAudioManager.Instance?.PlayDuelStrike();
                _balance = Mathf.Clamp(_balance + (Random.value > 0.5f ? 0.12f : -0.12f), 0.04f, 0.96f);
                ShowImpactPopup(_kapitBraceTimer > 0f ? $"NAPIGIL! -{dmg}" : $"-{dmg} BUHAY!", _kapitBraceTimer > 0f ? new Color(0.35f, 0.95f, 0.65f, 1f) : new Color(1f, 0.36f, 0.40f, 1f));
                SetCombatLog($"Umatake si {_rivalSpider.displayName}! -{dmg} Buhay");
                CheckWinner();
                if (!_inDuel) return;
            }

            _pX = Mathf.Lerp(_pX, -0.65f, dt * 2.0f);
            _eX = Mathf.Lerp(_eX, 0.65f, dt * 2.0f);
            _pVisualX = Mathf.Lerp(_pVisualX, _pX, dt * 18f);
            _eVisualX = Mathf.Lerp(_eVisualX, _eX, dt * 18f);

            if (_playerModel != null)
            {
                float shakeY = _pHitShake > 0f ? Mathf.Sin(Time.time * 60f) * 0.08f : 0f;
                float hopY = Mathf.Sin(_pLungeArc * Mathf.PI) * 0.32f;
                _playerModel.transform.localPosition = new Vector3(_pVisualX, shakeY + hopY, 0f);
                float recoilPitch = _pHitShake > 0f ? -18f * (_pHitShake / 0.25f) : (_pLungeArc > 0f ? 14f * Mathf.Sin(_pLungeArc * Mathf.PI) : 0f);
                _playerModel.transform.localRotation = Quaternion.Euler(0f, 90f, (_balance - 0.5f) * 35f) * Quaternion.Euler(recoilPitch, 0f, 0f);
            }
            if (_rivalModel != null)
            {
                float shakeY = _eHitShake > 0f ? Mathf.Sin(Time.time * 60f) * 0.08f : 0f;
                float hopY = Mathf.Sin(_eLungeArc * Mathf.PI) * 0.32f;
                _rivalModel.transform.localPosition = new Vector3(_eVisualX, shakeY + hopY, 0f);
                float recoilPitch = _eHitShake > 0f ? -18f * (_eHitShake / 0.28f) : (_eLungeArc > 0f ? 14f * Mathf.Sin(_eLungeArc * Mathf.PI) : 0f);
                _rivalModel.transform.localRotation = Quaternion.Euler(0f, -90f, (_balance - 0.5f) * -20f) * Quaternion.Euler(recoilPitch, 0f, 0f);
            }

            AnimateLegs(_playerLegs, 14f);
            AnimateLegs(_rivalLegs, -14f);
            RefreshBars();
        }

        private void UpdateAurasAndAmbientVfx(float dt)
        {
            if (_playerAuraVisual != null)
            {
                _playerAuraVisual.transform.Rotate(Vector3.up, 55f * dt, Space.Self);
                Transform halo = _playerAuraVisual.transform.Find("OuterHalo");
                if (halo != null) halo.Rotate(Vector3.up, -95f * dt, Space.Self);
            }
            if (_rivalAuraVisual != null)
            {
                _rivalAuraVisual.transform.Rotate(Vector3.up, -55f * dt, Space.Self);
                Transform halo = _rivalAuraVisual.transform.Find("OuterHalo");
                if (halo != null) halo.Rotate(Vector3.up, 95f * dt, Space.Self);
            }

            if (_coaxVisual != null)
            {
                bool charged = _coaxBonus > 1.01f;
                _coaxVisual.SetActive(charged);
                if (charged)
                {
                    _coaxVisual.transform.Rotate(Vector3.up, 160f * dt, Space.Self);
                    float pulse = 0.94f + Mathf.Sin(Time.time * 9f) * 0.10f;
                    _coaxVisual.transform.localScale = Vector3.one * pulse;
                }
            }

            if (_sapotVisual != null)
            {
                bool trapped = _sapotSlowTimer > 0f;
                _sapotVisual.SetActive(trapped);
                if (trapped)
                {
                    _sapotVisual.transform.Rotate(Vector3.up, 42f * dt, Space.Self);
                    float pulse = 0.96f + Mathf.Sin(Time.time * 7f) * 0.06f;
                    _sapotVisual.transform.localScale = Vector3.one * pulse;
                }
            }

            if (_kapitVisual != null)
            {
                bool braced = _kapitBraceTimer > 0f;
                _kapitVisual.SetActive(braced);
                if (braced)
                {
                    _kapitVisual.transform.Rotate(Vector3.up, -110f * dt, Space.Self);
                    Transform dome = _kapitVisual.transform.Find("DomeRing");
                    if (dome != null) dome.Rotate(Vector3.up, 210f * dt, Space.Self);
                    float pulse = 0.95f + Mathf.Sin(Time.time * 8f) * 0.08f;
                    _kapitVisual.transform.localScale = Vector3.one * pulse;
                }
            }

            _ambientMoteTimer -= dt;
            if (_ambientMoteTimer <= 0f)
            {
                _ambientMoteTimer = 0.16f;
                if (_playerModel != null)
                {
                    Color c = _coaxBonus > 1.01f ? new Color(1f, 0.84f, 0.22f) : (_kapitBraceTimer > 0f ? new Color(0.25f, 0.95f, 0.55f) : _playerSpider.auraColor);
                    SpawnRisingMote(_playerModel.transform.position, c, 0.48f);
                }
                if (_rivalModel != null)
                {
                    Color c = _sapotSlowTimer > 0f ? new Color(0.95f, 0.98f, 1f) : _rivalSpider.auraColor;
                    SpawnRisingMote(_rivalModel.transform.position, c, 0.48f);
                }
            }
        }

        private static void AnimateLegs(List<Transform> legs, float speed)
        {
            for (int i = 0; i < legs.Count; i++)
            {
                if (legs[i] == null) continue;
                Vector3 euler = legs[i].localEulerAngles;
                euler.z = Mathf.Sin(Time.time * speed + i * 0.9f) * 6f;
                legs[i].localEulerAngles = euler;
            }
        }

        private void CoaxBalance(int dir)
        {
            if (!_inDuel) return;
            if (_coaxCd > 0.02f)
            {
                if (coaxOrb != null) coaxOrb.TriggerCooldownShake();
                return;
            }

            _coaxCd = CoaxCooldown;
            if (coaxOrb != null) coaxOrb.TriggerCast();

            if (dir == 0) _balance += (0.5f - _balance) * 0.5f;
            else _balance = Mathf.Clamp(_balance + dir * 0.14f, 0.08f, 0.92f);

            _coaxBonus = 1.25f;
            Vector3 pPos = _playerModel != null ? _playerModel.transform.position + Vector3.up * 0.25f : Vector3.zero;
            Color gold = new Color(1f, 0.84f, 0.22f);
            SpawnSpiralBurst(pPos, gold);
            SpawnShockwaveRing(pPos, gold, 1.05f);
            ShowImpactPopup("BALANSE! +25% HATAW", gold);
            GameAudioManager.Instance?.PlayUiClick();
            SetCombatLog("Balanse! Gitna ang patpat at +25% susunod na atake!");
            UpdateSkillOrbs();
            RefreshBars();
        }

        private void ExecuteMove(string move)
        {
            if (!_inDuel) return;

            if (move == "STRIKE")
            {
                if (_strikeCd > 0.02f || _globalGcd > 0.02f)
                {
                    if (_strikeCd > 0.02f && strikeOrb != null) strikeOrb.TriggerCooldownShake();
                    return;
                }
                _strikeCd = StrikeCooldown;
                _globalGcd = GlobalGcd;
                if (strikeOrb != null) strikeOrb.TriggerCast();
            }
            else if (move == "SAPOT")
            {
                if (_sapotCd > 0.02f || _globalGcd > 0.02f)
                {
                    if (_sapotCd > 0.02f && sapotOrb != null) sapotOrb.TriggerCooldownShake();
                    return;
                }
                _sapotCd = SapotCooldown;
                _globalGcd = GlobalGcd;
                if (sapotOrb != null) sapotOrb.TriggerCast();
            }
            else if (move == "KAPIT")
            {
                if (_kapitCd > 0.02f || _globalGcd > 0.02f)
                {
                    if (_kapitCd > 0.02f && kapitOrb != null) kapitOrb.TriggerCooldownShake();
                    return;
                }
                _kapitCd = KapitCooldown;
                _globalGcd = GlobalGcd;
                if (kapitOrb != null) kapitOrb.TriggerCast();
            }
            else
            {
                return;
            }

            _pCooldown = _globalGcd;
            float tierMult = posporoManager != null ? 1f + (posporoManager.TingtingTier - 1) * 0.15f : 1f;

            if (move == "STRIKE")
            {
                Vector3 startWorld = _playerModel != null ? _playerModel.transform.position + Vector3.up * 0.25f : Vector3.zero;
                bool boosted = _coaxBonus > 1.01f;
                _pX = Mathf.Min(_eX - 0.55f, _pX + 0.55f);
                _pLungeArc = 1f;
                int dmg = Mathf.RoundToInt(_playerSpider.atk * tierMult * _coaxBonus * Random.Range(0.9f, 1.15f));
                _coaxBonus = 1f;
                _rivalSpider.hp = Mathf.Max(0, _rivalSpider.hp - dmg);
                _rivalSpider.grip = Mathf.Max(0, _rivalSpider.grip - Mathf.RoundToInt(dmg * 0.75f));
                _eX = Mathf.Min(3.35f, _eX + 0.48f);
                _eHitShake = 0.28f;
                if (_playerAnim != null) { _playerAnim.CrossFadeInFixedTime("Attack", 0.05f); _playerAnimTimer = 0.52f; }
                if (_rivalAnim != null) { _rivalAnim.CrossFadeInFixedTime("TakeDamage", 0.05f); _rivalAnimTimer = 0.36f; }

                Vector3 hitPos = _rivalModel != null ? _rivalModel.transform.position + Vector3.up * 0.28f : Vector3.zero;
                Color strikeCol = boosted ? new Color(1f, 0.86f, 0.20f) : Color.Lerp(new Color(0.98f, 0.78f, 0.24f), _playerSpider.auraColor, 0.5f);
                SpawnDashTrail(startWorld, hitPos + Vector3.left * 0.35f, strikeCol);
                SpawnSlashCross(hitPos, strikeCol, boosted);
                SpawnShockwaveRing(hitPos, strikeCol, boosted ? 1.55f : 1.20f);
                SpawnBurst(hitPos, strikeCol, boosted ? 18 : 14);
                TriggerCameraShake(boosted ? 0.22f : 0.16f, boosted ? 0.18f : 0.11f);
                GameAudioManager.Instance?.PlayDuelStrike();
                ShowImpactPopup(boosted ? $"MALAKAS NA HATAW! -{dmg}" : $"HATAW! -{dmg}", strikeCol);
                SetCombatLog(boosted
                    ? $"MALAKAS NA HATAW ni {_playerSpider.displayName}! -{dmg} Buhay!"
                    : $"Sumugod si {_playerSpider.displayName}! -{dmg} Buhay sa kalaban!");
            }
            else if (move == "SAPOT")
            {
                _sapotSlowTimer = 3.2f;
                _rivalSpider.grip = Mathf.Max(0, _rivalSpider.grip - 14);
                Vector3 pPos = _playerModel != null ? _playerModel.transform.position + Vector3.up * 0.32f : Vector3.zero;
                Vector3 rPos = _rivalModel != null ? _rivalModel.transform.position + Vector3.up * 0.28f : Vector3.zero;
                Color silkCol = new Color(0.45f, 0.90f, 1f);
                SpawnProjectile(pPos, rPos, Color.white, 0.14f);
                SpawnShockwaveRing(rPos, silkCol, 1.35f);
                SpawnBurst(rPos, Color.white, 12);
                GameAudioManager.Instance?.PlayDuelSapot();
                ShowImpactPopup("SAPOT! PINABAGAL!", silkCol);
                SetCombatLog("SAPOT! Binalot sa sapot at pinabagal ang kalaban!");
            }
            else if (move == "KAPIT")
            {
                _kapitBraceTimer = 2.6f;
                _playerSpider.grip = Mathf.Min(_playerSpider.maxGrip, _playerSpider.grip + 24);
                _balance += (0.5f - _balance) * 0.55f;
                Vector3 pPos = _playerModel != null ? _playerModel.transform.position + Vector3.up * 0.22f : Vector3.zero;
                Color shieldCol = new Color(0.84f, 0.44f, 1f);
                SpawnShockwaveRing(pPos, shieldCol, 1.30f);
                SpawnSpiralBurst(pPos, shieldCol);
                GameAudioManager.Instance?.PlayDuelKapit();
                ShowImpactPopup("KAPIT SHIELD! +24 KAPIT", shieldCol);
                SetCombatLog("KAPIT! Kumapit nang mahigpit at +24 Kapit!");
            }

            UpdateSkillOrbs();
            RefreshBars();
            CheckWinner();
        }

        private void UpdateSkillOrbs()
        {
            float strShow = Mathf.Max(_strikeCd, _globalGcd);
            float strDur = _strikeCd > 0.01f ? StrikeCooldown : GlobalGcd;
            if (strikeOrb != null)
            {
                strikeOrb.SetCooldownState(strShow, strDur);
                strikeOrb.SetHighlighted(_coaxBonus > 1.01f);
            }
            float sapShow = Mathf.Max(_sapotCd, _globalGcd);
            float sapDur = _sapotCd > 0.01f ? SapotCooldown : GlobalGcd;
            if (sapotOrb != null) sapotOrb.SetCooldownState(sapShow, sapDur);

            float kapShow = Mathf.Max(_kapitCd, _globalGcd);
            float kapDur = _kapitCd > 0.01f ? KapitCooldown : GlobalGcd;
            if (kapitOrb != null) kapitOrb.SetCooldownState(kapShow, kapDur);

            if (coaxOrb != null) coaxOrb.SetCooldownState(_coaxCd, CoaxCooldown);
        }

        private void ShowImpactPopup(string text, Color col)
        {
            if (impactPopupText == null) return;
            impactPopupText.text = text;
            _impactColor = col;
            _impactTimer = 0.68f;
            impactPopupText.gameObject.SetActive(true);
            RectTransform rt = impactPopupText.rectTransform;
            rt.anchoredPosition = new Vector2(0f, 118f);
            rt.localScale = Vector3.one * 0.72f;
        }

        private void UpdateDuelHudAnimations(float dt)
        {
            if (playerFighterCard != null && _hasCardBasePos)
            {
                Vector2 shake = _pHitShake > 0f
                    ? new Vector2(Mathf.Sin(_pHitShake * 82f) * 8f * (_pHitShake / 0.25f), Mathf.Cos(_pHitShake * 64f) * 4f)
                    : Vector2.zero;
                playerFighterCard.anchoredPosition = _pCardBasePos + shake;
            }
            if (rivalFighterCard != null && _hasCardBasePos)
            {
                Vector2 shake = _eHitShake > 0f
                    ? new Vector2(Mathf.Sin(_eHitShake * 82f) * 8f * (_eHitShake / 0.28f), Mathf.Cos(_eHitShake * 64f) * 4f)
                    : Vector2.zero;
                rivalFighterCard.anchoredPosition = _rCardBasePos + shake;
            }

            if (vsBadgeRect != null)
            {
                float pulse = 1.0f + Mathf.Sin(Time.unscaledTime * 5.2f) * 0.055f;
                vsBadgeRect.localScale = Vector3.one * pulse;
            }

            if (impactPopupText != null && _impactTimer > 0f)
            {
                _impactTimer = Mathf.Max(0f, _impactTimer - dt);
                float u = 1f - (_impactTimer / 0.68f);
                RectTransform rt = impactPopupText.rectTransform;
                rt.anchoredPosition = new Vector2(0f, 118f + u * 44f);
                float pop = u < 0.20f ? Mathf.Lerp(0.72f, 1.18f, u / 0.20f) : Mathf.Lerp(1.18f, 1.0f, (u - 0.20f) / 0.80f);
                rt.localScale = Vector3.one * pop;
                Color c = _impactColor;
                c.a = u > 0.65f ? Mathf.Clamp01(1f - (u - 0.65f) / 0.35f) : 1f;
                impactPopupText.color = c;
                if (_impactTimer <= 0f) impactPopupText.gameObject.SetActive(false);
            }
        }

        private void CheckWinner()
        {
            bool won = _rivalSpider.hp <= 0 || _rivalSpider.grip <= 0 || _eX >= 3.3f;
            bool lost = _playerSpider.hp <= 0 || _playerSpider.grip <= 0 || _pX <= -3.3f || _balance <= 0.05f || _balance >= 0.95f;
            if (!won && !lost) return;

            _inDuel = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (duelCamera != null && _hasCamBasePos) duelCamera.transform.localPosition = _duelCamBaseLocalPos;
            if (duelHudPanel != null) duelHudPanel.SetActive(false);
            if (resultModal != null)
            {
                resultModal.SetActive(true);
                UiPanelAnimator.PlayOpen(resultModal);
            }

            if (won)
            {
                if (_rivalAnim != null) _rivalAnim.CrossFadeInFixedTime("Death", 0.08f);
                if (_rivalModel != null) SpawnShockwaveRing(_rivalModel.transform.position + Vector3.up * 0.2f, new Color(1f, 0.84f, 0.22f), 1.8f);
                GameAudioManager.Instance?.PlayVictory();
                if (posporoManager != null)
                {
                    posporoManager.AddBarya(_rewardBarya);
                    posporoManager.AwardActiveSpiderXp(45);
                    posporoManager.RecordDuelWin();
                    posporoManager.AwardPlayerXp(45);
                }
                if (resultTitleText != null) resultTitleText.text = "PANALO SA TINGTING!";
                if (resultBodyText != null) resultBodyText.text = $"Natalo mo ang {_rivalSpider.displayName} ni {_rivalOwnerName}!\nNakuha: +{_rewardBarya} Barya at +45 XP.";
            }
            else
            {
                if (_playerAnim != null) _playerAnim.CrossFadeInFixedTime("Death", 0.08f);
                if (_playerModel != null) SpawnShockwaveRing(_playerModel.transform.position + Vector3.up * 0.2f, new Color(0.95f, 0.22f, 0.28f), 1.6f);
                GameAudioManager.Instance?.PlayDefeat();
                if (resultTitleText != null) resultTitleText.text = "NAHULOG SA TINGTING!";
                if (resultBodyText != null) resultBodyText.text = "Nawalan ng balanse o lakas ang iyong gagamba! Lumapit sa Tindahan ng Gagamba para sa libreng Hamog.";
            }
        }

        private void ExitDuel()
        {
            ClearAllFx();
            if (duelCamera != null && _hasCamBasePos) duelCamera.transform.localPosition = _duelCamBaseLocalPos;
            if (resultModal != null) resultModal.SetActive(false);
            if (duelStageRoot != null) duelStageRoot.SetActive(false);
            if (duelCamera != null) duelCamera.enabled = false;
            if (playerCamera != null) playerCamera.enabled = true;
            if (gameplayHud != null && !IsMainMenuActive()) gameplayHud.SetVisible(true);
            GameAudioManager.Instance?.PlayExploreMusic();

            if (posporoManager != null) posporoManager.RefreshUI();
            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (playerController != null && !IsMainMenuActive() && !otherOpen && Time.timeScale > 0f)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private bool IsMainMenuActive()
        {
            Transform menuPanel = transform.Find("MenuPanel");
            return menuPanel != null && menuPanel.gameObject.activeSelf;
        }

        private void OnDestroy()
        {
            ClearAllFx();
        }

        private Material CreateFxMaterial(Color col)
        {
            if (_fxShader == null) _fxShader = Shader.Find("Sprites/Default");
            Material mat = _fxShader != null ? new Material(_fxShader) { color = col } : null;
            if (mat != null) _ownedMaterials.Add(mat);
            return mat;
        }

        private void RefreshBars()
        {
            if (_playerSpider == null || _rivalSpider == null) return;

            float dt = Time.deltaTime;
            float targetPHp = (float)_playerSpider.hp / Mathf.Max(1, _playerSpider.maxHp);
            float targetPGrip = (float)_playerSpider.grip / Mathf.Max(1, _playerSpider.maxGrip);
            float targetRHp = (float)_rivalSpider.hp / Mathf.Max(1, _rivalSpider.maxHp);
            float targetRGrip = (float)_rivalSpider.grip / Mathf.Max(1, _rivalSpider.maxGrip);

            _pHpVis = Mathf.Lerp(_pHpVis, targetPHp, dt * 16f);
            _pGripVis = Mathf.Lerp(_pGripVis, targetPGrip, dt * 16f);
            _rHpVis = Mathf.Lerp(_rHpVis, targetRHp, dt * 16f);
            _rGripVis = Mathf.Lerp(_rGripVis, targetRGrip, dt * 16f);

            _pHpTrailVis = _pHpTrailVis > targetPHp ? Mathf.Lerp(_pHpTrailVis, targetPHp, dt * 4.5f) : _pHpVis;
            _rHpTrailVis = _rHpTrailVis > targetRHp ? Mathf.Lerp(_rHpTrailVis, targetRHp, dt * 4.5f) : _rHpVis;

            SetBarRatio(playerHpFill, _pHpVis);
            SetBarRatio(playerHpTrail, _pHpTrailVis);
            SetBarRatio(playerGripFill, _pGripVis);
            SetBarRatio(rivalHpFill, _rHpVis);
            SetBarRatio(rivalHpTrail, _rHpTrailVis);
            SetBarRatio(rivalGripFill, _rGripVis);

            if (playerHpText != null) playerHpText.text = $"BUHAY {_playerSpider.hp} / {_playerSpider.maxHp}";
            if (playerGripText != null) playerGripText.text = $"KAPIT {_playerSpider.grip} / {_playerSpider.maxGrip}";
            if (rivalHpText != null) rivalHpText.text = $"BUHAY {_rivalSpider.hp} / {_rivalSpider.maxHp}";
            if (rivalGripText != null) rivalGripText.text = $"KAPIT {_rivalSpider.grip} / {_rivalSpider.maxGrip}";

            if (balancePin != null)
            {
                float xPos = (_balance - 0.5f) * 436f;
                balancePin.anchoredPosition = Vector2.Lerp(balancePin.anchoredPosition, new Vector2(xPos, 0f), dt * 20f);
                Image pinImg = balancePin.GetComponent<Image>();
                if (pinImg != null)
                {
                    bool danger = _balance < 0.22f || _balance > 0.78f;
                    pinImg.color = danger ? new Color(1f, 0.26f, 0.30f, 1f) : new Color(1f, 0.86f, 0.24f, 1f);
                }
            }
        }

        private static void SetBarRatio(Image bar, float ratio)
        {
            if (bar == null) return;
            ratio = Mathf.Clamp01(ratio);
            RectTransform rt = bar.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(ratio, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private GameObject CreateFighterAura(Transform parent, Color auraCol, bool highTier, bool isKing)
        {
            GameObject root = new GameObject("SpeciesAura");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0.08f, 0f);

            Material mat = CreateFxMaterial(new Color(auraCol.r, auraCol.g, auraCol.b, 0.92f));

            const int segs = 8;
            const float rad = 0.72f;
            for (int i = 0; i < segs; i++)
            {
                float a = (i / (float)segs) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(root.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * rad, 0f, Mathf.Sin(a) * rad);
                seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                seg.transform.localScale = new Vector3(0.05f, 0.05f, 0.36f);
                if (mat != null) seg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }

            if (highTier || isKing)
            {
                GameObject halo = new GameObject("OuterHalo");
                halo.transform.SetParent(root.transform, false);
                halo.transform.localPosition = new Vector3(0f, 0.24f, 0f);
                halo.transform.localRotation = Quaternion.Euler(16f, 0f, -12f);

                Color bright = Color.Lerp(auraCol, Color.white, 0.3f);
                Material haloMat = CreateFxMaterial(new Color(bright.r, bright.g, bright.b, 0.85f));
                int haloSegs = isKing ? 10 : 8;
                float haloRad = isKing ? 0.96f : 0.86f;
                for (int i = 0; i < haloSegs; i++)
                {
                    float a = (i / (float)haloSegs) * Mathf.PI * 2f;
                    GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(seg.GetComponent<Collider>());
                    seg.transform.SetParent(halo.transform, false);
                    seg.transform.localPosition = new Vector3(Mathf.Cos(a) * haloRad, 0f, Mathf.Sin(a) * haloRad);
                    seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                    seg.transform.localScale = new Vector3(0.04f, 0.04f, isKing ? 0.32f : 0.24f);
                    if (haloMat != null) seg.GetComponent<MeshRenderer>().sharedMaterial = haloMat;
                }
            }

            GameObject lightObj = new GameObject("AuraLight");
            lightObj.transform.SetParent(root.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            Light pt = lightObj.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = auraCol;
            pt.range = 3.6f;
            pt.intensity = isKing ? 2.6f : (highTier ? 1.8f : 1.25f);

            return root;
        }

        private GameObject CreateCoaxAura(Transform parent)
        {
            GameObject root = new GameObject("CoaxChargeAura");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0.36f, 0f);

            Material mat = CreateFxMaterial(new Color(1f, 0.86f, 0.24f, 0.95f));
            for (int i = 0; i < 6; i++)
            {
                float a = (i / 6f) * Mathf.PI * 2f;
                GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(orb.GetComponent<Collider>());
                orb.transform.SetParent(root.transform, false);
                orb.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.68f, (i % 2 == 0 ? 0.12f : -0.10f), Mathf.Sin(a) * 0.68f);
                orb.transform.localRotation = Quaternion.Euler(25f, -a * Mathf.Rad2Deg, 25f);
                orb.transform.localScale = new Vector3(0.08f, 0.22f, 0.08f);
                if (mat != null) orb.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return root;
        }

        private GameObject CreateSapotStrands(Transform parent)
        {
            GameObject root = new GameObject("SapotSilkStrands");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0.32f, 0f);

            Material silkMat = CreateFxMaterial(new Color(0.95f, 0.98f, 1f, 0.94f));
            for (int i = 0; i < 10; i++)
            {
                GameObject strand = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(strand.GetComponent<Collider>());
                strand.transform.SetParent(root.transform, false);
                float yOff = ((i / 9f) - 0.5f) * 0.48f;
                strand.transform.localPosition = new Vector3(0f, yOff, 0f);
                strand.transform.localRotation = Quaternion.Euler(22f * ((i % 3) - 1), i * 36f, 32f * (i % 2 == 0 ? 1 : -1));
                strand.transform.localScale = new Vector3(1.15f, 0.032f, 0.032f);
                if (silkMat != null) strand.GetComponent<MeshRenderer>().sharedMaterial = silkMat;
            }
            return root;
        }

        private GameObject CreateKapitAura(Transform parent, Color col)
        {
            GameObject root = new GameObject("KapitGripAura");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0.05f, 0f);

            Material mat = CreateFxMaterial(col);
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(root.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.78f, 0f, Mathf.Sin(a) * 0.78f);
                seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                seg.transform.localScale = new Vector3(0.06f, 0.06f, 0.38f);
                if (mat != null) seg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }

            GameObject dome = new GameObject("DomeRing");
            dome.transform.SetParent(root.transform, false);
            dome.transform.localPosition = new Vector3(0f, 0.38f, 0f);
            Material goldMat = CreateFxMaterial(new Color(0.95f, 0.90f, 0.35f, 0.92f));
            for (int i = 0; i < 6; i++)
            {
                float a = (i / 6f) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(dome.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.56f, 0f, Mathf.Sin(a) * 0.56f);
                seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                seg.transform.localScale = new Vector3(0.05f, 0.05f, 0.30f);
                if (goldMat != null) seg.GetComponent<MeshRenderer>().sharedMaterial = goldMat;
            }
            return root;
        }

        private void SpawnDashTrail(Vector3 startWorld, Vector3 endWorld, Color col)
        {
            if (duelStageRoot == null) return;
            Material mat = CreateFxMaterial(col);
            for (int i = 1; i <= 3; i++)
            {
                float t = i / 4f;
                GameObject streak = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(streak.GetComponent<Collider>());
                streak.transform.SetParent(duelStageRoot.transform, true);
                streak.transform.position = Vector3.Lerp(startWorld, endWorld, t);
                Vector3 dir = endWorld - startWorld;
                if (dir.sqrMagnitude > 0.001f) streak.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
                Vector3 s = new Vector3(0.06f, 0.06f, 0.42f);
                streak.transform.localScale = s;
                if (mat != null) streak.GetComponent<MeshRenderer>().sharedMaterial = mat;
                _particles.Add(new ParticleCube { go = streak, vel = Vector3.zero, baseScale = s, gravityScale = 0f, life = 0.18f, maxLife = 0.18f });
            }
        }

        private void SpawnSlashCross(Vector3 worldPos, Color col, bool boosted)
        {
            if (duelStageRoot == null) return;
            Material outerMat = CreateFxMaterial(col);
            Material coreMat = CreateFxMaterial(Color.white);
            float len = boosted ? 1.35f : 1.02f;

            for (int i = -1; i <= 1; i += 2)
            {
                GameObject outer = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(outer.GetComponent<Collider>());
                outer.transform.SetParent(duelStageRoot.transform, true);
                outer.transform.position = worldPos + Vector3.back * 0.25f;
                outer.transform.rotation = Quaternion.Euler(0f, 0f, i * 42f);
                Vector3 os = new Vector3(len, 0.09f, 0.05f);
                outer.transform.localScale = os;
                if (outerMat != null) outer.GetComponent<MeshRenderer>().sharedMaterial = outerMat;
                _particles.Add(new ParticleCube { go = outer, vel = Vector3.up * 0.4f, baseScale = os, gravityScale = 0f, life = 0.24f, maxLife = 0.24f });

                GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(core.GetComponent<Collider>());
                core.transform.SetParent(duelStageRoot.transform, true);
                core.transform.position = worldPos + Vector3.back * 0.28f;
                core.transform.rotation = Quaternion.Euler(0f, 0f, i * 42f);
                Vector3 cs = new Vector3(len * 0.85f, 0.04f, 0.05f);
                core.transform.localScale = cs;
                if (coreMat != null) core.GetComponent<MeshRenderer>().sharedMaterial = coreMat;
                _particles.Add(new ParticleCube { go = core, vel = Vector3.up * 0.4f, baseScale = cs, gravityScale = 0f, life = 0.18f, maxLife = 0.18f });
            }
        }

        private void SpawnShockwaveRing(Vector3 worldPos, Color col, float maxScale)
        {
            if (duelStageRoot == null) return;
            GameObject ring = new GameObject("ShockwaveRing");
            ring.transform.SetParent(duelStageRoot.transform, true);
            ring.transform.position = worldPos;
            ring.transform.localScale = Vector3.one * 0.35f;

            Material mat = CreateFxMaterial(col);
            const int segs = 12;
            for (int i = 0; i < segs; i++)
            {
                float a = (i / (float)segs) * Mathf.PI * 2f;
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(ring.transform, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.6f, 0f, Mathf.Sin(a) * 0.6f);
                seg.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                seg.transform.localScale = new Vector3(0.05f, 0.05f, 0.30f);
                if (mat != null) seg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }

            _shockwaves.Add(new ShockwaveFx { root = ring, life = 0.30f, maxLife = 0.30f, startScale = 0.35f, maxScale = maxScale });
        }

        private void SpawnProjectile(Vector3 startPos, Vector3 endPos, Color col, float duration)
        {
            if (duelStageRoot == null) return;
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(orb.GetComponent<Collider>());
            orb.transform.SetParent(duelStageRoot.transform, true);
            orb.transform.position = startPos;
            orb.transform.localScale = Vector3.one * 0.22f;
            Material mat = CreateFxMaterial(col);
            if (mat != null) orb.GetComponent<MeshRenderer>().sharedMaterial = mat;

            _projectiles.Add(new ProjectileFx { go = orb, startPos = startPos, endPos = endPos, color = col, elapsed = 0f, duration = duration });
        }

        private void SpawnSpiralBurst(Vector3 worldPos, Color col)
        {
            if (duelStageRoot == null) return;
            Material mat = CreateFxMaterial(col);
            for (int i = 0; i < 10; i++)
            {
                float a = (i / 10f) * Mathf.PI * 2f;
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(duelStageRoot.transform, true);
                cube.transform.position = worldPos + new Vector3(Mathf.Cos(a) * 0.45f, 0f, Mathf.Sin(a) * 0.45f);
                cube.transform.localScale = Vector3.one * 0.11f;
                if (mat != null) cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
                Vector3 vel = new Vector3(Mathf.Cos(a) * 1.4f, 2.6f, Mathf.Sin(a) * 1.4f);
                _particles.Add(new ParticleCube { go = cube, vel = vel, baseScale = Vector3.one * 0.11f, gravityScale = 0.25f, life = 0.48f, maxLife = 0.48f });
            }
        }

        private void SpawnRisingMote(Vector3 spiderWorldPos, Color col, float radius)
        {
            if (duelStageRoot == null) return;
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(duelStageRoot.transform, true);
            float a = Random.Range(0f, Mathf.PI * 2f);
            cube.transform.position = spiderWorldPos + new Vector3(Mathf.Cos(a) * radius, 0.08f, Mathf.Sin(a) * radius);
            Vector3 s = Vector3.one * 0.06f;
            cube.transform.localScale = s;
            Material mat = CreateFxMaterial(col);
            if (mat != null) cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
            _particles.Add(new ParticleCube { go = cube, vel = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0.9f, 1.5f), Random.Range(-0.2f, 0.2f)), baseScale = s, gravityScale = 0f, life = 0.65f, maxLife = 0.65f });
        }

        private void SpawnBurst(Vector3 worldPos, Color col, int count = 10)
        {
            if (duelStageRoot == null) return;
            Material mat = CreateFxMaterial(col);
            for (int i = 0; i < count; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(duelStageRoot.transform, true);
                cube.transform.position = worldPos;
                cube.transform.localScale = Vector3.one * 0.12f;
                if (mat != null) cube.GetComponent<MeshRenderer>().sharedMaterial = mat;
                Vector3 vel = new Vector3(Random.Range(-3.0f, 3.0f), Random.Range(1.4f, 3.8f), Random.Range(-2.2f, 2.2f));
                _particles.Add(new ParticleCube { go = cube, vel = vel, baseScale = Vector3.one * 0.13f, gravityScale = 1f, life = 0.44f, maxLife = 0.44f });
            }
        }

        private void TriggerCameraShake(float duration, float magnitude)
        {
            _camShakeTimer = Mathf.Max(_camShakeTimer, duration);
            _camShakeMag = Mathf.Max(_camShakeMag, magnitude);
        }

        private void UpdateCameraShake(float dt)
        {
            if (duelCamera == null || !_hasCamBasePos) return;
            if (_camShakeTimer > 0f)
            {
                _camShakeTimer = Mathf.Max(0f, _camShakeTimer - dt);
                float fade = _camShakeTimer / 0.22f;
                Vector2 jitter = Random.insideUnitCircle * (_camShakeMag * Mathf.Clamp01(fade));
                duelCamera.transform.localPosition = _duelCamBaseLocalPos + new Vector3(jitter.x, jitter.y, 0f);
            }
            else
            {
                duelCamera.transform.localPosition = _duelCamBaseLocalPos;
                _camShakeMag = 0f;
            }
        }

        private void UpdateParticles(float dt)
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                ParticleCube p = _particles[i];
                p.life -= dt;
                if (p.life <= 0f || p.go == null)
                {
                    if (p.go != null) Destroy(p.go);
                    _particles.RemoveAt(i);
                    continue;
                }
                p.vel.y -= 9.8f * p.gravityScale * dt;
                p.go.transform.position += p.vel * dt;
                p.go.transform.localScale = p.baseScale * Mathf.Clamp01(p.life / Mathf.Max(0.01f, p.maxLife));
            }
        }

        private void UpdateShockwaves(float dt)
        {
            for (int i = _shockwaves.Count - 1; i >= 0; i--)
            {
                ShockwaveFx sw = _shockwaves[i];
                sw.life -= dt;
                if (sw.life <= 0f || sw.root == null)
                {
                    if (sw.root != null) Destroy(sw.root);
                    _shockwaves.RemoveAt(i);
                    continue;
                }
                float progress = 1f - Mathf.Clamp01(sw.life / Mathf.Max(0.01f, sw.maxLife));
                float s = Mathf.Lerp(sw.startScale, sw.maxScale, progress);
                sw.root.transform.localScale = new Vector3(s, Mathf.Max(0.15f, (1f - progress) * 0.9f), s);
                sw.root.transform.Rotate(Vector3.up, 180f * dt, Space.Self);
            }
        }

        private void UpdateProjectiles(float dt)
        {
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                ProjectileFx pr = _projectiles[i];
                if (pr.go == null)
                {
                    _projectiles.RemoveAt(i);
                    continue;
                }
                pr.elapsed += dt;
                float t = Mathf.Clamp01(pr.elapsed / Mathf.Max(0.01f, pr.duration));
                Vector3 pos = Vector3.Lerp(pr.startPos, pr.endPos, t);
                pos.y += Mathf.Sin(t * Mathf.PI) * 0.35f;
                pr.go.transform.position = pos;

                pr.trailAccum += dt;
                if (pr.trailAccum >= 0.025f && duelStageRoot != null)
                {
                    pr.trailAccum = 0f;
                    GameObject trail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(trail.GetComponent<Collider>());
                    trail.transform.SetParent(duelStageRoot.transform, true);
                    trail.transform.position = pos;
                    Vector3 ts = Vector3.one * 0.08f;
                    trail.transform.localScale = ts;
                    Material tMat = CreateFxMaterial(pr.color);
                    if (tMat != null) trail.GetComponent<MeshRenderer>().sharedMaterial = tMat;
                    _particles.Add(new ParticleCube { go = trail, vel = Vector3.zero, baseScale = ts, gravityScale = 0f, life = 0.22f, maxLife = 0.22f });
                }

                if (t >= 1f)
                {
                    Destroy(pr.go);
                    _projectiles.RemoveAt(i);
                }
            }
        }

        private void ClearAllFx()
        {
            for (int i = 0; i < _particles.Count; i++) if (_particles[i].go != null) Destroy(_particles[i].go);
            _particles.Clear();
            for (int i = 0; i < _shockwaves.Count; i++) if (_shockwaves[i].root != null) Destroy(_shockwaves[i].root);
            _shockwaves.Clear();
            for (int i = 0; i < _projectiles.Count; i++) if (_projectiles[i].go != null) Destroy(_projectiles[i].go);
            _projectiles.Clear();
            for (int i = 0; i < _ownedMaterials.Count; i++) if (_ownedMaterials[i] != null) Destroy(_ownedMaterials[i]);
            _ownedMaterials.Clear();
        }

        private void SetCombatLog(string msg)
        {
            if (combatLogText != null) combatLogText.text = msg;
        }
    }
}
