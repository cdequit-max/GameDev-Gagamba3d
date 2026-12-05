using Project.Gagamba;
using Project.Inventory;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.NPC
{
    public class NpcInteractionManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private BackpackManager backpackManager;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI speakerNameText;
        [SerializeField] private TextMeshProUGUI speakerRoleText;
        [SerializeField] private TextMeshProUGUI dialogueBodyText;
        [SerializeField] private TextMeshProUGUI continueHintText;

        [Header("Merchant UI")]
        [SerializeField] private GameObject merchantShopRow;
        [SerializeField] private Button merchantButton1;
        [SerializeField] private TextMeshProUGUI merchantButton1Text;
        [SerializeField] private Button merchantButton2;
        [SerializeField] private TextMeshProUGUI merchantButton2Text;

        [Header("Gagamba Duel UI (Optional)")]
        [SerializeField] private TingtingDuelManager duelManager;
        [SerializeField] private PosporoManager posporoManager;
        [SerializeField] private Button duelChallengeButton;
        [SerializeField] private TextMeshProUGUI duelChallengeButtonText;

        private NpcDialogue[] _npcs;
        private NpcDialogue _nearestNpc;
        private NpcDialogue _activeNpc;
        private int _lineIndex;
        private string _fullLine = string.Empty;
        private float _typeProgress;
        private int _shownChars;
        private float _voiceCooldown;
        private bool _isTyping;

        public bool IsDialogueOpen => _activeNpc != null;

        private void Start()
        {
            _npcs = Object.FindObjectsByType<NpcDialogue>();
            if (promptPanel != null) promptPanel.SetActive(false);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (merchantShopRow != null) merchantShopRow.SetActive(false);

            if (merchantButton1 != null) merchantButton1.onClick.AddListener(() => ClaimOffer(0));
            if (merchantButton2 != null) merchantButton2.onClick.AddListener(() => ClaimOffer(1));
            if (duelChallengeButton != null)
            {
                duelChallengeButton.onClick.AddListener(OnDuelChallengeClicked);
                duelChallengeButton.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            bool busy = (backpackManager != null && backpackManager.IsOpen)
                || (mapCtrl != null && mapCtrl.IsOpen)
                || (catchUi != null && catchUi.IsCatching)
                || (shopMgr != null && shopMgr.IsOpen)
                || (lbMgr != null && lbMgr.IsOpen);
            if (Time.timeScale == 0f || busy)
            {
                if (promptPanel != null && promptPanel.activeSelf) promptPanel.SetActive(false);
                if (_activeNpc != null) CloseDialogue();
                return;
            }

            if (_activeNpc == null && shopMgr != null && shopMgr.IsPlayerNearShop)
            {
                if (promptPanel != null && promptPanel.activeSelf) promptPanel.SetActive(false);
                return;
            }

            if (_activeNpc == null && (playerController == null || !playerController.enabled))
            {
                if (promptPanel != null && promptPanel.activeSelf) promptPanel.SetActive(false);
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (_activeNpc != null)
            {
                float dist = Vector3.Distance(playerTransform.position, _activeNpc.transform.position);
                if (dist > _activeNpc.InteractRange + 2f || keyboard.escapeKey.wasPressedThisFrame)
                {
                    CloseDialogue();
                    return;
                }

                if (_isTyping)
                {
                    UpdateTypewriter();
                }

                if (keyboard.eKey.wasPressedThisFrame)
                {
                    if (_isTyping)
                    {
                        FinishTypingLine();
                    }
                    else
                    {
                        AdvanceDialogue();
                    }
                }
                return;
            }

            UpdateNearestNpc();

            if (_nearestNpc != null)
            {
                if (promptPanel != null && !promptPanel.activeSelf) promptPanel.SetActive(true);
                string verb = _nearestNpc.IsMerchant ? "Bumili kay" : "Makipag-usap kay";
                if (promptText != null) promptText.text = $"[E] {verb} {_nearestNpc.NpcName}";

                if (keyboard.eKey.wasPressedThisFrame)
                {
                    OpenDialogue(_nearestNpc);
                }
            }
            else if (promptPanel != null && promptPanel.activeSelf)
            {
                promptPanel.SetActive(false);
            }
        }

        private void UpdateNearestNpc()
        {
            _nearestNpc = null;
            if (_npcs == null || playerTransform == null) return;

            float bestDist = float.MaxValue;
            foreach (NpcDialogue npc in _npcs)
            {
                if (npc == null) continue;
                float dist = Vector3.Distance(playerTransform.position, npc.transform.position);
                if (dist <= npc.InteractRange && dist < bestDist)
                {
                    bestDist = dist;
                    _nearestNpc = npc;
                }
            }
        }

        private void OpenDialogue(NpcDialogue npc)
        {
            if (npc == null || npc.DialogueLines == null || npc.DialogueLines.Length == 0)
            {
                return;
            }

            _activeNpc = npc;
            _lineIndex = 0;
            _activeNpc.BeginChat(playerTransform);

            if (promptPanel != null) promptPanel.SetActive(false);
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
                UiPanelAnimator.PlayOpen(dialoguePanel, 0.22f, -28f);
            }

            RefreshDialogueText();
            RefreshMerchantOffers();
            RefreshDuelButton();
        }

        private void AdvanceDialogue()
        {
            if (_activeNpc == null) return;

            _lineIndex++;
            if (_activeNpc.DialogueLines == null || _lineIndex >= _activeNpc.DialogueLines.Length)
            {
                CloseDialogue();
                return;
            }

            RefreshDialogueText();
        }

        private void RefreshDialogueText()
        {
            if (_activeNpc == null) return;

            if (speakerNameText != null) speakerNameText.text = _activeNpc.NpcName;
            if (speakerRoleText != null) speakerRoleText.text = _activeNpc.RoleTitle;

            _fullLine = _activeNpc.DialogueLines[_lineIndex] ?? string.Empty;
            _typeProgress = 0f;
            _shownChars = 0;
            _voiceCooldown = 0f;
            _isTyping = _fullLine.Length > 0;
            if (dialogueBodyText != null) dialogueBodyText.text = string.Empty;
            if (_isTyping)
            {
                float pitch = 0.88f + (Mathf.Abs(_activeNpc.NpcName.GetHashCode()) % 5) * 0.07f;
                Project.Audio.GameAudioManager.Instance?.PlayNpcVoiceSyllable(pitch, 0.95f);
                _voiceCooldown = 0.09f;
            }
            UpdateContinueHint();
        }

        private void UpdateTypewriter()
        {
            _voiceCooldown = Mathf.Max(0f, _voiceCooldown - Time.deltaTime);
            _typeProgress += Time.deltaTime * 44f;
            int targetChars = Mathf.Min(_fullLine.Length, Mathf.FloorToInt(_typeProgress));
            if (targetChars <= _shownChars) return;

            _shownChars = targetChars;
            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = _fullLine.Substring(0, _shownChars);
            }

            char lastCh = _fullLine[_shownChars - 1];
            if (char.IsLetterOrDigit(lastCh) && _voiceCooldown <= 0f)
            {
                float pitch = 1.12f + (Mathf.Abs(_activeNpc.NpcName.GetHashCode()) % 6) * 0.055f;
                Project.Audio.GameAudioManager.Instance?.PlayNpcVoiceSyllable(pitch, 0.85f);
                _voiceCooldown = 0.085f;
            }

            if (_shownChars >= _fullLine.Length)
            {
                FinishTypingLine();
            }
        }

        private void FinishTypingLine()
        {
            _isTyping = false;
            _shownChars = _fullLine.Length;
            if (dialogueBodyText != null) dialogueBodyText.text = _fullLine;
            UpdateContinueHint();
        }

        private void UpdateContinueHint()
        {
            if (continueHintText == null || _activeNpc == null) return;
            if (_isTyping)
            {
                continueHintText.text = "[E] Bilisan";
                return;
            }
            bool isLast = _lineIndex >= _activeNpc.DialogueLines.Length - 1;
            continueHintText.text = isLast ? "[E] Tapusin" : "[E] Susunod";
        }

        private void RefreshMerchantOffers()
        {
            if (merchantShopRow == null) return;

            bool showShop = _activeNpc != null && _activeNpc.IsMerchant && _activeNpc.MerchantOffers != null && _activeNpc.MerchantOffers.Length > 0;
            merchantShopRow.SetActive(showShop);
            if (!showShop) return;

            UpdateOfferButton(merchantButton1, merchantButton1Text, _activeNpc.MerchantOffers, 0);
            UpdateOfferButton(merchantButton2, merchantButton2Text, _activeNpc.MerchantOffers, 1);
        }

        private static void UpdateOfferButton(Button btn, TextMeshProUGUI label, NpcDialogue.MerchantOffer[] offers, int index)
        {
            if (btn == null) return;

            if (offers == null || index >= offers.Length || offers[index] == null)
            {
                btn.gameObject.SetActive(false);
                return;
            }

            btn.gameObject.SetActive(true);
            NpcDialogue.MerchantOffer offer = offers[index];
            bool inStock = offer.stock > 0;
            btn.interactable = inStock;

            if (label != null)
            {
                label.text = inStock ? $"Kunin: {offer.itemName} ({offer.stock} natira)" : $"{offer.itemName} (Ubos na)";
            }
        }

        private void ClaimOffer(int index)
        {
            if (_activeNpc == null || !_activeNpc.IsMerchant || _activeNpc.MerchantOffers == null) return;
            if (index < 0 || index >= _activeNpc.MerchantOffers.Length) return;

            NpcDialogue.MerchantOffer offer = _activeNpc.MerchantOffers[index];
            if (offer == null || offer.stock <= 0) return;

            if (backpackManager != null && backpackManager.AddItem(offer.itemName, offer.category, offer.description, 1, offer.worldPrefab, offer.isEquippable))
            {
                offer.stock--;
                RefreshMerchantOffers();
            }
        }

        private void RefreshDuelButton()
        {
            if (duelChallengeButton == null) return;

            if (_activeNpc == null)
            {
                duelChallengeButton.gameObject.SetActive(false);
                return;
            }

            if (_activeNpc.IsMerchant)
            {
                GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
                if (shopMgr != null || posporoManager != null)
                {
                    duelChallengeButton.gameObject.SetActive(true);
                    duelChallengeButton.interactable = true;
                    if (duelChallengeButtonText != null) duelChallengeButtonText.text = "Buksan ang Tindahan ng Gagamba";
                    return;
                }
            }

            NpcGagambaChallenger challenger = _activeNpc.GetComponent<NpcGagambaChallenger>();
            bool showDuel = challenger != null && duelManager != null;
            duelChallengeButton.gameObject.SetActive(showDuel);
            if (!showDuel) return;

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(challenger.RivalSpecies);
            duelChallengeButton.interactable = challenger.CanDuelNow;
            if (duelChallengeButtonText != null)
            {
                duelChallengeButtonText.text = challenger.CanDuelNow
                    ? $"Labanan: {sp.displayName} Antas {challenger.RivalLevel} (+{challenger.RewardBarya} Barya)"
                    : "Nagpapahinga pa...";
            }
        }

        private void OnDuelChallengeClicked()
        {
            if (_activeNpc == null) return;

            if (_activeNpc.IsMerchant)
            {
                GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
                if (shopMgr != null)
                {
                    CloseDialogue();
                    shopMgr.OpenShop();
                    return;
                }
                if (posporoManager != null)
                {
                    CloseDialogue();
                    posporoManager.OpenPosporo();
                    return;
                }
            }

            NpcGagambaChallenger challenger = _activeNpc.GetComponent<NpcGagambaChallenger>();
            if (challenger == null || duelManager == null || !challenger.CanDuelNow) return;

            string owner = _activeNpc.NpcName;
            SpiderSpeciesId sp = challenger.RivalSpecies;
            int lvl = challenger.RivalLevel;
            int reward = challenger.RewardBarya;
            challenger.StartCooldown();

            CloseDialogue();
            duelManager.StartDuel(owner, sp, lvl, reward);
        }

        private void CloseDialogue()
        {
            if (_activeNpc != null)
            {
                _activeNpc.EndChat();
                _activeNpc = null;
            }

            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (merchantShopRow != null) merchantShopRow.SetActive(false);
            if (duelChallengeButton != null) duelChallengeButton.gameObject.SetActive(false);

            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (!otherOpen && Time.timeScale > 0f && (duelManager == null || !duelManager.IsInDuel))
            {
                if (playerController != null) playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
