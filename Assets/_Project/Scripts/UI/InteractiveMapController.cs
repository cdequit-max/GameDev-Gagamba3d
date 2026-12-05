using System.Collections.Generic;
using Project.Audio;
using Project.Gagamba;
using Project.Inventory;
using Project.NPC;
using Project.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>
    /// Full-screen transparent overlay directly over the top-down FullMapCamera with live markers, zoom/pan, and click-to-navigate waypoints.
    /// </summary>
    public class InteractiveMapController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform cameraRig;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Camera fullMapCamera;
        [SerializeField] private GameplayHudController gameplayHud;
        [SerializeField] private Vector3 boundsMin = new Vector3(-80f, 0f, -80f);
        [SerializeField] private Vector3 boundsMax = new Vector3(80f, 30f, 80f);

        [Header("Full-Screen Overlay UI")]
        [SerializeField] private GameObject mapModal;
        [SerializeField] private RectTransform topBarRect;
        [SerializeField] private RectTransform bottomBarRect;
        [SerializeField] private RectTransform markersContainer;
        [SerializeField] private RectTransform playerMarkerRect;
        [SerializeField] private RectTransform waypointMarkerRect;
        [SerializeField] private TextMeshProUGUI mapInfoText;
        [SerializeField] private Button zoomInButton;
        [SerializeField] private Button zoomOutButton;
        [SerializeField] private Button resetZoomButton;
        [SerializeField] private Button clearWaypointButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Sprite dotSprite;

        private bool _isOpen;
        private bool _hasWaypoint;
        private Vector3 _waypointWorldPos;
        private float _defaultOrthoSize = 60f;
        private Vector3 _defaultCenter;

        private WildSpiderSpot[] _spiders;
        private NpcDialogue[] _npcs;
        private GagambaShopStall[] _shops;
        private readonly List<RectTransform> _spiderMarkers = new List<RectTransform>();
        private readonly List<RectTransform> _npcMarkers = new List<RectTransform>();
        private readonly List<RectTransform> _shopMarkers = new List<RectTransform>();

        public bool IsOpen => _isOpen;
        public bool HasWaypoint => _hasWaypoint;
        public Vector3 WaypointWorldPos => _waypointWorldPos;

        public void SetMapBounds(Vector3 min, Vector3 max)
        {
            boundsMin = min;
            boundsMax = max;
        }

        private void Awake()
        {
            if (mapModal != null) mapModal.SetActive(false);
            if (fullMapCamera != null)
            {
                fullMapCamera.targetTexture = null;
                fullMapCamera.enabled = false;
                _defaultOrthoSize = Mathf.Max(20f, fullMapCamera.orthographicSize);
                _defaultCenter = fullMapCamera.transform.position;
            }
        }

        private void Start()
        {
            _spiders = Object.FindObjectsByType<WildSpiderSpot>();
            _npcs = Object.FindObjectsByType<NpcDialogue>();
            _shops = Object.FindObjectsByType<GagambaShopStall>();
            if (playerCamera == null) playerCamera = Camera.main;
            if (gameplayHud == null) gameplayHud = GetComponent<GameplayHudController>();

            BuildEntityMarkers();
            BindButtons();
            if (waypointMarkerRect != null) waypointMarkerRect.gameObject.SetActive(false);
        }

        private void BindButtons()
        {
            if (zoomInButton != null) zoomInButton.onClick.AddListener(() => AdjustZoom(-12f));
            if (zoomOutButton != null) zoomOutButton.onClick.AddListener(() => AdjustZoom(12f));
            if (resetZoomButton != null) resetZoomButton.onClick.AddListener(ResetView);
            if (clearWaypointButton != null) clearWaypointButton.onClick.AddListener(ClearWaypoint);
            if (closeButton != null) closeButton.onClick.AddListener(CloseMap);
        }

        private void BuildEntityMarkers()
        {
            if (markersContainer == null) return;

            if (_spiders != null)
            {
                for (int i = 0; i < _spiders.Length; i++)
                {
                    SpiderSpeciesData sp = GagambaCatalog.GetSpecies(_spiders[i].SpeciesId);
                    float sz = sp.isKing ? 18f : 12f;
                    Color col = sp.isKing ? new Color(0.98f, 0.78f, 0.12f, 1f) : new Color(0.18f, 0.88f, 0.44f, 1f);
                    _spiderMarkers.Add(CreateMarker($"SpiderPin_{i}", col, sz));
                }
            }

            if (_npcs != null)
            {
                for (int i = 0; i < _npcs.Length; i++)
                {
                    bool isMerch = _npcs[i].IsMerchant;
                    Color col = isMerch ? new Color(0.96f, 0.54f, 0.14f, 1f) : new Color(0.24f, 0.68f, 1.0f, 1f);
                    _npcMarkers.Add(CreateMarker($"NpcPin_{i}", col, 11f));
                }
            }

            if (_shops != null)
            {
                for (int i = 0; i < _shops.Length; i++)
                {
                    _shopMarkers.Add(CreateMarker($"ShopPin_{i}", new Color(1.0f, 0.72f, 0.14f, 1f), 18f));
                }
            }

            if (playerMarkerRect != null) playerMarkerRect.SetAsLastSibling();
            if (waypointMarkerRect != null) waypointMarkerRect.SetAsLastSibling();
        }

        private RectTransform CreateMarker(string markerName, Color color, float size)
        {
            GameObject go = new GameObject(markerName);
            go.transform.SetParent(markersContainer, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);

            Image img = go.AddComponent<Image>();
            img.sprite = dotSprite;
            img.color = color;
            img.raycastTarget = false;

            Outline o = go.AddComponent<Outline>();
            o.effectColor = new Color(0.06f, 0.08f, 0.12f, 0.98f);
            o.effectDistance = new Vector2(1.4f, -1.4f);
            return rt;
        }

        private void Update()
        {
            if (Time.timeScale == 0f || IsMainMenuActive())
            {
                if (_isOpen) CloseMap();
                return;
            }

            if (_hasWaypoint && playerTransform != null)
            {
                Vector3 a = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
                Vector3 b = new Vector3(_waypointWorldPos.x, 0f, _waypointWorldPos.z);
                if (Vector3.Distance(a, b) < 4.5f)
                {
                    ClearWaypoint();
                    PosporoManager pm = GetComponent<PosporoManager>();
                    if (pm != null) pm.ShowToast("Nakarating ka na sa iyong destinasyon!");
                }
            }

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
                SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
                bool busy = (duelMgr != null && duelMgr.IsInDuel) || (catchUi != null && catchUi.IsCatching);

                if (!busy && kb.mKey.wasPressedThisFrame)
                {
                    ToggleMap();
                    return;
                }

                if (_isOpen && kb.escapeKey.wasPressedThisFrame)
                {
                    CloseMap();
                    return;
                }
            }

            if (!_isOpen) return;

            HandlePanAndZoom();
            HandleMapClick();
            UpdateMarkers();
        }

        public void ToggleMap()
        {
            if (_isOpen) CloseMap();
            else OpenMap();
        }

        public void OpenMap()
        {
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            if ((duelMgr != null && duelMgr.IsInDuel) || (catchUi != null && catchUi.IsCatching)) return;

            BackpackManager bm = GetComponent<BackpackManager>();
            if (bm != null && bm.IsOpen) bm.CloseBackpack();
            PosporoManager pm = GetComponent<PosporoManager>();
            if (pm != null && pm.IsOpen) pm.ClosePosporo();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) lbMgr.CloseLeaderboard();

            if (playerCamera == null && playerTransform != null)
            {
                playerCamera = playerTransform.GetComponentInChildren<Camera>();
            }
            if (playerCamera != null) playerCamera.enabled = false;
            if (gameplayHud != null) gameplayHud.SetVisible(false);

            _isOpen = true;
            if (fullMapCamera != null)
            {
                fullMapCamera.targetTexture = null;
                fullMapCamera.depth = 10f;
                fullMapCamera.enabled = true;
            }
            if (mapModal != null)
            {
                mapModal.SetActive(true);
                if (topBarRect != null) UiPanelAnimator.PlaySlideDown(topBarRect.gameObject, 0.22f, 22f);
                if (bottomBarRect != null) UiPanelAnimator.PlayOpen(bottomBarRect.gameObject, 0.22f, -22f);
            }
            if (playerController != null) playerController.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GameAudioManager.Instance?.PlayUiClick();
            UpdateInfoLabel();
            UpdateMarkers();
        }

        public void CloseMap()
        {
            if (!_isOpen) return;
            _isOpen = false;
            if (fullMapCamera != null) fullMapCamera.enabled = false;
            if (playerCamera != null) playerCamera.enabled = true;
            if (mapModal != null) mapModal.SetActive(false);

            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            bool isCatching = catchUi != null && catchUi.IsCatching;
            if (!IsMainMenuActive() && !otherOpen && !isCatching)
            {
                if (gameplayHud != null) gameplayHud.SetVisible(true);
                if (playerController != null && Time.timeScale > 0f)
                {
                    playerController.enabled = true;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
        }

        public void ClearWaypoint()
        {
            _hasWaypoint = false;
            if (waypointMarkerRect != null) waypointMarkerRect.gameObject.SetActive(false);
            UpdateInfoLabel();
        }

        private void AdjustZoom(float delta)
        {
            if (fullMapCamera == null) return;
            float maxOrtho = Mathf.Max(_defaultOrthoSize * 1.15f, 45f);
            fullMapCamera.orthographicSize = Mathf.Clamp(fullMapCamera.orthographicSize + delta, 16f, maxOrtho);
        }

        private void ResetView()
        {
            if (fullMapCamera == null) return;
            fullMapCamera.orthographicSize = _defaultOrthoSize;
            fullMapCamera.transform.position = _defaultCenter;
        }

        private void HandlePanAndZoom()
        {
            if (fullMapCamera == null) return;

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    AdjustZoom(-Mathf.Sign(scroll) * 6f);
                }

                if (mouse.rightButton.isPressed || mouse.middleButton.isPressed)
                {
                    Vector2 delta = mouse.delta.ReadValue();
                    float worldPerPixel = (fullMapCamera.orthographicSize * 2f) / Mathf.Max(200f, Screen.height);
                    Vector3 pos = fullMapCamera.transform.position - new Vector3(delta.x * worldPerPixel, 0f, delta.y * worldPerPixel);
                    pos.x = Mathf.Clamp(pos.x, boundsMin.x, boundsMax.x);
                    pos.z = Mathf.Clamp(pos.z, boundsMin.z, boundsMax.z);
                    fullMapCamera.transform.position = pos;
                }
            }

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                Vector3 move = Vector3.zero;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.z += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.z -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;

                if (move.sqrMagnitude > 0.01f)
                {
                    float speed = fullMapCamera.orthographicSize * 1.1f;
                    Vector3 pos = fullMapCamera.transform.position + move.normalized * (speed * Time.deltaTime);
                    pos.x = Mathf.Clamp(pos.x, boundsMin.x, boundsMax.x);
                    pos.z = Mathf.Clamp(pos.z, boundsMin.z, boundsMax.z);
                    fullMapCamera.transform.position = pos;
                }
            }
        }

        private void HandleMapClick()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
            if (fullMapCamera == null) return;

            Vector2 screenPos = mouse.position.ReadValue();
            if (topBarRect != null && RectTransformUtility.RectangleContainsScreenPoint(topBarRect, screenPos, null)) return;
            if (bottomBarRect != null && RectTransformUtility.RectangleContainsScreenPoint(bottomBarRect, screenPos, null)) return;

            float wy = playerTransform != null ? playerTransform.position.y : 0f;
            float depth = Mathf.Max(1f, fullMapCamera.transform.position.y - wy);
            Vector3 worldPt = fullMapCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));

            float wx = Mathf.Clamp(worldPt.x, boundsMin.x, boundsMax.x);
            float wz = Mathf.Clamp(worldPt.z, boundsMin.z, boundsMax.z);

            _hasWaypoint = true;
            _waypointWorldPos = new Vector3(wx, wy, wz);
            GameAudioManager.Instance?.PlayUiClick();
            UpdateInfoLabel();
            UpdateMarkers();
        }

        private void UpdateInfoLabel()
        {
            if (mapInfoText == null) return;
            if (!_hasWaypoint || playerTransform == null)
            {
                mapInfoText.text = "Pindutin kahit saan sa mapa upang magtakda ng gabay (Navigation).";
                return;
            }

            Vector3 a = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
            Vector3 b = new Vector3(_waypointWorldPos.x, 0f, _waypointWorldPos.z);
            int dist = Mathf.RoundToInt(Vector3.Distance(a, b));
            mapInfoText.text = $"Gabay itinakda ({dist}m) • Sundan ang palaso sa itaas pagbalik!";
        }

        private void UpdateMarkers()
        {
            if (fullMapCamera == null || markersContainer == null) return;

            if (playerTransform != null && playerMarkerRect != null)
            {
                PositionMarker(playerMarkerRect, playerTransform.position);
                if (cameraRig != null)
                {
                    playerMarkerRect.localRotation = Quaternion.Euler(0f, 0f, -cameraRig.eulerAngles.y);
                }
            }

            if (waypointMarkerRect != null)
            {
                if (_hasWaypoint)
                {
                    bool visible = PositionMarker(waypointMarkerRect, _waypointWorldPos);
                    waypointMarkerRect.gameObject.SetActive(visible);
                    float pulse = 1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.18f;
                    waypointMarkerRect.localScale = Vector3.one * pulse;
                }
                else
                {
                    waypointMarkerRect.gameObject.SetActive(false);
                }
            }

            if (_spiders != null)
            {
                for (int i = 0; i < _spiders.Length && i < _spiderMarkers.Count; i++)
                {
                    WildSpiderSpot spot = _spiders[i];
                    if (spot == null || !spot.IsActive)
                    {
                        _spiderMarkers[i].gameObject.SetActive(false);
                        continue;
                    }
                    PositionMarker(_spiderMarkers[i], spot.transform.position);
                }
            }

            if (_npcs != null)
            {
                for (int i = 0; i < _npcs.Length && i < _npcMarkers.Count; i++)
                {
                    NpcDialogue npc = _npcs[i];
                    if (npc == null)
                    {
                        _npcMarkers[i].gameObject.SetActive(false);
                        continue;
                    }
                    PositionMarker(_npcMarkers[i], npc.transform.position);
                }
            }

            if (_shops != null)
            {
                for (int i = 0; i < _shops.Length && i < _shopMarkers.Count; i++)
                {
                    GagambaShopStall shop = _shops[i];
                    if (shop == null || !shop.gameObject.activeInHierarchy)
                    {
                        _shopMarkers[i].gameObject.SetActive(false);
                        continue;
                    }
                    PositionMarker(_shopMarkers[i], shop.transform.position);
                }
            }
        }

        private bool PositionMarker(RectTransform marker, Vector3 worldPos)
        {
            Vector3 screenPos = fullMapCamera.WorldToScreenPoint(worldPos);
            bool onScreen = screenPos.z > 0.1f
                && screenPos.x >= 0f && screenPos.x <= Screen.width
                && screenPos.y >= 0f && screenPos.y <= Screen.height;

            marker.gameObject.SetActive(onScreen);
            if (onScreen && RectTransformUtility.ScreenPointToLocalPointInRectangle(markersContainer, screenPos, null, out Vector2 localPt))
            {
                marker.anchoredPosition = localPt;
            }
            return onScreen;
        }

        private bool IsMainMenuActive()
        {
            Transform menuPanel = transform.Find("MenuPanel");
            return menuPanel != null && menuPanel.gameObject.activeSelf;
        }
    }
}
