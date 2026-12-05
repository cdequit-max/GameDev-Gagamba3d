using System;
using System.Collections.Generic;
using Project.Gagamba;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Inventory
{
    public class BackpackManager : MonoBehaviour
    {
        [Serializable]
        public class InventoryItem
        {
            public string itemName;
            public string category;
            public string description;
            public int count = 1;
            public GameObject worldPrefab;
            public bool isEquippable;
        }

        [Header("Player References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private GameplayHudController gameplayHud;

        [Header("HUD & Panel")]
        [SerializeField] private GameObject hudBar;
        [SerializeField] private Image hudBackpackIcon;
        [SerializeField] private TextMeshProUGUI hudCountText;
        [SerializeField] private TextMeshProUGUI hudEquippedText;
        [SerializeField] private TextMeshProUGUI posporoCountText;
        [SerializeField] private TextMeshProUGUI posporoDetailText;
        [SerializeField] private GameObject backpackPanel;
        [SerializeField] private GameObject pickupPromptPanel;
        [SerializeField] private TextMeshProUGUI pickupPromptText;

        [Header("Details & Actions")]
        [SerializeField] private Image detailIconImage;
        [SerializeField] private TextMeshProUGUI detailTitleText;
        [SerializeField] private TextMeshProUGUI detailDescText;
        [SerializeField] private Button useEquipButton;
        [SerializeField] private TextMeshProUGUI useEquipButtonText;
        [SerializeField] private Button dropButton;
        [SerializeField] private Button closeButton;

        [Header("Slots (12)")]
        [SerializeField] private Button[] slotButtons;
        [SerializeField] private Image[] slotIcons;
        [SerializeField] private TextMeshProUGUI[] slotNameTexts;
        [SerializeField] private TextMeshProUGUI[] slotCountTexts;

        [Header("Hotbar (5)")]
        [SerializeField] private GameObject hotbarPanel;
        [SerializeField] private Outline[] hotbarOutlines;
        [SerializeField] private Image[] hotbarIcons;
        [SerializeField] private TextMeshProUGUI[] hotbarCountTexts;

        [Header("Starter Prefabs")]
        [SerializeField] private GameObject stickPrefab;

        private readonly List<InventoryItem> _items = new List<InventoryItem>();
        private readonly List<WorldPickup> _pickups = new List<WorldPickup>();
        private int _selectedSlot = -1;
        private string _equippedItemName = "Wala";
        private bool _isOpen;
        private WorldPickup _nearestPickup;
        private FirstPersonViewModel _lastViewModel;

        public bool IsOpen => _isOpen;
        public string EquippedItemName => _equippedItemName;
        public bool HasStickEquipped => !string.IsNullOrEmpty(_equippedItemName) &&
            (_equippedItemName.IndexOf("Lambat", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
             _equippedItemName.IndexOf("Net", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
             _equippedItemName.IndexOf("Panghuli", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
             _equippedItemName.IndexOf("Stick", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
             _equippedItemName.IndexOf("Patpat", System.StringComparison.OrdinalIgnoreCase) >= 0);

        private void Start()
        {
            _pickups.AddRange(UnityEngine.Object.FindObjectsByType<WorldPickup>());
            if (hudBackpackIcon != null && hudBackpackIcon.sprite == null) hudBackpackIcon.sprite = HudIconFactory.GetBackpackIcon();
            BindButtons();
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    if (slotButtons[i] != null) UiCardJuice.Attach(slotButtons[i].gameObject, 1.045f, false);
                }
            }
            SeedStarterItems();

            if (backpackPanel != null) backpackPanel.SetActive(false);
            if (pickupPromptPanel != null) pickupPromptPanel.SetActive(false);
            RefreshUI();
        }

        private void Update()
        {
            if (playerTransform != null && _equippedItemName != "Wala" && _equippedItemName != "None")
            {
                FirstPersonViewModel vm = playerTransform.GetComponentInChildren<FirstPersonViewModel>();
                if (vm != null && vm != _lastViewModel)
                {
                    _lastViewModel = vm;
                    GameObject prefab = FindItemPrefab(_equippedItemName);
                    if (prefab != null) vm.EquipWeapon(prefab);
                }
            }

            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            bool inDuel = duelMgr != null && duelMgr.IsInDuel;
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            bool isCatching = catchUi != null && catchUi.IsCatching;
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            bool mapOpen = mapCtrl != null && mapCtrl.IsOpen;
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            bool shopOpen = shopMgr != null && shopMgr.IsOpen;
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            bool lbOpen = lbMgr != null && lbMgr.IsOpen;
            bool gameplayActive = playerController != null && Time.timeScale > 0f && !IsMainMenuActive() && !inDuel && !isCatching && !mapOpen && !shopOpen && !lbOpen;
            if (hudBar != null)
            {
                hudBar.SetActive(gameplayActive);
            }
            if (hotbarPanel != null)
            {
                hotbarPanel.SetActive(gameplayActive);
            }

            if (!gameplayActive)
            {
                if (_isOpen) CloseBackpack();
                if (pickupPromptPanel != null && pickupPromptPanel.activeSelf) pickupPromptPanel.SetActive(false);
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.bKey.wasPressedThisFrame || keyboard.iKey.wasPressedThisFrame)
            {
                if (_isOpen) CloseBackpack();
                else OpenBackpack();
                return;
            }

            if (_isOpen)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    CloseBackpack();
                }
                return;
            }

            UpdateNearestPickup();
            if (_nearestPickup != null && keyboard.fKey.wasPressedThisFrame)
            {
                CollectPickup(_nearestPickup);
            }

            if (keyboard.digit1Key.wasPressedThisFrame) UseHotbarSlot(0);
            else if (keyboard.digit2Key.wasPressedThisFrame) UseHotbarSlot(1);
            else if (keyboard.digit3Key.wasPressedThisFrame) UseHotbarSlot(2);
            else if (keyboard.digit4Key.wasPressedThisFrame) UseHotbarSlot(3);
            else if (keyboard.digit5Key.wasPressedThisFrame) UseHotbarSlot(4);
        }

        private void UseHotbarSlot(int index)
        {
            if (index < 0 || index >= _items.Count) return;
            _selectedSlot = index;
            UseOrEquipSelected();
        }

        private bool IsMainMenuActive()
        {
            Transform menuPanel = transform.Find("MenuPanel");
            return menuPanel != null && menuPanel.gameObject.activeSelf;
        }

        private void BindButtons()
        {
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    int idx = i;
                    if (slotButtons[i] != null)
                    {
                        slotButtons[i].onClick.AddListener(() => SelectSlot(idx));
                    }
                }
            }

            if (useEquipButton != null) useEquipButton.onClick.AddListener(UseOrEquipSelected);
            if (dropButton != null) dropButton.onClick.AddListener(DropSelected);
            if (closeButton != null) closeButton.onClick.AddListener(CloseBackpack);
        }

        private void SeedStarterItems()
        {
            AddItem("Lambat na Panghuli", "Gamit", "Matibay na lambat na panghuli ng gagamba. Gamitin upang makasilo sa mga puno at damo.", 1, stickPrefab, true);
            AddItem("Gamot sa Buhay", "Inumin", "Nagbabalik ng +25 Buhay kapag ininom.", 2, null, false);
            _equippedItemName = "Lambat na Panghuli";
        }

        private GameObject FindItemPrefab(string itemName)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].itemName == itemName && _items[i].worldPrefab != null) return _items[i].worldPrefab;
            }
            return (itemName == "Lambat na Panghuli" || itemName == "Patpat na Kahoy" || itemName == "Wooden Stick") ? stickPrefab : null;
        }

        public bool AddItem(string itemName, string category, string description, int amount, GameObject prefab, bool isEquippable)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].itemName == itemName)
                {
                    _items[i].count += amount;
                    RefreshUI();
                    return true;
                }
            }

            int maxSlots = slotButtons != null ? slotButtons.Length : 12;
            if (_items.Count >= maxSlots)
            {
                return false;
            }

            _items.Add(new InventoryItem
            {
                itemName = itemName,
                category = category,
                description = description,
                count = amount,
                worldPrefab = prefab,
                isEquippable = isEquippable
            });

            RefreshUI();
            return true;
        }

        public void OpenBackpack()
        {
            PosporoManager pm = GetComponent<PosporoManager>();
            if (pm != null && pm.IsOpen) pm.ClosePosporo();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();
            _isOpen = true;
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (backpackPanel != null)
            {
                backpackPanel.SetActive(true);
                UiPanelAnimator.PlayOpen(backpackPanel, 0.24f, -24f);
                if (slotButtons != null && slotButtons.Length > 0)
                {
                    var slotGos = new GameObject[slotButtons.Length];
                    for (int i = 0; i < slotButtons.Length; i++)
                    {
                        slotGos[i] = slotButtons[i] != null ? slotButtons[i].gameObject : null;
                    }
                    UiPanelAnimator.PlayStaggered(slotGos, 0.04f, 0.025f, 0.22f, -18f);
                }
            }
            if (pickupPromptPanel != null) pickupPromptPanel.SetActive(false);

            if (_selectedSlot < 0 && _items.Count > 0) _selectedSlot = 0;
            RefreshUI();
        }

        public void CloseBackpack()
        {
            _isOpen = false;
            if (backpackPanel != null) backpackPanel.SetActive(false);
            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (playerController != null && !IsMainMenuActive() && !otherOpen && Time.timeScale > 0f)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void SelectSlot(int index)
        {
            _selectedSlot = (index >= 0 && index < _items.Count) ? index : -1;
            RefreshUI();
        }

        private void UseOrEquipSelected()
        {
            if (_selectedSlot < 0 || _selectedSlot >= _items.Count) return;

            InventoryItem item = _items[_selectedSlot];
            FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;

            if (item.isEquippable)
            {
                if (_equippedItemName == item.itemName)
                {
                    _equippedItemName = "Wala";
                    if (vm != null) vm.UnequipWeapon();
                }
                else
                {
                    _equippedItemName = item.itemName;
                    if (vm != null && item.worldPrefab != null) vm.EquipWeapon(item.worldPrefab);
                }
            }
            else
            {
                if (gameplayHud != null)
                {
                    gameplayHud.Heal(25f);
                }
                if (vm != null) vm.TriggerUseOrPickup();

                item.count--;
                if (item.count <= 0)
                {
                    _items.RemoveAt(_selectedSlot);
                    _selectedSlot = _items.Count > 0 ? Mathf.Clamp(_selectedSlot, 0, _items.Count - 1) : -1;
                }
            }

            RefreshUI();
        }

        private void DropSelected()
        {
            if (_selectedSlot < 0 || _selectedSlot >= _items.Count) return;

            InventoryItem item = _items[_selectedSlot];
            if (_equippedItemName == item.itemName)
            {
                _equippedItemName = "Wala";
                FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
                if (vm != null) vm.UnequipWeapon();
            }

            if (item.worldPrefab != null && playerTransform != null)
            {
                Vector3 dropPos = playerTransform.position + playerTransform.forward * 1.5f + Vector3.up * 0.6f;
                GameObject dropped = Instantiate(item.worldPrefab, dropPos, Quaternion.identity);
                WorldPickup pickup = dropped.GetComponent<WorldPickup>();
                if (pickup == null) pickup = dropped.AddComponent<WorldPickup>();
                pickup.Configure(item.itemName, item.category, item.description, item.worldPrefab, item.isEquippable);
                _pickups.Add(pickup);
            }

            item.count--;
            if (item.count <= 0)
            {
                _items.RemoveAt(_selectedSlot);
                _selectedSlot = _items.Count > 0 ? Mathf.Clamp(_selectedSlot, 0, _items.Count - 1) : -1;
            }

            RefreshUI();
        }

        private void UpdateNearestPickup()
        {
            _nearestPickup = null;
            if (playerTransform == null) return;

            float bestDist = 3.0f;
            for (int i = _pickups.Count - 1; i >= 0; i--)
            {
                WorldPickup p = _pickups[i];
                if (p == null || !p.gameObject.activeInHierarchy)
                {
                    _pickups.RemoveAt(i);
                    continue;
                }

                float d = Vector3.Distance(playerTransform.position, p.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    _nearestPickup = p;
                }
            }

            if (pickupPromptPanel != null)
            {
                pickupPromptPanel.SetActive(_nearestPickup != null);
            }
            if (_nearestPickup != null && pickupPromptText != null)
            {
                pickupPromptText.text = $"[F] Pulutin ang {_nearestPickup.ItemName}";
            }
        }

        private void CollectPickup(WorldPickup pickup)
        {
            if (pickup == null) return;

            if (AddItem(pickup.ItemName, pickup.Category, pickup.Description, 1, pickup.ItemPrefab, pickup.IsEquippable))
            {
                _pickups.Remove(pickup);
                Destroy(pickup.gameObject);
                if (pickupPromptPanel != null) pickupPromptPanel.SetActive(false);
                FirstPersonViewModel vm = playerTransform != null ? playerTransform.GetComponentInChildren<FirstPersonViewModel>() : null;
                if (vm != null) vm.TriggerUseOrPickup();
            }
        }

        public void RefreshUI()
        {
            int maxSlots = slotButtons != null ? slotButtons.Length : 12;
            PosporoManager pm = GetComponent<PosporoManager>();
            if (pm != null && posporoCountText != null)
            {
                SpiderInstance active = pm.GetActiveSpider();
                if (hudCountText != null) hudCountText.text = $"[B] Bag ({_items.Count}/{maxSlots})";
                if (hudEquippedText != null) hudEquippedText.text = _equippedItemName;
                posporoCountText.text = $"[P] Posporo ({pm.RosterCount}/{pm.BoxCapacity})";
                if (posporoDetailText != null)
                {
                    posporoDetailText.text = $"{pm.Barya} Barya • Lv.{active.level}";
                }
            }
            else
            {
                if (hudCountText != null) hudCountText.text = $"[B] Bag ({_items.Count}/{maxSlots})";
                if (hudEquippedText != null) hudEquippedText.text = $"Hawakan: {_equippedItemName}";
            }

            for (int i = 0; i < maxSlots; i++)
            {
                bool hasItem = i < _items.Count;
                bool isSelected = i == _selectedSlot;

                if (slotButtons != null && i < slotButtons.Length && slotButtons[i] != null)
                {
                    Image bg = slotButtons[i].GetComponent<Image>();
                    if (bg != null)
                    {
                        bg.color = isSelected
                            ? new Color(0.08f, 0.22f, 0.18f, 1f)
                            : (hasItem ? new Color(0.11f, 0.16f, 0.25f, 1f) : new Color(0.06f, 0.09f, 0.14f, 0.92f));
                    }

                    Outline slotOutline = slotButtons[i].GetComponent<Outline>();
                    if (slotOutline != null)
                    {
                        slotOutline.effectColor = isSelected
                            ? new Color(0.28f, 0.92f, 0.58f, 1f)
                            : (hasItem ? new Color(0.38f, 0.54f, 0.78f, 0.88f) : new Color(0.22f, 0.28f, 0.38f, 0.65f));
                        slotOutline.effectDistance = isSelected ? new Vector2(2.2f, -2.2f) : new Vector2(1.4f, -1.4f);
                    }
                }

                if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null)
                {
                    slotIcons[i].enabled = hasItem;
                    if (hasItem)
                    {
                        slotIcons[i].sprite = HudIconFactory.GetItemIcon(_items[i].itemName);
                    }
                }

                if (slotNameTexts != null && i < slotNameTexts.Length && slotNameTexts[i] != null)
                {
                    slotNameTexts[i].text = hasItem ? _items[i].itemName : "Bakante";
                    slotNameTexts[i].color = hasItem ? Color.white : new Color(0.56f, 0.64f, 0.76f, 0.75f);
                }

                if (slotCountTexts != null && i < slotCountTexts.Length && slotCountTexts[i] != null)
                {
                    slotCountTexts[i].text = hasItem ? $"x{_items[i].count}" : "";
                }
            }

            bool validSelection = _selectedSlot >= 0 && _selectedSlot < _items.Count;
            if (detailIconImage != null)
            {
                detailIconImage.enabled = validSelection;
                if (validSelection)
                {
                    detailIconImage.sprite = HudIconFactory.GetItemIcon(_items[_selectedSlot].itemName);
                }
            }
            if (detailTitleText != null)
            {
                detailTitleText.text = validSelection ? $"{_items[_selectedSlot].itemName} ({_items[_selectedSlot].category})" : "Pumili ng Gamit";
            }
            if (detailDescText != null)
            {
                detailDescText.text = validSelection ? _items[_selectedSlot].description : "Pindutin ang kahon upang siyasatin, isuot, gamitin, o itapon.";
            }
            if (useEquipButton != null) useEquipButton.interactable = validSelection;
            if (dropButton != null) dropButton.interactable = validSelection;
            if (useEquipButtonText != null && validSelection)
            {
                InventoryItem sel = _items[_selectedSlot];
                if (sel.isEquippable)
                {
                    useEquipButtonText.text = _equippedItemName == sel.itemName ? "ALISIN" : "ISUOT";
                }
                else
                {
                    useEquipButtonText.text = "GAMITIN";
                }
            }

            if (hotbarIcons != null)
            {
                for (int i = 0; i < hotbarIcons.Length; i++)
                {
                    bool has = i < _items.Count;
                    if (hotbarIcons[i] != null)
                    {
                        hotbarIcons[i].enabled = has;
                        if (has) hotbarIcons[i].sprite = HudIconFactory.GetItemIcon(_items[i].itemName);
                    }
                    if (hotbarCountTexts != null && i < hotbarCountTexts.Length && hotbarCountTexts[i] != null)
                    {
                        hotbarCountTexts[i].text = has && _items[i].count > 1 ? _items[i].count.ToString() : "";
                    }
                    if (hotbarOutlines != null && i < hotbarOutlines.Length && hotbarOutlines[i] != null)
                    {
                        bool isEq = has && _items[i].itemName == _equippedItemName;
                        hotbarOutlines[i].effectColor = isEq
                            ? new Color(1f, 0.80f, 0.28f, 1f)
                            : new Color(1f, 1f, 1f, 0.20f);
                    }
                }
            }
        }
    }
}
