using Project.Audio;
using Project.Inventory;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Gagamba
{
    public class SteadyHandCatchUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private GameplayHudController gameplayHud;
        [SerializeField] private BackpackManager backpackManager;
        [SerializeField] private PosporoManager posporoManager;
        [SerializeField] private GameObject tamePromptPanel;
        [SerializeField] private TextMeshProUGUI tamePromptText;
        [SerializeField] private GameObject catchModal;
        [SerializeField] private TextMeshProUGUI catchTitleText;
        [SerializeField] private TextMeshProUGUI tameStatusText;
        [SerializeField] private Image resistanceFillImage;
        [SerializeField] private TextMeshProUGUI resistancePercentText;
        [SerializeField] private Image playerMiniHpFill;
        [SerializeField] private TextMeshProUGUI playerMiniHpText;
        [SerializeField] private Image damageFlashOverlay;
        [SerializeField] private Image sweetRingImage;
        [SerializeField] private RectTransform shrinkingRingRect;
        [SerializeField] private Button snapButton;
        [SerializeField] private Button cancelButton;

        [Header("Spider Finder Indicator")]
        [SerializeField] private GameObject spiderIndicatorPanel;
        [SerializeField] private RectTransform spiderArrowRect;
        [SerializeField] private TextMeshProUGUI spiderIndicatorText;

        private WildSpiderSpot[] _spots;
        private WildSpiderSpot _nearestSpot;
        private WildSpiderSpot _activeSpot;
        private float _ringScale = 2.1f;
        private float _shrinkSpeed = 1.4f;
        private float _resistance;
        private float _maxResistance = 100f;
        private float _spiderFightTimer;
        private float _sweetPulseTimer;
        private Color _sweetFlashColor = Color.white;
        private float _damageFlashAlpha;
        private float _camShakeTimer;
        private Vector3 _camBaseLocalPos;
        private bool _hasCamBase;
        private bool _isCatching;

        private Image _shrinkingRingImage;
        private TextMeshProUGUI _tamePopupText;
        private float _popupTimer;
        private float _popupDuration = 0.65f;
        private Vector2 _popupBasePos = new Vector2(0f, 118f);
        private float _displayedResistance;
        private float _displayedPlayerHp;
        private int _comboCount;
        private bool _isTelegraphing;
        private float _telegraphTimer;
        private const float TelegraphDuration = 0.72f;
        private float _hitStopTimer;
        private bool _isFinishingCapture;
        private float _captureFinishTimer;
        private WildSpiderSpot _pendingCaughtSpot;
        private SpiderSpeciesId _pendingCaughtSpecies;
        private int _pendingCaughtLevel;

        public bool IsCatching => _isCatching;

        private void Start()
        {
            _spots = Object.FindObjectsByType<WildSpiderSpot>();
            ApplyPlainIndicatorStyle();
            if (tamePromptPanel != null) tamePromptPanel.SetActive(false);
            if (catchModal != null) catchModal.SetActive(false);
            if (damageFlashOverlay != null) damageFlashOverlay.color = new Color(0.85f, 0.08f, 0.12f, 0f);

            if (shrinkingRingRect != null)
            {
                _shrinkingRingImage = shrinkingRingRect.GetComponent<Image>();
            }
            EnsurePopupLabel();

            if (snapButton != null) snapButton.onClick.AddListener(AttemptPinch);
            if (cancelButton != null) cancelButton.onClick.AddListener(CancelCatch);
        }

        private void ApplyPlainIndicatorStyle()
        {
            if (spiderIndicatorPanel != null)
            {
                Image bg = spiderIndicatorPanel.GetComponent<Image>();
                if (bg != null) bg.enabled = false;
                Outline outline = spiderIndicatorPanel.GetComponent<Outline>();
                if (outline != null) outline.enabled = false;

                RectTransform indRect = spiderIndicatorPanel.GetComponent<RectTransform>();
                if (indRect != null)
                {
                    indRect.anchoredPosition = new Vector2(0f, -48f);
                    indRect.sizeDelta = new Vector2(520f, 30f);
                }

                HorizontalLayoutGroup hlg = spiderIndicatorPanel.GetComponent<HorizontalLayoutGroup>();
                if (hlg == null) hlg = spiderIndicatorPanel.AddComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.spacing = 10f;
                hlg.childControlWidth = false;
                hlg.childControlHeight = false;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;
            }

            if (spiderArrowRect != null)
            {
                spiderArrowRect.sizeDelta = new Vector2(22f, 22f);
                LayoutElement le = spiderArrowRect.GetComponent<LayoutElement>();
                if (le == null) le = spiderArrowRect.gameObject.AddComponent<LayoutElement>();
                le.preferredWidth = 22f;
                le.preferredHeight = 22f;
                le.minWidth = 22f;
                le.minHeight = 22f;

                Shadow arrowShadow = spiderArrowRect.GetComponent<Shadow>();
                if (arrowShadow == null) arrowShadow = spiderArrowRect.gameObject.AddComponent<Shadow>();
                arrowShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                arrowShadow.effectDistance = new Vector2(1.2f, -1.2f);
            }

            if (spiderIndicatorText != null)
            {
                RectTransform txtRect = spiderIndicatorText.rectTransform;
                txtRect.sizeDelta = new Vector2(360f, 28f);
                spiderIndicatorText.textWrappingMode = TextWrappingModes.NoWrap;
                spiderIndicatorText.alignment = TextAlignmentOptions.Left;
                spiderIndicatorText.fontSize = 17f;
                spiderIndicatorText.color = Color.white;

                ContentSizeFitter csf = spiderIndicatorText.GetComponent<ContentSizeFitter>();
                if (csf == null) csf = spiderIndicatorText.gameObject.AddComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

                Shadow txtShadow = spiderIndicatorText.GetComponent<Shadow>();
                if (txtShadow == null) txtShadow = spiderIndicatorText.gameObject.AddComponent<Shadow>();
                txtShadow.effectColor = new Color(0f, 0f, 0f, 0.88f);
                txtShadow.effectDistance = new Vector2(1.2f, -1.2f);
            }
        }

        private void Update()
        {
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            bool inDuel = duelMgr != null && duelMgr.IsInDuel;
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            bool mapOpen = mapCtrl != null && mapCtrl.IsOpen;
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            bool modalOpen = (posporoManager != null && posporoManager.IsOpen)
                || (backpackManager != null && backpackManager.IsOpen)
                || (shopMgr != null && shopMgr.IsOpen)
                || (lbMgr != null && lbMgr.IsOpen)
                || mapOpen;
            bool hudVisible = playerController != null && Time.timeScale > 0f && !inDuel && !IsMainMenuActive() && !_isCatching && !modalOpen;
            if (spiderIndicatorPanel != null)
            {
                spiderIndicatorPanel.SetActive(hudVisible);
                if (hudVisible) UpdateSpiderIndicator();
            }

            if (Time.timeScale == 0f || modalOpen)
            {
                if (tamePromptPanel != null && tamePromptPanel.activeSelf) tamePromptPanel.SetActive(false);
                return;
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (_isCatching)
            {
                float dt = Time.deltaTime;
                if (_isFinishingCapture)
                {
                    if (playerController != null && _pendingCaughtSpot != null)
                    {
                        playerController.SmoothLookAtWorldPoint(_pendingCaughtSpot.SpiderWorldPosition, dt, 8f, 72f);
                    }
                    _displayedResistance = Mathf.Lerp(_displayedResistance, 0f, dt * 16f);
                    RefreshResistanceBar();
                    UpdateTameFeedbackFx(dt);
                    _captureFinishTimer -= dt;
                    if (_captureFinishTimer <= 0f)
                    {
                        CompleteCapturedSpider();
                    }
                    return;
                }

                if (_hitStopTimer > 0f)
                {
                    _hitStopTimer = Mathf.Max(0f, _hitStopTimer - Time.unscaledDeltaTime);
                    if (playerController != null && _activeSpot != null)
                    {
                        playerController.SmoothLookAtWorldPoint(_activeSpot.SpiderWorldPosition, dt, 7.5f, _isTelegraphing ? 75f : 79f);
                    }
                    UpdateTameFeedbackFx(dt);
                    return;
                }

                if (playerController != null && _activeSpot != null)
                {
                    playerController.SmoothLookAtWorldPoint(_activeSpot.SpiderWorldPosition, dt, 7.5f, _isTelegraphing ? 75f : 79f);
                }

                float slowFactor = _isTelegraphing ? 0.88f : 1.0f;
                _ringScale -= _shrinkSpeed * slowFactor * dt;
                if (_ringScale < 0.44f)
                {
                    _ringScale = 2.08f;
                }

                if (shrinkingRingRect != null)
                {
                    shrinkingRingRect.localScale = Vector3.one * _ringScale;
                }
                UpdateShrinkingRingVisuals();

                _displayedResistance = Mathf.Lerp(_displayedResistance, _resistance, dt * 12f);
                RefreshResistanceBar();
                if (gameplayHud != null)
                {
                    _displayedPlayerHp = Mathf.Lerp(_displayedPlayerHp, gameplayHud.CurrentHealth, dt * 12f);
                    RefreshMiniPlayerHp();
                }

                UpdateTameFeedbackFx(dt);

                // Spider attack telegraph & bite cycle
                if (_isTelegraphing)
                {
                    _telegraphTimer -= dt;
                    float progress = 1f - Mathf.Clamp01(_telegraphTimer / TelegraphDuration);
                    if (_activeSpot != null) _activeSpot.SetTelegraphingAttack(true, progress);
                    if (_telegraphTimer <= 0f)
                    {
                        _isTelegraphing = false;
                        if (_activeSpot != null) _activeSpot.SetTelegraphingAttack(false, 0f);
                        _spiderFightTimer = Mathf.Max(1.45f, 2.45f - (_activeSpot != null ? _activeSpot.Level * 0.12f : 0f));
                        SpiderCounterAttack(false);
                        if (!_isCatching) return;
                    }
                }
                else
                {
                    _spiderFightTimer -= dt;
                    if (_spiderFightTimer <= 0f)
                    {
                        _isTelegraphing = true;
                        _telegraphTimer = TelegraphDuration;
                        if (_activeSpot != null) _activeSpot.SetTelegraphingAttack(true, 0.1f);
                        SetStatus("AATAKE ANG GAGAMBA! Siluin ngayon upang salagin!");
                    }
                }

                if (kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame ||
                    (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
                {
                    AttemptPinch();
                }
                else if (kb.escapeKey.wasPressedThisFrame)
                {
                    CancelCatch();
                }
                return;
            }

            if (playerController == null || !playerController.enabled)
            {
                if (tamePromptPanel != null && tamePromptPanel.activeSelf) tamePromptPanel.SetActive(false);
                return;
            }

            UpdateNearestSpot();
            if (_nearestSpot != null)
            {
                SpiderSpeciesData sp = GagambaCatalog.GetSpecies(_nearestSpot.SpeciesId);
                bool hasStick = backpackManager != null && backpackManager.HasStickEquipped;
                int stickTier = posporoManager != null ? posporoManager.StickTier : 1;
                bool strongEnough = stickTier >= sp.requiredStickTier;

                if (tamePromptPanel != null && !tamePromptPanel.activeSelf) tamePromptPanel.SetActive(true);
                if (tamePromptText != null)
                {
                    if (!hasStick)
                    {
                        tamePromptText.text = $"Isuot ang Lambat [B] para hulihin ang {sp.displayName}";
                    }
                    else if (!strongEnough)
                    {
                        tamePromptText.text = $"Kailangan: Lambat Antas {sp.requiredStickTier} para sa {sp.displayName}! (Ikaw: A{stickTier})";
                    }
                    else
                    {
                        tamePromptText.text = $"[T] Siluin at Hulihin: {sp.displayName} (Antas {_nearestSpot.Level})";
                    }
                }

                bool clickTame = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked;
                if (kb.tKey.wasPressedThisFrame || (hasStick && clickTame))
                {
                    if (!hasStick)
                    {
                        if (posporoManager != null) posporoManager.ShowToast("Isuot muna ang Lambat na Panghuli mula sa Bag [B]!");
                    }
                    else if (!strongEnough)
                    {
                        if (posporoManager != null) posporoManager.ShowToast($"Mahina ang Lambat A{stickTier}! Palakasin sa A{sp.requiredStickTier} sa Tindahan ng Gagamba!");
                    }
                    else
                    {
                        BeginCatch(_nearestSpot);
                    }
                }
            }
            else if (tamePromptPanel != null && tamePromptPanel.activeSelf)
            {
                tamePromptPanel.SetActive(false);
            }
        }

        private void UpdateNearestSpot()
        {
            _nearestSpot = null;
            if (_spots == null || playerTransform == null) return;

            float bestDist = float.MaxValue;
            for (int i = 0; i < _spots.Length; i++)
            {
                WildSpiderSpot spot = _spots[i];
                if (spot == null || !spot.IsActive) continue;
                float d = Vector3.Distance(playerTransform.position, spot.transform.position);
                if (d <= spot.InteractRange && d < bestDist)
                {
                    bestDist = d;
                    _nearestSpot = spot;
                }
            }
        }

        private void BeginCatch(WildSpiderSpot spot)
        {
            if (spot == null || !spot.IsActive || _isCatching) return;

            if (posporoManager != null && !posporoManager.CanAddSpider())
            {
                posporoManager.ShowToast($"Puno na ang Kahon ng Posporo ({posporoManager.RosterCount}/{posporoManager.BoxCapacity})!");
                return;
            }

            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) mapCtrl.CloseMap();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();
            if (backpackManager != null && backpackManager.IsOpen) backpackManager.CloseBackpack();
            if (posporoManager != null && posporoManager.IsOpen) posporoManager.ClosePosporo();

            _activeSpot = spot;
            _isCatching = true;
            _isFinishingCapture = false;
            _pendingCaughtSpot = null;
            _ringScale = 2.08f;
            _sweetPulseTimer = 0f;
            _damageFlashAlpha = 0f;
            _camShakeTimer = 0f;
            _hitStopTimer = 0f;
            _comboCount = 0;
            _isTelegraphing = false;
            _telegraphTimer = 0f;
            _popupTimer = 0f;
            if (_tamePopupText != null) _tamePopupText.gameObject.SetActive(false);

            int stickTier = posporoManager != null ? posporoManager.StickTier : 1;
            float speedMult = Mathf.Max(0.62f, 1f - (stickTier - 1) * 0.08f);
            _shrinkSpeed = (1.25f + spot.Level * 0.22f) * speedMult;

            _maxResistance = 75f + spot.Level * 25f;
            _resistance = _maxResistance;
            _displayedResistance = _maxResistance;
            _displayedPlayerHp = gameplayHud != null ? gameplayHud.CurrentHealth : 100f;
            _spiderFightTimer = 2.4f;

            _activeSpot.SetBeingTamed(true, playerTransform);

            // Cache base rig position and begin smooth camera glide toward the spider
            if (playerController != null)
            {
                playerController.ResetTameFocus();
                if (playerController.CameraRig != null)
                {
                    _camBaseLocalPos = playerController.CameraRig.localPosition;
                    _hasCamBase = true;
                }
            }
            else if (playerTransform != null)
            {
                Vector3 toSpider = _activeSpot.transform.position - playerTransform.position;
                toSpider.y = 0f;
                if (toSpider.sqrMagnitude > 0.01f)
                {
                    playerTransform.rotation = Quaternion.LookRotation(toSpider.normalized, Vector3.up);
                }
            }

            FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
            if (vm != null) vm.SetTaming(true);

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(spot.SpeciesId);
            if (catchTitleText != null)
            {
                catchTitleText.textWrappingMode = TextWrappingModes.NoWrap;
                catchTitleText.enableAutoSizing = true;
                catchTitleText.fontSizeMin = 13f;
                catchTitleText.fontSizeMax = 18f;
                catchTitleText.text = $"{sp.displayName} (Antas {spot.Level}) [{sp.rarity}] • Lambat A{stickTier}";
            }
            SetStatus("Pindutin o [SPACE] upang siluin ng Lambat kapag tumapat sa berde!");
            RefreshResistanceBar();
            RefreshMiniPlayerHp();
            if (sweetRingImage != null)
            {
                sweetRingImage.gameObject.SetActive(true);
                sweetRingImage.color = Color.white;
                sweetRingImage.rectTransform.localScale = Vector3.one;
            }
            if (shrinkingRingRect != null)
            {
                shrinkingRingRect.gameObject.SetActive(true);
                shrinkingRingRect.localScale = Vector3.one * _ringScale;
            }
            UpdateShrinkingRingVisuals();
            if (damageFlashOverlay != null) damageFlashOverlay.color = new Color(0.85f, 0.08f, 0.12f, 0f);

            if (gameplayHud != null) gameplayHud.SetVisible(false);
            if (spiderIndicatorPanel != null) spiderIndicatorPanel.SetActive(false);
            if (tamePromptPanel != null) tamePromptPanel.SetActive(false);
            if (catchModal != null)
            {
                catchModal.SetActive(true);
                Transform hdr = catchModal.transform.Find("TameHeader");
                if (hdr != null) UiPanelAnimator.PlaySlideDown(hdr.gameObject, 0.24f, 28f);
                Transform pill = catchModal.transform.Find("TameHintPill");
                if (pill != null) UiPanelAnimator.PlayOpen(pill.gameObject, 0.24f, -20f);
            }

            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void AttemptPinch()
        {
            if (!_isCatching || _isFinishingCapture || _activeSpot == null) return;

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(_activeSpot.SpeciesId);
            int stickTier = posporoManager != null ? posporoManager.StickTier : 1;
            float stickTolBonus = 1f + (stickTier - 1) * 0.14f;
            float stickPower = 1f + (stickTier - 1) * 0.35f;

            float tolerance = 0.28f * (sp.catchWindow / 0.18f) * stickTolBonus;
            float diff = Mathf.Abs(_ringScale - 1.0f);
            bool hit = diff <= tolerance;
            bool critical = diff <= tolerance * 0.45f;
            bool counterParry = hit && _isTelegraphing;

            FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
            if (vm != null) vm.TriggerNetScoop(hit, critical, counterParry);

            if (hit)
            {
                _comboCount++;
                float comboBonus = 1f + Mathf.Min(3, _comboCount - 1) * 0.12f;
                float parryBonus = counterParry ? 1.35f : 1f;
                float dmg = (critical ? 44f : 28f) * stickPower * comboBonus * parryBonus;

                _resistance = Mathf.Max(0f, _resistance - dmg);
                if (counterParry)
                {
                    _isTelegraphing = false;
                    _telegraphTimer = 0f;
                    _spiderFightTimer = Mathf.Max(1.65f, 2.55f - _activeSpot.Level * 0.12f);
                    _activeSpot.SetTelegraphingAttack(false, 0f);
                }

                _activeSpot.SetResistanceRatio(_maxResistance > 0f ? _resistance / _maxResistance : 0f);
                _activeSpot.PlayPinchRecoil(critical, counterParry);
                GameAudioManager.Instance?.PlayPinch(critical || counterParry);
                if (playerController != null)
                {
                    playerController.NudgeCameraPunch(counterParry ? -5.0f : (critical ? -3.4f : -2.0f), counterParry ? -2.2f : -1.1f);
                }

                _hitStopTimer = (critical || counterParry) ? 0.065f : 0.035f;
                _sweetPulseTimer = 0.24f;
                _sweetFlashColor = counterParry
                    ? new Color(0.28f, 0.92f, 1.0f, 1f)
                    : (critical ? new Color(1f, 0.90f, 0.30f, 1f) : new Color(0.45f, 1f, 0.65f, 1f));

                string streakTag = _comboCount >= 2 ? $" x{_comboCount}" : string.Empty;
                if (counterParry)
                {
                    SetStatus($"KONTRANG SILO! Nasangga ang atake (-{Mathf.RoundToInt(dmg)} Lakas)!");
                    ShowPopup($"KONTRANG SILO!{streakTag}", new Color(0.32f, 0.94f, 1.0f, 1f));
                }
                else if (critical)
                {
                    SetStatus($"SAKTONG SILO!{streakTag} -{Mathf.RoundToInt(dmg)} Lakas!");
                    ShowPopup($"SAKTONG SILO!{streakTag}", new Color(1f, 0.88f, 0.24f, 1f));
                }
                else
                {
                    SetStatus($"SWAK SA LAMBAT!{streakTag} -{Mathf.RoundToInt(dmg)} Lakas!");
                    ShowPopup($"SWAK!{streakTag}", new Color(0.34f, 0.96f, 0.62f, 1f));
                }

                _ringScale = 2.08f;

                if (_resistance <= 0f)
                {
                    BeginCaptureFinale(vm);
                }
            }
            else
            {
                _comboCount = 0;
                if (_isTelegraphing)
                {
                    _isTelegraphing = false;
                    _telegraphTimer = 0f;
                    _activeSpot.SetTelegraphingAttack(false, 0f);
                }
                ShowPopup("MINTIS!", new Color(1f, 0.36f, 0.40f, 1f));
                SpiderCounterAttack(true);
                _ringScale = 2.08f;
            }
        }

        private void BeginCaptureFinale(FirstPersonViewModel vm)
        {
            if (_isFinishingCapture || _activeSpot == null) return;

            _isFinishingCapture = true;
            _captureFinishTimer = 0.54f;
            _pendingCaughtSpot = _activeSpot;
            _pendingCaughtSpecies = _activeSpot.SpeciesId;
            _pendingCaughtLevel = _activeSpot.Level;

            Vector3 capturePos = vm != null
                ? vm.CaptureNetWorldPosition
                : (playerTransform != null ? playerTransform.position + playerTransform.forward * 0.7f + Vector3.up * 1.3f : _activeSpot.SpiderWorldPosition);

            if (vm != null) vm.TriggerCaptureFinale();
            if (playerController != null) playerController.NudgeCameraPunch(-6.0f, -1.6f);
            _pendingCaughtSpot.BeginCaptureSequence(capturePos);

            SetStatus("NASILO NA! Pinapasok sa Kahon ng Posporo...");
            ShowPopup("NAHULI!", new Color(0.38f, 1f, 0.68f, 1f));
            if (sweetRingImage != null) sweetRingImage.gameObject.SetActive(false);
            if (shrinkingRingRect != null) shrinkingRingRect.gameObject.SetActive(false);
        }

        private void CompleteCapturedSpider()
        {
            WildSpiderSpot caughtSpot = _pendingCaughtSpot;
            SpiderSpeciesId caughtSpecies = _pendingCaughtSpecies;
            int caughtLevel = _pendingCaughtLevel;
            _isFinishingCapture = false;
            _pendingCaughtSpot = null;

            if (caughtSpot != null)
            {
                caughtSpot.MarkTamed();
            }
            CloseCatch();

            GameAudioManager.Instance?.PlayTameSuccess();
            if (posporoManager != null)
            {
                SpiderInstance tamed = GagambaCatalog.CreateInstance(caughtSpecies, caughtLevel);
                posporoManager.AddSpider(tamed);
                int xpGain = 25 + caughtLevel * 10;
                int prevLevel = posporoManager.PlayerLevel;
                posporoManager.RecordSpiderCaught();
                posporoManager.AwardPlayerXp(xpGain);
                if (posporoManager.PlayerLevel > prevLevel)
                {
                    posporoManager.ShowToast($"NAHULI: {tamed.displayName} (A{tamed.level})! +{xpGain} XP • ANTAS {posporoManager.PlayerLevel}!");
                }
                else
                {
                    posporoManager.ShowToast($"NAHULI: {tamed.displayName} (Antas {tamed.level})! +{xpGain} XP");
                }
            }
        }

        private void SpiderCounterAttack(bool fromMiss)
        {
            if (_activeSpot == null) return;
            _comboCount = 0;
            int stickTier = posporoManager != null ? posporoManager.StickTier : 1;
            int rawDmg = (fromMiss ? 7 : 5) + _activeSpot.Level * 2;
            int dmg = Mathf.Max(2, rawDmg - (stickTier - 1) * 2);

            _resistance = Mathf.Min(_maxResistance, _resistance + (fromMiss ? 12f : 6f));
            _activeSpot.SetResistanceRatio(_maxResistance > 0f ? _resistance / _maxResistance : 1f);
            if (playerTransform != null) _activeSpot.PlayCounterAttack(playerTransform.position);
            FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
            if (vm != null) vm.TriggerBiteFlinch();
            if (playerController != null) playerController.NudgeCameraPunch(4.5f, 3.0f);
            GameAudioManager.Instance?.PlaySpiderBite();

            _damageFlashAlpha = 0.42f;
            _camShakeTimer = 0.18f;
            _sweetPulseTimer = 0.22f;
            _sweetFlashColor = new Color(1f, 0.32f, 0.36f, 1f);
            if (!fromMiss)
            {
                ShowPopup($"KINAGAT! -{dmg}", new Color(1f, 0.30f, 0.36f, 1f));
            }

            if (gameplayHud != null)
            {
                gameplayHud.TakeDamage(dmg);
                RefreshMiniPlayerHp();
                if (gameplayHud.CurrentHealth <= 0f)
                {
                    gameplayHud.Heal(15f);
                    if (posporoManager != null) posporoManager.ShowToast("Kinagat ka ng gagamba! Uminom ng Gamot sa Buhay [B]!");
                    CloseCatch();
                    return;
                }
            }

            SetStatus(fromMiss
                ? $"MINTIS! Kinagat ka (-{dmg} Buhay) at lumaban ang gagamba!"
                : $"Sumugod at KUMAGAT ang gagamba (-{dmg} Buhay)!");
            RefreshResistanceBar();
        }

        private void EnsurePopupLabel()
        {
            if (_tamePopupText != null || catchModal == null) return;
            Transform existing = catchModal.transform.Find("TamePopupText");
            if (existing != null)
            {
                _tamePopupText = existing.GetComponent<TextMeshProUGUI>();
                if (_tamePopupText != null)
                {
                    _popupBasePos = _tamePopupText.rectTransform.anchoredPosition;
                    _tamePopupText.gameObject.SetActive(false);
                    return;
                }
            }

            GameObject go = new GameObject("TamePopupText");
            go.transform.SetParent(catchModal.transform, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = _popupBasePos;
            rt.sizeDelta = new Vector2(460f, 44f);

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 26f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.raycastTarget = false;
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            sh.effectDistance = new Vector2(2f, -2f);
            _tamePopupText = tmp;
            go.SetActive(false);
        }

        private void ShowPopup(string text, Color color)
        {
            EnsurePopupLabel();
            if (_tamePopupText == null) return;
            _tamePopupText.gameObject.SetActive(true);
            _tamePopupText.text = text;
            _tamePopupText.color = color;
            _tamePopupText.rectTransform.anchoredPosition = _popupBasePos;
            _tamePopupText.rectTransform.localScale = Vector3.one * 1.28f;
            _popupTimer = _popupDuration;
        }

        private void UpdateShrinkingRingVisuals()
        {
            if (_shrinkingRingImage == null) return;

            float alpha = Mathf.Clamp01((2.08f - _ringScale) / 0.22f) * Mathf.Clamp01((_ringScale - 0.44f) / 0.14f);
            Color targetColor;
            if (_isTelegraphing)
            {
                float flash = 0.5f + 0.5f * Mathf.Sin(Time.time * 22f);
                targetColor = Color.Lerp(new Color(1f, 0.28f, 0.30f, 1f), new Color(1f, 0.78f, 0.24f, 1f), flash);
            }
            else
            {
                float diff = Mathf.Abs(_ringScale - 1.0f);
                SpiderSpeciesData sp = _activeSpot != null ? GagambaCatalog.GetSpecies(_activeSpot.SpeciesId) : default;
                int stickTier = posporoManager != null ? posporoManager.StickTier : 1;
                float stickTolBonus = 1f + (stickTier - 1) * 0.14f;
                float tol = _activeSpot != null ? 0.28f * (sp.catchWindow / 0.18f) * stickTolBonus : 0.28f;

                if (diff <= tol * 0.45f) targetColor = new Color(1f, 0.88f, 0.24f, 1f);
                else if (diff <= tol) targetColor = new Color(0.28f, 0.96f, 0.58f, 1f);
                else targetColor = new Color(0.68f, 0.90f, 1f, 1f);
            }

            targetColor.a = alpha;
            _shrinkingRingImage.color = targetColor;
        }

        private void UpdateTameFeedbackFx(float dt)
        {
            if (_tamePopupText != null && _popupTimer > 0f)
            {
                _popupTimer = Mathf.Max(0f, _popupTimer - dt);
                float u = 1f - (_popupTimer / Mathf.Max(0.01f, _popupDuration));
                _tamePopupText.rectTransform.anchoredPosition = _popupBasePos + new Vector2(0f, Mathf.Lerp(0f, 34f, 1f - Mathf.Pow(1f - u, 2f)));
                float popScale = u < 0.22f ? Mathf.Lerp(1.32f, 1.0f, u / 0.22f) : 1.0f;
                _tamePopupText.rectTransform.localScale = Vector3.one * popScale;
                Color c = _tamePopupText.color;
                c.a = u < 0.65f ? 1f : Mathf.Clamp01(1f - ((u - 0.65f) / 0.35f));
                _tamePopupText.color = c;
                if (_popupTimer <= 0f) _tamePopupText.gameObject.SetActive(false);
            }
            if (sweetRingImage != null)
            {
                if (_sweetPulseTimer > 0f)
                {
                    _sweetPulseTimer = Mathf.Max(0f, _sweetPulseTimer - dt);
                    float u = _sweetPulseTimer / 0.22f;
                    sweetRingImage.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 1.26f, u);
                    sweetRingImage.color = Color.Lerp(Color.white, _sweetFlashColor, u);
                }
                else
                {
                    sweetRingImage.rectTransform.localScale = Vector3.one;
                    sweetRingImage.color = Color.white;
                }
            }

            if (damageFlashOverlay != null)
            {
                _damageFlashAlpha = Mathf.Max(0f, _damageFlashAlpha - dt * 1.4f);
                damageFlashOverlay.color = new Color(0.85f, 0.08f, 0.12f, _damageFlashAlpha);
            }

            if (playerController != null && playerController.CameraRig != null && _hasCamBase)
            {
                if (_camShakeTimer > 0f)
                {
                    _camShakeTimer = Mathf.Max(0f, _camShakeTimer - dt);
                    Vector2 j = Random.insideUnitCircle * (0.045f * (_camShakeTimer / 0.16f));
                    playerController.CameraRig.localPosition = _camBaseLocalPos + new Vector3(j.x, j.y, 0f);
                }
                else
                {
                    playerController.CameraRig.localPosition = _camBaseLocalPos;
                }
            }
        }

        private void RefreshMiniPlayerHp()
        {
            if (gameplayHud == null) return;
            float cur = gameplayHud.CurrentHealth;
            float max = Mathf.Max(1f, gameplayHud.MaxHealth);
            float disp = _isCatching ? _displayedPlayerHp : cur;
            if (playerMiniHpFill != null)
            {
                RectTransform rt = playerMiniHpFill.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = new Vector2(Mathf.Clamp01(disp / max), 1f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            if (playerMiniHpText != null)
            {
                playerMiniHpText.text = $"BUHAY MO: {Mathf.CeilToInt(cur)} / {Mathf.CeilToInt(max)}";
            }
        }

        private bool IsMainMenuActive()
        {
            Transform menuPanel = transform.Find("MenuPanel");
            return menuPanel != null && menuPanel.gameObject.activeSelf;
        }

        private static string GetSimpleDirectionWord(float signedAngle)
        {
            float abs = Mathf.Abs(signedAngle);
            if (abs <= 22f) return "Ahead";
            if (abs >= 155f) return "Behind";
            return signedAngle > 0f ? "Right" : "Left";
        }

        private void UpdateSpiderIndicator()
        {
            if (playerTransform == null) return;

            Vector3 flatForward = new Vector3(playerTransform.forward.x, 0f, playerTransform.forward.z);
            if (flatForward.sqrMagnitude < 0.0001f) flatForward = Vector3.forward;
            flatForward.Normalize();

            Image arrowImg = spiderArrowRect != null ? spiderArrowRect.GetComponent<Image>() : null;

            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.HasWaypoint)
            {
                Vector3 wp = mapCtrl.WaypointWorldPos;
                Vector3 flatPlayer = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
                Vector3 flatWp = new Vector3(wp.x, 0f, wp.z);
                float wpDist = Vector3.Distance(flatPlayer, flatWp);
                Vector3 wpDelta = flatWp - flatPlayer;
                float wpAngle = wpDelta.sqrMagnitude > 0.0001f
                    ? Vector3.SignedAngle(flatForward, wpDelta.normalized, Vector3.up)
                    : 0f;

                if (spiderIndicatorText != null)
                {
                    spiderIndicatorText.text = $"Waypoint  •  {Mathf.RoundToInt(wpDist)}m  •  <color=#7DD3FC>{GetSimpleDirectionWord(wpAngle)}</color>";
                }
                if (spiderArrowRect != null)
                {
                    spiderArrowRect.localRotation = Quaternion.Euler(0f, 0f, -wpAngle);
                }
                if (arrowImg != null)
                {
                    arrowImg.color = new Color(0.28f, 0.88f, 1f, 1f);
                }
                return;
            }

            if (_spots == null) return;

            WildSpiderSpot closest = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < _spots.Length; i++)
            {
                WildSpiderSpot s = _spots[i];
                if (s == null || !s.IsActive) continue;
                float d = Vector3.Distance(playerTransform.position, s.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    closest = s;
                }
            }

            if (closest == null)
            {
                if (spiderIndicatorText != null) spiderIndicatorText.text = "No spider nearby";
                if (arrowImg != null) arrowImg.color = new Color(1f, 1f, 1f, 0.35f);
                return;
            }

            Vector3 toTarget = closest.transform.position - playerTransform.position;
            toTarget.y = 0f;
            float signedAngle = toTarget.sqrMagnitude > 0.0001f
                ? Vector3.SignedAngle(flatForward, toTarget.normalized, Vector3.up)
                : 0f;
            bool isAhead = Mathf.Abs(signedAngle) <= 22f;
            string dirColor = isAhead ? "#6EE7B7" : "#FFD166";

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(closest.SpeciesId);
            if (spiderIndicatorText != null)
            {
                spiderIndicatorText.text = $"{sp.displayName}  •  {Mathf.RoundToInt(bestDist)}m  •  <color={dirColor}>{GetSimpleDirectionWord(signedAngle)}</color>";
            }

            if (spiderArrowRect != null)
            {
                spiderArrowRect.localRotation = Quaternion.Euler(0f, 0f, -signedAngle);
            }
            if (arrowImg != null)
            {
                arrowImg.color = isAhead ? new Color(0.43f, 0.91f, 0.72f, 1f) : new Color(1f, 0.82f, 0.40f, 1f);
            }
        }

        private void RefreshResistanceBar()
        {
            float ratio = _maxResistance > 0f ? Mathf.Clamp01(_resistance / _maxResistance) : 0f;
            float dispRatio = _maxResistance > 0f ? Mathf.Clamp01(_displayedResistance / _maxResistance) : 0f;
            if (resistanceFillImage != null)
            {
                RectTransform rt = resistanceFillImage.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = new Vector2(dispRatio, 1f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            if (resistancePercentText != null)
            {
                resistancePercentText.text = $"LAKAS NG GAGAMBA: {Mathf.RoundToInt(ratio * 100f)}%";
            }
        }

        private void SetStatus(string msg)
        {
            if (tameStatusText != null) tameStatusText.text = msg;
        }

        private void CancelCatch()
        {
            if (_isFinishingCapture) return;
            CloseCatch();
        }

        private void CloseCatch()
        {
            if (_activeSpot != null) _activeSpot.SetBeingTamed(false);
            FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
            if (vm != null) vm.SetTaming(false);

            if (playerController != null)
            {
                playerController.ResetTameFocus();
                if (playerController.CameraRig != null && _hasCamBase)
                {
                    playerController.CameraRig.localPosition = _camBaseLocalPos;
                }
            }
            if (damageFlashOverlay != null) damageFlashOverlay.color = new Color(0.85f, 0.08f, 0.12f, 0f);
            if (_tamePopupText != null) _tamePopupText.gameObject.SetActive(false);
            if (sweetRingImage != null) sweetRingImage.gameObject.SetActive(true);
            if (shrinkingRingRect != null) shrinkingRingRect.gameObject.SetActive(true);

            _isCatching = false;
            _isFinishingCapture = false;
            _isTelegraphing = false;
            _pendingCaughtSpot = null;
            _activeSpot = null;
            if (catchModal != null) catchModal.SetActive(false);
            if (gameplayHud != null && !IsMainMenuActive()) gameplayHud.SetVisible(true);
            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (playerController != null && !IsMainMenuActive() && !otherOpen && Time.timeScale > 0f)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
