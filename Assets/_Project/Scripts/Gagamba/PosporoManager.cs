using System.Collections.Generic;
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
    public class PosporoManager : MonoBehaviour
    {
        [Header("Player & UI")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private BackpackManager backpackManager;
        [SerializeField] private GameObject posporoHudBar;
        [SerializeField] private TextMeshProUGUI hudActiveText;
        [SerializeField] private TextMeshProUGUI hudBaryaText;
        [SerializeField] private GameObject posporoModal;
        [SerializeField] private TextMeshProUGUI modalBaryaText;
        [SerializeField] private TextMeshProUGUI toastText;

        [Header("Navigation Buttons")]
        [SerializeField] private Button closeButton;

        [Header("Roster Slots (8)")]
        [SerializeField] private GameObject[] slotCards;
        [SerializeField] private Image[] slotIcons;
        [SerializeField] private TextMeshProUGUI[] slotTitleTexts;
        [SerializeField] private TextMeshProUGUI[] slotStatsTexts;
        [SerializeField] private TextMeshProUGUI[] slotInfoTexts;
        [SerializeField] private Button[] slotEquipButtons;
        [SerializeField] private TextMeshProUGUI[] slotEquipTexts;
        [SerializeField] private Button[] slotReleaseButtons;

        private readonly List<SpiderInstance> _roster = new List<SpiderInstance>();
        private int _activeIndex;
        private int _barya = 25;
        private int _stickTier = 1;
        private int _boxCapacity = 6;
        private int _playerLevel = 1;
        private int _playerXp = 0;
        private bool _isOpen;
        private float _toastTimer;
        private int _spidersCaught;
        private int _duelWins;

        public int Barya => _barya;
        public int StickTier => _stickTier;
        public int TingtingTier => _stickTier;
        public int BoxCapacity => _boxCapacity;
        public int RosterCount => _roster.Count;
        public int PlayerLevel => _playerLevel;
        public int PlayerXp => _playerXp;
        public int SpidersCaught => _spidersCaught;
        public int DuelWins => _duelWins;
        public int BestSpiderLevel
        {
            get
            {
                int best = 1;
                for (int i = 0; i < _roster.Count; i++)
                {
                    if (_roster[i] != null && _roster[i].level > best) best = _roster[i].level;
                }
                return best;
            }
        }
        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_roster.Count == 0)
            {
                _roster.Add(GagambaCatalog.CreateInstance(SpiderSpeciesId.Bahay, 1));
            }
        }

        private void Start()
        {
            BindButtons();
            if (slotCards != null)
            {
                for (int i = 0; i < slotCards.Length; i++)
                {
                    if (slotCards[i] != null)
                    {
                        UiCardJuice.Attach(slotCards[i], 1.032f, true);
                        if (slotCards[i].GetComponent<PosporoCardAnimator>() == null)
                        {
                            slotCards[i].AddComponent<PosporoCardAnimator>();
                        }
                        Transform oldRen = slotCards[i].transform.Find("RenameBtn");
                        if (oldRen != null) oldRen.gameObject.SetActive(false);
                    }
                }
            }
            if (posporoModal != null) posporoModal.SetActive(false);
            SetToastVisible(false);
            RefreshUI();
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.deltaTime;
                if (_toastTimer <= 0f)
                {
                    SetToastVisible(false);
                }
                else
                {
                    UpdateToastPosition();
                }
            }

            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            bool busy = (catchUi != null && catchUi.IsCatching)
                || (duelMgr != null && duelMgr.IsInDuel)
                || (mapCtrl != null && mapCtrl.IsOpen)
                || (shopMgr != null && shopMgr.IsOpen)
                || (lbMgr != null && lbMgr.IsOpen);

            bool gameplayActive = playerController != null && Time.timeScale > 0f && !IsMainMenuActive() && !busy;
            if (posporoHudBar != null)
            {
                posporoHudBar.SetActive(false);
            }

            if (!gameplayActive)
            {
                if (_isOpen) ClosePosporo();
                return;
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.pKey.wasPressedThisFrame)
            {
                if (_isOpen) ClosePosporo();
                else OpenPosporo();
                return;
            }

            if (_isOpen && kb.escapeKey.wasPressedThisFrame)
            {
                ClosePosporo();
            }
        }

        private bool IsMainMenuActive()
        {
            Transform menuPanel = transform.Find("MenuPanel");
            return menuPanel != null && menuPanel.gameObject.activeSelf;
        }

        private void BindButtons()
        {
            if (closeButton != null) closeButton.onClick.AddListener(ClosePosporo);

            if (slotEquipButtons != null)
            {
                for (int i = 0; i < slotEquipButtons.Length; i++)
                {
                    int idx = i;
                    if (slotEquipButtons[i] != null) slotEquipButtons[i].onClick.AddListener(() => SetActiveSpider(idx));
                    if (slotReleaseButtons != null && i < slotReleaseButtons.Length && slotReleaseButtons[i] != null)
                    {
                        slotReleaseButtons[i].onClick.AddListener(() => ReleaseSpider(idx));
                    }
                }
            }
        }

        public SpiderInstance GetActiveSpider()
        {
            if (_roster.Count == 0)
            {
                _roster.Add(GagambaCatalog.CreateInstance(SpiderSpeciesId.Bahay, 1));
            }
            _activeIndex = Mathf.Clamp(_activeIndex, 0, _roster.Count - 1);
            return _roster[_activeIndex];
        }

        public bool CanAddSpider() => _roster.Count < _boxCapacity;

        private void NotifyLeaderboardUpdated()
        {
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null) lbMgr.NotifyStatsChanged();
        }

        public void RecordSpiderCaught()
        {
            _spidersCaught++;
            NotifyLeaderboardUpdated();
        }

        public void RecordDuelWin()
        {
            _duelWins++;
            NotifyLeaderboardUpdated();
        }

        public bool AddSpider(SpiderInstance spider)
        {
            if (spider == null || !CanAddSpider()) return false;
            _roster.Add(spider);
            RefreshUI();
            NotifyLeaderboardUpdated();
            return true;
        }

        public void AddBarya(int amount)
        {
            _barya = Mathf.Max(0, _barya + amount);
            RefreshUI();
            NotifyLeaderboardUpdated();
        }

        public void AwardPlayerXp(int xpGain)
        {
            _playerXp += xpGain;
            while (_playerXp >= 100)
            {
                _playerXp -= 100;
                _playerLevel += 1;
                GameplayHudController hud = GetComponent<GameplayHudController>();
                if (hud != null) hud.IncreaseMaxHealth(15f);
                GameAudioManager.Instance?.PlayLevelUp();
                ShowToast($"TUMAAS ANG ANTAS! Antas {_playerLevel} (+15 Dagdag Buhay)!");
            }
            RefreshUI();
            NotifyLeaderboardUpdated();
        }

        public void AwardActiveSpiderXp(int xpGain)
        {
            SpiderInstance sp = GetActiveSpider();
            sp.xp += xpGain;
            while (sp.xp >= 100)
            {
                sp.xp -= 100;
                sp.level += 1;
                sp.maxHp = Mathf.RoundToInt(sp.maxHp * 1.14f);
                sp.hp = sp.maxHp;
                sp.atk = Mathf.RoundToInt(sp.atk * 1.14f);
                sp.maxGrip = Mathf.RoundToInt(sp.maxGrip * 1.12f);
                sp.grip = sp.maxGrip;
                ShowToast($"Tumaas sa Antas {sp.level} si {sp.displayName}!");
            }
            RefreshUI();
        }

        public void HideToastImmediate()
        {
            _toastTimer = 0f;
            SetToastVisible(false);
        }

        public void ShowToast(string message)
        {
            if (!MainMenuController.IsGameStarted || toastText == null) return;
            toastText.text = message;
            SetToastVisible(true);
            _toastTimer = 2.4f;
        }

        private void UpdateToastPosition()
        {
            if (toastText == null || toastText.transform.parent == null || toastText.transform.parent.name != "GagambaToastPanel") return;
            RectTransform toastRect = toastText.transform.parent.GetComponent<RectTransform>();
            if (toastRect == null) return;

            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            float targetY = -92f;
            if (catchUi != null && catchUi.IsCatching)
            {
                targetY = -164f;
            }
            else if (duelMgr != null && duelMgr.IsInDuel)
            {
                targetY = -152f;
            }
            toastRect.anchoredPosition = new Vector2(0f, targetY);
        }

        private void SetToastVisible(bool visible)
        {
            if (toastText == null) return;
            if (toastText.transform.parent != null && toastText.transform.parent.name == "GagambaToastPanel")
            {
                GameObject panel = toastText.transform.parent.gameObject;
                panel.SetActive(visible);
                if (visible)
                {
                    UpdateToastPosition();
                    toastText.transform.parent.SetAsLastSibling();
                    UiPanelAnimator.PlayOpen(panel, 0.14f);
                }
            }
            else
            {
                toastText.gameObject.SetActive(visible);
            }
        }

        public void OpenPosporo()
        {
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) mapCtrl.CloseMap();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();
            if (backpackManager != null && backpackManager.IsOpen) backpackManager.CloseBackpack();
            _isOpen = true;
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (posporoModal != null)
            {
                posporoModal.SetActive(true);
                UiPanelAnimator.PlayOpen(posporoModal, 0.24f, -26f);
                UiPanelAnimator.PlayStaggered(slotCards, 0.05f, 0.045f, 0.28f, -30f);
                ScrollRect sr = posporoModal.GetComponentInChildren<ScrollRect>(true);
                if (sr != null) sr.verticalNormalizedPosition = 1f;
            }
            RefreshUI();
            if (slotCards != null)
            {
                for (int i = 0; i < slotCards.Length; i++)
                {
                    if (slotCards[i] == null) continue;
                    PosporoCardAnimator anim = slotCards[i].GetComponent<PosporoCardAnimator>();
                    if (anim != null) anim.PlayRevealAnimation(0.08f + i * 0.055f);
                }
            }
        }

        public void ClosePosporo()
        {
            _isOpen = false;
            if (posporoModal != null) posporoModal.SetActive(false);
            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (playerController != null && !IsMainMenuActive() && !otherOpen && Time.timeScale > 0f)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void UseHamogHeal()
        {
            for (int i = 0; i < _roster.Count; i++)
            {
                _roster[i].hp = _roster[i].maxHp;
                _roster[i].grip = _roster[i].maxGrip;
            }
            ShowToast("Pinagaling ng Hamog ang lahat ng gagamba sa 100%!");
            GameAudioManager.Instance?.PlayTameSuccess();
            RefreshUI();
        }

        public void UpgradeStick()
        {
            int cost = _stickTier * 25;
            if (_barya < cost)
            {
                ShowToast($"Kailangan ng {cost} Barya para palakasin ang Lambat!");
                return;
            }
            _barya -= cost;
            _stickTier += 1;
            FirstPersonViewModel vm = playerController != null
                ? playerController.GetComponentInChildren<FirstPersonViewModel>(true)
                : Object.FindAnyObjectByType<FirstPersonViewModel>();
            if (vm != null) vm.ApplyStickTierVisuals(_stickTier, true);
            ShowToast($"Pinalakas ang Lambat sa Antas {_stickTier}! Mas madaling manghuli at lumaban!");
            GameAudioManager.Instance?.PlayLevelUp();
            RefreshUI();
            NotifyLeaderboardUpdated();
        }

        public void ExpandBox()
        {
            if (_boxCapacity >= 8)
            {
                ShowToast("Pinakamalaki na ang Kahon ng Posporo (8/8)!");
                return;
            }
            if (_barya < 35)
            {
                ShowToast("Kailangan ng 35 Barya para palakihin ang Posporo!");
                return;
            }
            _barya -= 35;
            _boxCapacity = 8;
            ShowToast("Pinalaki ang Kahon ng Posporo sa 8 lagayan!");
            RefreshUI();
        }

        public void FeedPulot()
        {
            if (_barya < 20)
            {
                ShowToast("Kailangan ng 20 Barya para sa Matamis na Pulot!");
                return;
            }
            _barya -= 20;
            SpiderInstance sp = GetActiveSpider();
            sp.hp = sp.maxHp;
            sp.grip = sp.maxGrip;
            AwardActiveSpiderXp(55);
            ShowToast($"Pinakain ng Pulot si {sp.displayName}! +55 XP at Buhay!");
            RefreshUI();
        }

        private void SetActiveSpider(int index)
        {
            if (index >= _boxCapacity)
            {
                ShowToast("Pumunta sa Tindahan ng Gagamba upang palakihin ang Kahon (35 Barya)!");
                return;
            }
            if (index < 0 || index >= _roster.Count) return;
            _activeIndex = index;
            RefreshUI();
            if (slotCards != null && index < slotCards.Length && slotCards[index] != null)
            {
                PosporoCardAnimator anim = slotCards[index].GetComponent<PosporoCardAnimator>();
                if (anim != null) anim.TriggerEquipBurst();
            }
        }

        private void ReleaseSpider(int index)
        {
            if (_roster.Count <= 1)
            {
                ShowToast("Hindi puwedeng pakawalan ang huling gagamba!");
                return;
            }
            if (index < 0 || index >= _roster.Count) return;
            _roster.RemoveAt(index);
            if (_activeIndex >= _roster.Count) _activeIndex = 0;
            ShowToast("Pinakawalan ang gagamba pabalik sa kalikasan.");
            RefreshUI();
        }

        public void RefreshUI()
        {
            if (backpackManager != null) backpackManager.RefreshUI();
            SpiderInstance active = GetActiveSpider();
            if (hudActiveText != null)
            {
                hudActiveText.text = $"[P] Posporo ({_roster.Count}/{_boxCapacity}) • {active.displayName} Antas {active.level}";
            }
            if (hudBaryaText != null)
            {
                hudBaryaText.text = $"Barya: {_barya}  •  Lambat A{_stickTier}  •  Buhay {active.hp}/{active.maxHp}";
            }

            if (modalBaryaText != null)
            {
                modalBaryaText.text = $"Barya: {_barya}  •  Posporo: {_roster.Count}/{_boxCapacity}  •  Lambat Antas {_stickTier}";
            }

            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null) shopMgr.RefreshUI();

            if (slotCards == null) return;
            for (int i = 0; i < slotCards.Length; i++)
            {
                if (slotCards[i] == null) continue;
                slotCards[i].SetActive(true);
                bool unlocked = i < _boxCapacity;
                bool has = unlocked && i < _roster.Count;

                Transform cardTr = slotCards[i].transform;
                Image bg = slotCards[i].GetComponent<Image>();
                Outline cardOutline = slotCards[i].GetComponent<Outline>();

                Transform topAccTr = cardTr.Find("TopAccentBar");
                Image topAccentImg = topAccTr != null ? topAccTr.GetComponent<Image>() : null;
                Transform hdrTr = cardTr.Find("HeaderStrip");
                Image headerImg = hdrTr != null ? hdrTr.GetComponent<Image>() : null;
                Transform rarityDotTr = cardTr.Find("RarityDot");
                Image rarityDotImg = rarityDotTr != null ? rarityDotTr.GetComponent<Image>() : null;
                Transform powerBadgeTr = cardTr.Find("PowerBadge");
                TextMeshProUGUI powerTxt = powerBadgeTr != null ? powerBadgeTr.Find("PowerText")?.GetComponent<TextMeshProUGUI>() : null;
                Transform showcaseTr = cardTr.Find("ShowcaseFrame");
                Image showcaseImg = showcaseTr != null ? showcaseTr.GetComponent<Image>() : null;
                Outline showcaseOutline = showcaseTr != null ? showcaseTr.GetComponent<Outline>() : null;
                Transform auraTr = cardTr.Find("AuraGlow");
                Image auraImg = auraTr != null ? auraTr.GetComponent<Image>() : null;
                Transform orbitTr = cardTr.Find("OrbitRing");
                Image orbitImg = orbitTr != null ? orbitTr.GetComponent<Image>() : null;
                Transform activePillTr = cardTr.Find("ActivePill");
                Transform lvlBadgeTr = cardTr.Find("LevelBadge");
                TextMeshProUGUI lvlTxt = lvlBadgeTr != null ? lvlBadgeTr.Find("LevelText")?.GetComponent<TextMeshProUGUI>() : null;
                Image lvlBadgeImg = lvlBadgeTr != null ? lvlBadgeTr.GetComponent<Image>() : null;

                Transform xpBgTr = cardTr.Find("XpBar_Bg");
                Transform xpFillTr = xpBgTr != null ? xpBgTr.Find("XpFill") : null;
                RectTransform xpFillRect = xpFillTr != null ? xpFillTr.GetComponent<RectTransform>() : null;
                Transform xpLblTr = cardTr.Find("XpLabel");
                TextMeshProUGUI xpLabel = xpLblTr != null ? xpLblTr.GetComponent<TextMeshProUGUI>() : null;

                Transform tileHp = cardTr.Find("StatTile_HP");
                Transform tileAtk = cardTr.Find("StatTile_ATK");
                Transform tileSpd = cardTr.Find("StatTile_SPD");
                Transform tileGrip = cardTr.Find("StatTile_GRIP");

                if (auraImg != null)
                {
                    if (auraImg.sprite == null) auraImg.sprite = HudIconFactory.GetGlowRingSprite();
                    auraImg.gameObject.SetActive(has);
                }
                if (orbitTr != null) orbitTr.gameObject.SetActive(has);
                if (rarityDotTr != null) rarityDotTr.gameObject.SetActive(has);
                if (powerBadgeTr != null) powerBadgeTr.gameObject.SetActive(has);
                if (lvlBadgeTr != null) lvlBadgeTr.gameObject.SetActive(has);
                if (xpBgTr != null) xpBgTr.gameObject.SetActive(has);
                if (xpLabel != null) xpLabel.gameObject.SetActive(has);

                if (tileHp != null) tileHp.gameObject.SetActive(has);
                if (tileAtk != null) tileAtk.gameObject.SetActive(has);
                if (tileSpd != null) tileSpd.gameObject.SetActive(has);
                if (tileGrip != null) tileGrip.gameObject.SetActive(has);

                if (slotStatsTexts != null && i < slotStatsTexts.Length && slotStatsTexts[i] != null)
                {
                    slotStatsTexts[i].gameObject.SetActive(!has);
                }
                if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null) slotIcons[i].gameObject.SetActive(true);
                if (slotEquipButtons != null && i < slotEquipButtons.Length && slotEquipButtons[i] != null)
                {
                    slotEquipButtons[i].gameObject.SetActive(has || !unlocked);
                    RectTransform eqRect = slotEquipButtons[i].GetComponent<RectTransform>();
                    if (eqRect != null)
                    {
                        eqRect.anchoredPosition = !unlocked ? new Vector2(0f, -134f) : new Vector2(-62f, -134f);
                        eqRect.sizeDelta = !unlocked ? new Vector2(362f, 34f) : new Vector2(238f, 34f);
                    }
                }
                if (slotReleaseButtons != null && i < slotReleaseButtons.Length && slotReleaseButtons[i] != null)
                {
                    slotReleaseButtons[i].gameObject.SetActive(has);
                    RectTransform relRect = slotReleaseButtons[i].GetComponent<RectTransform>();
                    if (relRect != null)
                    {
                        relRect.anchoredPosition = new Vector2(122f, -134f);
                        relRect.sizeDelta = new Vector2(118f, 34f);
                    }
                }

                PosporoCardAnimator cardAnim = slotCards[i].GetComponent<PosporoCardAnimator>();

                if (!unlocked)
                {
                    if (activePillTr != null) activePillTr.gameObject.SetActive(false);
                    if (bg != null) bg.color = new Color(0.06f, 0.08f, 0.12f, 0.92f);
                    if (cardOutline != null)
                    {
                        cardOutline.effectColor = new Color(0.45f, 0.36f, 0.18f, 0.72f);
                        cardOutline.effectDistance = new Vector2(1.4f, -1.4f);
                    }
                    if (topAccentImg != null) topAccentImg.color = new Color(0.55f, 0.42f, 0.18f, 0.85f);
                    if (headerImg != null) headerImg.color = new Color(0.10f, 0.13f, 0.19f, 0.96f);
                    if (showcaseImg != null) showcaseImg.color = new Color(0.04f, 0.06f, 0.09f, 0.92f);
                    if (showcaseOutline != null) showcaseOutline.effectColor = new Color(0.32f, 0.28f, 0.18f, 0.65f);

                    if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null)
                    {
                        slotIcons[i].sprite = HudIconFactory.GetLockIcon();
                        slotIcons[i].color = new Color(0.96f, 0.80f, 0.38f, 0.95f);
                        slotIcons[i].rectTransform.sizeDelta = new Vector2(64f, 64f);
                    }
                    if (slotInfoTexts != null && i < slotInfoTexts.Length && slotInfoTexts[i] != null)
                    {
                        slotInfoTexts[i].text = $"SARADO  •  LAGAYAN #{i + 1}";
                        slotInfoTexts[i].color = new Color(0.95f, 0.82f, 0.50f, 0.95f);
                    }
                    if (slotTitleTexts != null && i < slotTitleTexts.Length && slotTitleTexts[i] != null)
                    {
                        slotTitleTexts[i].text = "Saradong Lagayan";
                        slotTitleTexts[i].color = new Color(0.86f, 0.88f, 0.92f, 0.95f);
                    }
                    if (slotStatsTexts != null && i < slotStatsTexts.Length && slotStatsTexts[i] != null)
                    {
                        slotStatsTexts[i].text = "Sarado pa ang lagayang ito.\nPalakihin ang Kahon sa Tindahan!";
                        slotStatsTexts[i].color = new Color(0.68f, 0.74f, 0.84f, 0.95f);
                    }
                    if (slotEquipTexts != null && i < slotEquipTexts.Length && slotEquipTexts[i] != null)
                    {
                        slotEquipTexts[i].text = "SA TINDAHAN (35 BARYA)";
                    }
                    if (slotEquipButtons != null && i < slotEquipButtons.Length && slotEquipButtons[i] != null)
                    {
                        Image eqBg = slotEquipButtons[i].GetComponent<Image>();
                        if (eqBg != null) eqBg.color = new Color(0.22f, 0.42f, 0.74f, 1f);
                    }
                    if (cardAnim != null) cardAnim.ConfigureCardState(false, false, false, 0f, 0f, 0f, 0f, 0f, Color.white);
                    continue;
                }

                if (!has)
                {
                    if (activePillTr != null) activePillTr.gameObject.SetActive(false);
                    if (bg != null) bg.color = new Color(0.07f, 0.10f, 0.15f, 0.94f);
                    if (cardOutline != null)
                    {
                        cardOutline.effectColor = new Color(0.24f, 0.30f, 0.42f, 0.78f);
                        cardOutline.effectDistance = new Vector2(1.4f, -1.4f);
                    }
                    if (topAccentImg != null) topAccentImg.color = new Color(0.26f, 0.34f, 0.48f, 0.85f);
                    if (headerImg != null) headerImg.color = new Color(0.11f, 0.14f, 0.21f, 0.96f);
                    if (showcaseImg != null) showcaseImg.color = new Color(0.04f, 0.06f, 0.10f, 0.92f);
                    if (showcaseOutline != null) showcaseOutline.effectColor = new Color(0.22f, 0.28f, 0.40f, 0.65f);

                    if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null)
                    {
                        slotIcons[i].sprite = HudIconFactory.GetEmptySlotIcon();
                        slotIcons[i].color = new Color(0.62f, 0.72f, 0.86f, 0.65f);
                        slotIcons[i].rectTransform.sizeDelta = new Vector2(68f, 68f);
                    }
                    if (slotInfoTexts != null && i < slotInfoTexts.Length && slotInfoTexts[i] != null)
                    {
                        slotInfoTexts[i].text = $"BAKANTE  •  LAGAYAN #{i + 1}";
                        slotInfoTexts[i].color = new Color(0.76f, 0.83f, 0.94f, 0.95f);
                    }
                    if (slotTitleTexts != null && i < slotTitleTexts.Length && slotTitleTexts[i] != null)
                    {
                        slotTitleTexts[i].text = "Walang Gagamba";
                        slotTitleTexts[i].color = new Color(0.90f, 0.93f, 0.98f, 0.95f);
                    }
                    if (slotStatsTexts != null && i < slotStatsTexts.Length && slotStatsTexts[i] != null)
                    {
                        slotStatsTexts[i].text = "Manghuli ng ligaw na gagamba\ngamit ang Lambat sa damuhan!";
                        slotStatsTexts[i].color = new Color(0.68f, 0.74f, 0.84f, 0.95f);
                    }
                    if (cardAnim != null) cardAnim.ConfigureCardState(false, false, false, 0f, 0f, 0f, 0f, 0f, Color.white);
                    continue;
                }

                SpiderInstance sp = _roster[i];
                SpiderSpeciesData spData = GagambaCatalog.GetSpecies(sp.speciesId);
                bool isAct = i == _activeIndex;
                Color accent = (sp.hasNeonAura || spData.isKing) ? sp.auraColor : Color.Lerp(sp.bodyColor, sp.auraColor, 0.55f);

                if (activePillTr != null) activePillTr.gameObject.SetActive(isAct);

                if (bg != null)
                {
                    bg.color = isAct
                        ? new Color(0.06f, 0.15f, 0.13f, 1f)
                        : (spData.isKing ? new Color(0.14f, 0.11f, 0.06f, 1f) : new Color(0.07f, 0.10f, 0.17f, 1f));
                }
                if (topAccentImg != null)
                {
                    topAccentImg.color = isAct
                        ? new Color(0.24f, 0.94f, 0.58f, 1f)
                        : (spData.isKing ? new Color(1.0f, 0.82f, 0.22f, 1f) : new Color(accent.r, accent.g, accent.b, 1f));
                }
                if (cardOutline != null)
                {
                    cardOutline.effectColor = isAct
                        ? new Color(0.26f, 0.92f, 0.58f, 1f)
                        : (spData.isKing ? new Color(0.98f, 0.78f, 0.22f, 1f) : new Color(accent.r, accent.g, accent.b, 0.72f));
                    cardOutline.effectDistance = (isAct || spData.isKing) ? new Vector2(2.4f, -2.4f) : new Vector2(1.5f, -1.5f);
                }
                if (headerImg != null)
                {
                    headerImg.color = isAct
                        ? new Color(0.07f, 0.26f, 0.18f, 1f)
                        : Color.Lerp(accent, new Color(0.06f, 0.08f, 0.13f, 1f), 0.64f);
                }
                if (rarityDotImg != null)
                {
                    rarityDotImg.color = spData.isKing ? new Color(1f, 0.84f, 0.24f, 1f) : new Color(accent.r, accent.g, accent.b, 1f);
                }
                if (powerTxt != null)
                {
                    int power = Mathf.RoundToInt(sp.maxHp * 0.45f + sp.atk * 3.2f + sp.spd * 24f + sp.maxGrip * 0.35f);
                    powerTxt.text = $"PWR {power}";
                }
                if (showcaseImg != null)
                {
                    showcaseImg.color = isAct
                        ? new Color(0.03f, 0.09f, 0.09f, 1f)
                        : new Color(0.04f, 0.06f, 0.10f, 1f);
                }
                if (showcaseOutline != null)
                {
                    showcaseOutline.effectColor = isAct
                        ? new Color(0.24f, 0.86f, 0.56f, 0.65f)
                        : new Color(accent.r, accent.g, accent.b, 0.45f);
                }
                if (auraImg != null)
                {
                    Color halo = sp.auraColor;
                    halo.a = (isAct || sp.hasNeonAura || spData.isKing) ? 0.78f : 0.50f;
                    auraImg.color = halo;
                }
                if (orbitImg != null)
                {
                    Color ringC = isAct ? new Color(0.35f, 0.96f, 0.66f, 0.52f) : new Color(accent.r, accent.g, accent.b, 0.42f);
                    orbitImg.color = ringC;
                }
                if (lvlTxt != null) lvlTxt.text = $"A{sp.level}";
                if (lvlBadgeImg != null)
                {
                    lvlBadgeImg.color = spData.isKing
                        ? new Color(0.72f, 0.48f, 0.06f, 0.98f)
                        : (isAct ? new Color(0.10f, 0.52f, 0.30f, 0.98f) : new Color(0.18f, 0.26f, 0.40f, 0.96f));
                }

                float xpRatio = Mathf.Clamp01(sp.xp / 100f);
                if (xpFillRect != null)
                {
                    xpFillRect.anchorMax = new Vector2(xpRatio, 1f);
                }
                if (xpLabel != null)
                {
                    xpLabel.text = $"XP {sp.xp} / 100";
                }

                float hpRatio = sp.maxHp > 0 ? Mathf.Clamp01((float)sp.hp / sp.maxHp) : 0f;
                float atkRatio = Mathf.Clamp01(sp.atk / 85f);
                float spdRatio = Mathf.Clamp01(sp.spd / 2.2f);
                float gripRatio = sp.maxGrip > 0 ? Mathf.Clamp01((float)sp.grip / sp.maxGrip) : 0f;

                if (tileHp != null)
                {
                    Transform v = tileHp.Find("Value");
                    TextMeshProUGUI hpTxt = v != null ? v.GetComponent<TextMeshProUGUI>() : null;
                    if (hpTxt != null) hpTxt.text = $"{sp.hp}/{sp.maxHp}";
                    Transform f = tileHp.Find("StatBar_Bg/StatBarFill");
                    RectTransform fRect = f != null ? f.GetComponent<RectTransform>() : null;
                    if (fRect != null) fRect.anchorMax = new Vector2(hpRatio, 1f);
                }
                if (tileAtk != null)
                {
                    Transform v = tileAtk.Find("Value");
                    TextMeshProUGUI atkTxt = v != null ? v.GetComponent<TextMeshProUGUI>() : null;
                    if (atkTxt != null) atkTxt.text = $"{sp.atk}";
                    Transform f = tileAtk.Find("StatBar_Bg/StatBarFill");
                    RectTransform fRect = f != null ? f.GetComponent<RectTransform>() : null;
                    if (fRect != null) fRect.anchorMax = new Vector2(atkRatio, 1f);
                }
                if (tileSpd != null)
                {
                    Transform v = tileSpd.Find("Value");
                    TextMeshProUGUI spdTxt = v != null ? v.GetComponent<TextMeshProUGUI>() : null;
                    if (spdTxt != null) spdTxt.text = $"{sp.spd:0.0}";
                    Transform f = tileSpd.Find("StatBar_Bg/StatBarFill");
                    RectTransform fRect = f != null ? f.GetComponent<RectTransform>() : null;
                    if (fRect != null) fRect.anchorMax = new Vector2(spdRatio, 1f);
                }
                if (tileGrip != null)
                {
                    Transform v = tileGrip.Find("Value");
                    TextMeshProUGUI gripTxt = v != null ? v.GetComponent<TextMeshProUGUI>() : null;
                    if (gripTxt != null) gripTxt.text = $"{sp.grip}/{sp.maxGrip}";
                    Transform f = tileGrip.Find("StatBar_Bg/StatBarFill");
                    RectTransform fRect = f != null ? f.GetComponent<RectTransform>() : null;
                    if (fRect != null) fRect.anchorMax = new Vector2(gripRatio, 1f);
                }

                if (cardAnim != null)
                {
                    Color sheen = isAct ? new Color(0.45f, 1.0f, 0.78f, 0.30f) : (spData.isKing ? new Color(1.0f, 0.88f, 0.35f, 0.30f) : new Color(0.95f, 0.98f, 1.0f, 0.22f));
                    cardAnim.ConfigureCardState(true, isAct, spData.isKing, hpRatio, atkRatio, spdRatio, gripRatio, xpRatio, sheen);
                }

                if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null)
                {
                    slotIcons[i].sprite = HudIconFactory.CreateColoredSpiderSprite(sp.bodyColor, sp.stripeColor, sp.auraColor, spData.isKing);
                    slotIcons[i].color = Color.white;
                    slotIcons[i].rectTransform.sizeDelta = new Vector2(90f, 90f);
                }
                if (slotInfoTexts != null && i < slotInfoTexts.Length && slotInfoTexts[i] != null)
                {
                    string prefix = spData.isKing ? "HARI  •  " : string.Empty;
                    slotInfoTexts[i].text = $"{prefix}{sp.rarity.ToUpperInvariant()}";
                    slotInfoTexts[i].color = spData.isKing ? new Color(1f, 0.90f, 0.42f, 1f) : new Color(0.98f, 0.98f, 0.96f, 1f);
                }
                if (slotTitleTexts != null && i < slotTitleTexts.Length && slotTitleTexts[i] != null)
                {
                    slotTitleTexts[i].text = sp.displayName;
                    slotTitleTexts[i].color = isAct
                        ? new Color(0.56f, 1.0f, 0.78f, 1f)
                        : (spData.isKing ? new Color(1.0f, 0.88f, 0.44f, 1f) : Color.white);
                }
                if (slotEquipTexts != null && i < slotEquipTexts.Length && slotEquipTexts[i] != null)
                {
                    slotEquipTexts[i].text = isAct ? "GINAGAMIT" : "GAMITIN";
                }
                if (slotEquipButtons != null && i < slotEquipButtons.Length && slotEquipButtons[i] != null)
                {
                    Image eqBg = slotEquipButtons[i].GetComponent<Image>();
                    if (eqBg != null) eqBg.color = isAct ? new Color(0.10f, 0.42f, 0.26f, 1f) : new Color(0.16f, 0.56f, 0.36f, 1f);
                }
            }
        }
    }
}
