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
    /// <summary>
    /// Controls proximity interaction with GagambaShopStall and the dedicated Tindahan ng Gagamba UI panel.
    /// </summary>
    public class GagambaShopManager : MonoBehaviour
    {
        [Header("Player & Managers")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PosporoManager posporoManager;
        [SerializeField] private BackpackManager backpackManager;

        [Header("Shop Prompt & Modal UI")]
        [SerializeField] private GameObject shopPromptPanel;
        [SerializeField] private TextMeshProUGUI shopPromptText;
        [SerializeField] private GameObject shopModal;
        [SerializeField] private TextMeshProUGUI headerStatsText;
        [SerializeField] private TextMeshProUGUI activeSpiderStatusText;

        [Header("Shop Buttons")]
        [SerializeField] private Button hamogHealButton;
        [SerializeField] private TextMeshProUGUI hamogHealText;
        [SerializeField] private Button upgradeStickButton;
        [SerializeField] private TextMeshProUGUI upgradeStickText;
        [SerializeField] private Button expandBoxButton;
        [SerializeField] private TextMeshProUGUI expandBoxText;
        [SerializeField] private Button feedPulotButton;
        [SerializeField] private TextMeshProUGUI feedPulotText;
        [SerializeField] private Button closeButton;

        private GagambaShopStall[] _stalls;
        private GagambaShopStall _nearestStall;
        private Transform _dialoguePanelTransform;
        private Transform _menuPanelTransform;
        private bool _isOpen;

        public bool IsOpen => _isOpen;
        public bool IsPlayerNearShop => _nearestStall != null;

        private void Start()
        {
            if (playerTransform == null)
            {
                GameObject p = GameObject.Find("Player");
                if (p != null) playerTransform = p.transform;
            }
            if (posporoManager == null) posporoManager = GetComponent<PosporoManager>();
            if (backpackManager == null) backpackManager = GetComponent<BackpackManager>();
            _dialoguePanelTransform = transform.Find("DialoguePanel");
            _menuPanelTransform = transform.Find("MenuPanel");

            _stalls = Object.FindObjectsByType<GagambaShopStall>();
            BindButtons();

            if (shopModal != null)
            {
                string[] cardNames = { "Card_Hamog", "Card_Stick", "Card_ExpandBox", "Card_Pulot" };
                for (int i = 0; i < cardNames.Length; i++)
                {
                    Transform cardTr = shopModal.transform.Find(cardNames[i]);
                    if (cardTr != null) UiCardJuice.Attach(cardTr.gameObject, 1.036f, true);
                }
                shopModal.SetActive(false);
            }
            if (shopPromptPanel != null) shopPromptPanel.SetActive(false);
            RefreshUI();
        }

        private void BindButtons()
        {
            if (hamogHealButton != null) hamogHealButton.onClick.AddListener(OnHamogClicked);
            if (upgradeStickButton != null) upgradeStickButton.onClick.AddListener(OnUpgradeStickClicked);
            if (expandBoxButton != null) expandBoxButton.onClick.AddListener(OnExpandBoxClicked);
            if (feedPulotButton != null) feedPulotButton.onClick.AddListener(OnFeedPulotClicked);
            if (closeButton != null) closeButton.onClick.AddListener(CloseShop);
        }

        private void Update()
        {
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();

            bool dialogueActive = _dialoguePanelTransform != null && _dialoguePanelTransform.gameObject.activeSelf;
            bool menuActive = IsMainMenuActive();
            bool busy = Time.timeScale == 0f
                || menuActive
                || (backpackManager != null && backpackManager.IsOpen)
                || (posporoManager != null && posporoManager.IsOpen)
                || (mapCtrl != null && mapCtrl.IsOpen)
                || (lbMgr != null && lbMgr.IsOpen)
                || (catchUi != null && catchUi.IsCatching)
                || (duelMgr != null && duelMgr.IsInDuel)
                || dialogueActive;

            Keyboard kb = Keyboard.current;

            if (_isOpen)
            {
                if (shopPromptPanel != null && shopPromptPanel.activeSelf) shopPromptPanel.SetActive(false);
                if (Time.timeScale == 0f || menuActive)
                {
                    CloseShop();
                    return;
                }
                if (kb != null && kb.escapeKey.wasPressedThisFrame)
                {
                    CloseShop();
                }
                return;
            }

            if (busy || playerController == null || !playerController.enabled || playerTransform == null)
            {
                _nearestStall = null;
                if (shopPromptPanel != null && shopPromptPanel.activeSelf) shopPromptPanel.SetActive(false);
                return;
            }

            UpdateNearestStall();

            if (_nearestStall != null)
            {
                if (shopPromptPanel != null && !shopPromptPanel.activeSelf) shopPromptPanel.SetActive(true);
                if (shopPromptText != null)
                {
                    shopPromptText.text = $"[E] Buksan ang {_nearestStall.ShopName}";
                }
                if (kb != null && kb.eKey.wasPressedThisFrame)
                {
                    OpenShop();
                }
            }
            else if (shopPromptPanel != null && shopPromptPanel.activeSelf)
            {
                shopPromptPanel.SetActive(false);
            }
        }

        private void UpdateNearestStall()
        {
            _nearestStall = null;
            if (_stalls == null || playerTransform == null) return;

            float bestDistSq = float.MaxValue;
            Vector3 pPos = playerTransform.position;
            for (int i = 0; i < _stalls.Length; i++)
            {
                GagambaShopStall stall = _stalls[i];
                if (stall == null || !stall.gameObject.activeInHierarchy) continue;
                if (!stall.IsPlayerInRange(pPos)) continue;

                float dSq = (stall.InteractPosition - pPos).sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    _nearestStall = stall;
                }
            }
        }

        public void OpenShop()
        {
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) mapCtrl.CloseMap();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();
            if (backpackManager != null && backpackManager.IsOpen) backpackManager.CloseBackpack();
            if (posporoManager != null && posporoManager.IsOpen) posporoManager.ClosePosporo();

            _isOpen = true;
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (shopPromptPanel != null) shopPromptPanel.SetActive(false);
            if (shopModal != null)
            {
                shopModal.SetActive(true);
                shopModal.transform.SetAsLastSibling();
                UiPanelAnimator.PlayOpen(shopModal, 0.24f, -26f);
                UiPanelAnimator.PlayStaggered(new[]
                {
                    shopModal.transform.Find("Card_Hamog"),
                    shopModal.transform.Find("Card_Stick"),
                    shopModal.transform.Find("Card_ExpandBox"),
                    shopModal.transform.Find("Card_Pulot")
                }, 0.05f, 0.055f, 0.28f, -28f);
                Transform toastPanel = transform.Find("GagambaToastPanel");
                if (toastPanel != null && toastPanel.gameObject.activeSelf)
                {
                    toastPanel.SetAsLastSibling();
                }
            }

            GameAudioManager.Instance?.PlayUiClick();
            RefreshUI();
        }

        public void CloseShop()
        {
            if (!_isOpen) return;
            _isOpen = false;
            if (shopModal != null) shopModal.SetActive(false);

            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (!IsMainMenuActive() && !otherOpen && Time.timeScale > 0f && playerController != null)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void RefreshUI()
        {
            if (posporoManager == null) return;

            SpiderInstance sp = posporoManager.GetActiveSpider();
            if (headerStatsText != null)
            {
                headerStatsText.text = $"Barya: {posporoManager.Barya}  •  Posporo: {posporoManager.RosterCount}/{posporoManager.BoxCapacity}  •  Lambat Antas {posporoManager.StickTier}";
            }
            if (activeSpiderStatusText != null && sp != null)
            {
                activeSpiderStatusText.text = $"Aktibong Gagamba: {sp.displayName} (A{sp.level})  •  Buhay {sp.hp}/{sp.maxHp}  •  Kapit {sp.grip}/{sp.maxGrip}";
            }
            if (hamogHealText != null)
            {
                hamogHealText.text = "Libreng Hamog • 100% Buhay at Kapit";
            }
            if (upgradeStickText != null)
            {
                upgradeStickText.text = $"Lambat A{posporoManager.StickTier} -> A{posporoManager.StickTier + 1} • {posporoManager.StickTier * 25} Barya";
            }
            if (expandBoxText != null)
            {
                expandBoxText.text = posporoManager.BoxCapacity >= 8
                    ? "Puno na ang Kahon • 8/8 Lagayan"
                    : "Palakihin ang Kahon • 35 Barya (6->8)";
            }
            if (feedPulotText != null)
            {
                feedPulotText.text = "Pulot +55 XP • 20 Barya";
            }
            if (expandBoxButton != null)
            {
                expandBoxButton.interactable = posporoManager.BoxCapacity < 8;
            }
        }

        private void OnHamogClicked()
        {
            if (posporoManager == null) return;
            posporoManager.UseHamogHeal();
            RefreshUI();
        }

        private void OnUpgradeStickClicked()
        {
            if (posporoManager == null) return;
            posporoManager.UpgradeStick();
            RefreshUI();
        }

        private void OnExpandBoxClicked()
        {
            if (posporoManager == null) return;
            posporoManager.ExpandBox();
            RefreshUI();
        }

        private void OnFeedPulotClicked()
        {
            if (posporoManager == null) return;
            posporoManager.FeedPulot();
            RefreshUI();
        }

        private bool IsMainMenuActive()
        {
            if (_menuPanelTransform == null) _menuPanelTransform = transform.Find("MenuPanel");
            return _menuPanelTransform != null && _menuPanelTransform.gameObject.activeSelf;
        }
    }
}
