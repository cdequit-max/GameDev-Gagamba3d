using System;
using Project.Gagamba;
using Project.Inventory;
using Project.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Serializable]
        public struct CharacterOption
        {
            public string displayName;
            public string roleTag;
            public string description;
            public GameObject characterPrefab;
            public Button selectButton;
            public Outline selectionOutline;
            public Transform previewModel;
            public Camera previewCamera;
            public RawImage previewImage;
        }

        [Header("Menu Panels")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject previewStage;
        [SerializeField] private GameplayHudController gameplayHud;

        [Header("Buttons & Labels")]
        [SerializeField] private TMP_InputField playerNameInput;
        [SerializeField] private Button playButton;
        [SerializeField] private Button mainMenuQuitButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button changeCharacterButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private TextMeshProUGUI selectedCharacterLabel;
        [SerializeField] private CharacterOption[] characterOptions;

        [Header("Player References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Transform playerRoot;
        [SerializeField] private Transform cameraRig;
        [SerializeField] private string viewModelLayerName = "ViewModel";

        [Header("Main Menu Guide")]
        [SerializeField] private GameObject guidePanel;
        [SerializeField] private CanvasGroup guideCanvasGroup;
        [SerializeField] private RectTransform guideProgressFill;
        [SerializeField] private Button guideDismissButton;

        public static bool IsGameStarted { get; private set; }

        private int _selectedIndex;
        private bool _inGame;
        private bool _isPaused;
        private Sprite _roundedSprite;
        private readonly System.Collections.Generic.List<RenderTexture> _previewRTs = new System.Collections.Generic.List<RenderTexture>();
        private Quaternion[] _previewBaseRots;
        private float _guideElapsed;
        private bool _guideRunning;
        private Vector2 _guideBasePos;
        private bool _hasGuideBasePos;

        private Transform _dialoguePanelTr;
        private Transform _duelResultModalTr;
        private int _lastSubOverlayFrame = -10;

        private void Awake()
        {
            IsGameStarted = false;
            _roundedSprite = CreateRoundedSprite(32, 10);
            ApplyRoundedSprites();
            _dialoguePanelTr = transform.Find("DialoguePanel");
            _duelResultModalTr = transform.Find("DuelResultModal");
            DiscoverGuideReferences();
        }

        private void DiscoverGuideReferences()
        {
            if (menuPanel == null) return;
            if (guidePanel == null)
            {
                Transform gp = menuPanel.transform.Find("MainMenuGuide");
                if (gp != null) guidePanel = gp.gameObject;
            }
            if (guidePanel != null)
            {
                if (guideCanvasGroup == null)
                {
                    guideCanvasGroup = guidePanel.GetComponent<CanvasGroup>();
                    if (guideCanvasGroup == null) guideCanvasGroup = guidePanel.AddComponent<CanvasGroup>();
                }
                if (guideProgressFill == null)
                {
                    Transform fillTr = guidePanel.transform.Find("GuideProgressBg/GuideProgressFill");
                    if (fillTr != null) guideProgressFill = fillTr.GetComponent<RectTransform>();
                }
                if (guideDismissButton == null)
                {
                    guideDismissButton = guidePanel.GetComponent<Button>();
                }
                RectTransform rt = guidePanel.GetComponent<RectTransform>();
                if (rt != null && !_hasGuideBasePos)
                {
                    _guideBasePos = rt.anchoredPosition;
                    _hasGuideBasePos = true;
                }
            }
        }

        private void LateUpdate()
        {
            if (IsAnySubOverlayOpen())
            {
                _lastSubOverlayFrame = Time.frameCount;
            }
            EnforceCursorForOpenPanels();
        }

        private bool IsAnySubOverlayOpen()
        {
            BackpackManager backpack = GetComponent<BackpackManager>();
            if (backpack != null && backpack.IsOpen) return true;
            PosporoManager posporo = GetComponent<PosporoManager>();
            if (posporo != null && posporo.IsOpen) return true;
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) return true;
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) return true;
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            if (catchUi != null && catchUi.IsCatching) return true;
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            if (duelMgr != null && duelMgr.IsInDuel) return true;
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) return true;
            Project.NPC.NpcInteractionManager npcMgr = GetComponent<Project.NPC.NpcInteractionManager>();
            if (npcMgr != null && npcMgr.IsDialogueOpen) return true;
            if (_dialoguePanelTr != null && _dialoguePanelTr.gameObject.activeSelf) return true;
            if (_duelResultModalTr != null && _duelResultModalTr.gameObject.activeSelf) return true;
            return false;
        }

        public bool IsAnyInteractivePanelOpen()
        {
            if (menuPanel != null && menuPanel.activeSelf) return true;
            if (pausePanel != null && pausePanel.activeSelf) return true;
            if (_dialoguePanelTr != null && _dialoguePanelTr.gameObject.activeSelf) return true;
            if (_duelResultModalTr != null && _duelResultModalTr.gameObject.activeSelf) return true;

            BackpackManager backpack = GetComponent<BackpackManager>();
            if (backpack != null && backpack.IsOpen) return true;
            PosporoManager posporo = GetComponent<PosporoManager>();
            if (posporo != null && posporo.IsOpen) return true;
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) return true;
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) return true;
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            if (duelMgr != null && duelMgr.IsInDuel) return true;
            LeaderboardManager lbMgr = GetComponent<LeaderboardManager>();
            if (lbMgr != null && lbMgr.IsOpen) return true;
            return false;
        }

        private void EnforceCursorForOpenPanels()
        {
            if (!IsAnyInteractivePanelOpen()) return;

            if (playerController != null && playerController.enabled)
            {
                playerController.enabled = false;
            }
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            if (!Cursor.visible)
            {
                Cursor.visible = true;
            }
        }

        private void Start()
        {
            InitPreviewTextures();
            CachePreviewRotations();
            BindButtons();
            ShowMainMenu();
        }

        private void CachePreviewRotations()
        {
            if (characterOptions == null) return;
            _previewBaseRots = new Quaternion[characterOptions.Length];
            for (int i = 0; i < characterOptions.Length; i++)
            {
                if (characterOptions[i].previewModel != null)
                {
                    characterOptions[i].previewModel.localRotation = Quaternion.identity;
                    _previewBaseRots[i] = Quaternion.identity;
                }
                else
                {
                    _previewBaseRots[i] = Quaternion.identity;
                }
            }
        }

        private void Update()
        {
            RotateSelectedPreview();
            UpdateMenuGuide(Time.unscaledDeltaTime);

            if (!_inGame)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                if (IsAnySubOverlayOpen() || Time.frameCount - _lastSubOverlayFrame <= 1)
                {
                    return;
                }

                if (_isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }

        private void ApplyRoundedSprites()
        {
            if (_roundedSprite == null) return;

            Image[] images = GetComponentsInChildren<Image>(true);
            foreach (Image img in images)
            {
                if (img == null || img.sprite != null) continue;
                RectTransform rt = img.rectTransform;
                if (rt != null && (rt.rect.width > 0f && rt.rect.width < 18f || rt.rect.height > 0f && rt.rect.height < 18f))
                {
                    continue;
                }
                if (img.gameObject.name == "MenuPanel"
                    || img.gameObject.name == "PausePanel"
                    || img.gameObject.name == "PlayerStatusPanel"
                    || img.gameObject.name == "AvatarFrame"
                    || img.gameObject.name == "LevelBadge"
                    || img.gameObject.name == "BaryaHudPanel"
                    || img.gameObject.name == "BaryaAccent"
                    || img.gameObject.name == "AccentLine"
                    || img.gameObject.name == "HealthFill"
                    || img.gameObject.name == "HealthBarBg"
                    || img.gameObject.name == "StaminaFill"
                    || img.gameObject.name == "StaminaBarBg"
                    || img.gameObject.name == "ResistanceBar"
                    || img.gameObject.name == "ResistanceBar_Bg"
                    || img.gameObject.name == "PlayerMiniHpBar"
                    || img.gameObject.name == "PlayerMiniHpBar_Bg"
                    || img.gameObject.name == "DamageFlashOverlay"
                    || img.gameObject.name == "HpBar"
                    || img.gameObject.name == "HpBar_Bg"
                    || img.gameObject.name == "GripBar"
                    || img.gameObject.name == "GripBar_Bg"
                    || img.gameObject.name == "BalanceTrack"
                    || img.gameObject.name == "SafeZone"
                    || img.gameObject.name == "MinimapFrame"
                    || img.gameObject.name == "MinimapMask"
                    || img.gameObject.name == "MapViewport"
                    || img.gameObject.name == "MapPlayerMarker"
                    || img.gameObject.name == "MapWaypointMarker"
                    || img.gameObject.name == "XpBar_Bg"
                    || img.gameObject.name == "XpFill"
                    || img.gameObject.name == "MiniHpFill"
                    || img.gameObject.name == "MiniHpBar_Bg"
                    || img.gameObject.name == "StatAccent"
                    || img.gameObject.name == "AuraGlow"
                    || img.gameObject.name == "Viewport"
                    || img.gameObject.name == "CompassPanel"
                    || img.gameObject.name == "SpiderIndicatorPanel"
                    || img.gameObject.name == "TopAccentBar"
                    || img.gameObject.name == "CardAccent"
                    || img.gameObject.name == "GuideProgressBg"
                    || img.gameObject.name == "GuideProgressFill"
                    || img.gameObject.name == "IconGlow"
                    || img.gameObject.name == "HeaderDivider"
                    || img.gameObject.name == "CardSheen"
                    || img.gameObject.name == "SheenMask"
                    || img.gameObject.name == "OrbitRing"
                    || img.gameObject.name == "RarityDot"
                    || img.gameObject.name == "StatBar_Bg"
                    || img.gameObject.name == "StatBarFill"
                    || img.gameObject.name == "HpTrail"
                    || img.gameObject.name == "BalancePin"
                    || img.gameObject.name == "OrbBody"
                    || img.gameObject.name == "InnerRing"
                    || img.gameObject.name == "CooldownOverlay"
                    || img.gameObject.name == "CooldownRing"
                    || img.gameObject.name == "ReadyFlashRing"
                    || img.gameObject.name == "SkillIcon"
                    || img.gameObject.name == "OuterGlow"
                    || img.gameObject.name == "VsBadge"
                    || img.gameObject.name.StartsWith("Icon"))
                {
                    continue;
                }

                img.sprite = _roundedSprite;
                img.type = Image.Type.Sliced;
            }
        }

        private static Sprite CreateRoundedSprite(int size, int radius)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = Mathf.Max(0, Mathf.Max(radius - x, x - (size - 1 - radius)));
                    int dy = Mathf.Max(0, Mathf.Max(radius - y, y - (size - 1 - radius)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius + 0.5f - dist);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            return Sprite.Create(
                tex,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        private void InitPreviewTextures()
        {
            ReleasePreviewTextures();
            if (characterOptions == null) return;

            for (int i = 0; i < characterOptions.Length; i++)
            {
                Camera cam = characterOptions[i].previewCamera;
                RawImage img = characterOptions[i].previewImage;
                if (cam == null || img == null) continue;

                RenderTexture rt = new RenderTexture(320, 400, 16, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                img.texture = rt;
                _previewRTs.Add(rt);
            }
        }

        private void OnDestroy()
        {
            ReleasePreviewTextures();
        }

        private void ReleasePreviewTextures()
        {
            if (characterOptions != null)
            {
                for (int i = 0; i < characterOptions.Length; i++)
                {
                    if (characterOptions[i].previewCamera != null) characterOptions[i].previewCamera.targetTexture = null;
                    if (characterOptions[i].previewImage != null) characterOptions[i].previewImage.texture = null;
                }
            }
            for (int i = 0; i < _previewRTs.Count; i++)
            {
                if (_previewRTs[i] != null)
                {
                    _previewRTs[i].Release();
                    Destroy(_previewRTs[i]);
                }
            }
            _previewRTs.Clear();
        }

        private void BindButtons()
        {
            if (characterOptions != null)
            {
                for (int i = 0; i < characterOptions.Length; i++)
                {
                    int index = i;
                    Button btn = characterOptions[i].selectButton;
                    if (btn != null)
                    {
                        btn.onClick.AddListener(() => SelectCharacter(index));
                    }
                }
            }

            if (playButton != null)
            {
                playButton.onClick.AddListener(StartGame);
                TextMeshProUGUI playTxt = playButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (playTxt != null) playTxt.text = "MAGSIMULA";
            }
            if (guideDismissButton != null)
            {
                guideDismissButton.onClick.AddListener(DismissMenuGuide);
            }
            if (mainMenuQuitButton != null) mainMenuQuitButton.onClick.AddListener(QuitGame);
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
            if (changeCharacterButton != null) changeCharacterButton.onClick.AddListener(ShowMainMenu);
            if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        }

        private void RotateSelectedPreview()
        {
            if (_inGame || characterOptions == null)
            {
                return;
            }

            for (int i = 0; i < characterOptions.Length; i++)
            {
                Transform preview = characterOptions[i].previewModel;
                if (preview != null && _previewBaseRots != null && i < _previewBaseRots.Length)
                {
                    if (i == _selectedIndex)
                    {
                        Quaternion swayTarget = _previewBaseRots[i] * Quaternion.Euler(0f, Mathf.Sin(Time.unscaledTime * 1.45f) * 16f, 0f);
                        preview.localRotation = Quaternion.Slerp(preview.localRotation, swayTarget, Time.unscaledDeltaTime * 8f);
                    }
                    else
                    {
                        preview.localRotation = Quaternion.Slerp(preview.localRotation, _previewBaseRots[i], Time.unscaledDeltaTime * 8f);
                    }
                }

                Button btn = characterOptions[i].selectButton;
                if (btn != null)
                {
                    Vector3 targetScale = (i == _selectedIndex) ? Vector3.one * 1.05f : Vector3.one;
                    btn.transform.localScale = Vector3.Lerp(btn.transform.localScale, targetScale, Time.unscaledDeltaTime * 12f);
                }
            }
        }

        public void ShowMainMenu()
        {
            DiscoverGuideReferences();
            _inGame = false;
            _isPaused = false;
            IsGameStarted = false;
            Time.timeScale = 0f;

            PosporoManager pm = GetComponent<PosporoManager>();
            if (pm != null) pm.HideToastImmediate();

            if (playerController != null) playerController.enabled = false;
            if (menuPanel != null)
            {
                menuPanel.SetActive(true);
                UiPanelAnimator.PlayOpen(menuPanel, 0.24f, 0f);
                if (characterOptions != null && characterOptions.Length > 0)
                {
                    var cardGos = new GameObject[characterOptions.Length];
                    for (int i = 0; i < characterOptions.Length; i++)
                    {
                        Button b = characterOptions[i].selectButton;
                        if (b != null)
                        {
                            cardGos[i] = b.gameObject;
                            UiCardJuice.Attach(b.gameObject, 1.04f, true);
                        }
                    }
                    UiPanelAnimator.PlayStaggered(cardGos, 0.05f, 0.055f, 0.30f, -32f);
                }
            }
            if (pausePanel != null) pausePanel.SetActive(false);
            if (previewStage != null) previewStage.SetActive(true);
            if (gameplayHud != null) gameplayHud.SetVisible(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SelectCharacter(_selectedIndex);
            StartMenuGuide();
        }

        private void StartMenuGuide()
        {
            if (guidePanel == null) return;
            guidePanel.SetActive(true);
            guidePanel.transform.SetAsLastSibling();
            _guideElapsed = 0f;
            _guideRunning = true;
            if (guideCanvasGroup != null) guideCanvasGroup.alpha = 0f;
            if (guideProgressFill != null) guideProgressFill.anchorMax = Vector2.one;
            RectTransform rt = guidePanel.GetComponent<RectTransform>();
            if (rt != null && _hasGuideBasePos)
            {
                rt.anchoredPosition = _guideBasePos + new Vector2(0f, 18f);
            }
        }

        private void DismissMenuGuide()
        {
            if (!_guideRunning) return;
            const float holdEnd = 0.35f + 6.0f;
            if (_guideElapsed < holdEnd) _guideElapsed = holdEnd;
        }

        private void UpdateMenuGuide(float dt)
        {
            if (!_guideRunning || guidePanel == null) return;

            const float fadeInDur = 0.35f;
            const float holdDur = 6.0f;
            const float fadeOutDur = 0.60f;
            const float totalDur = fadeInDur + holdDur + fadeOutDur;

            _guideElapsed += dt;
            RectTransform rt = guidePanel.GetComponent<RectTransform>();

            if (_guideElapsed <= fadeInDur)
            {
                float t = Mathf.Clamp01(_guideElapsed / fadeInDur);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                if (guideCanvasGroup != null) guideCanvasGroup.alpha = ease;
                if (rt != null && _hasGuideBasePos)
                {
                    rt.anchoredPosition = _guideBasePos + new Vector2(0f, Mathf.Lerp(18f, 0f, ease));
                }
                if (guideProgressFill != null) guideProgressFill.anchorMax = Vector2.one;
            }
            else if (_guideElapsed <= fadeInDur + holdDur)
            {
                if (guideCanvasGroup != null) guideCanvasGroup.alpha = 1f;
                if (rt != null && _hasGuideBasePos) rt.anchoredPosition = _guideBasePos;
                if (guideProgressFill != null)
                {
                    float remain = 1f - Mathf.Clamp01((_guideElapsed - fadeInDur) / holdDur);
                    guideProgressFill.anchorMax = new Vector2(remain, 1f);
                }
            }
            else if (_guideElapsed < totalDur)
            {
                float t = Mathf.Clamp01((_guideElapsed - fadeInDur - holdDur) / fadeOutDur);
                float ease = t * t;
                if (guideCanvasGroup != null) guideCanvasGroup.alpha = 1f - ease;
                if (rt != null && _hasGuideBasePos)
                {
                    rt.anchoredPosition = _guideBasePos + new Vector2(0f, Mathf.Lerp(0f, 22f, ease));
                }
                if (guideProgressFill != null) guideProgressFill.anchorMax = new Vector2(0f, 1f);
            }
            else
            {
                _guideRunning = false;
                if (guideCanvasGroup != null) guideCanvasGroup.alpha = 0f;
                if (rt != null && _hasGuideBasePos) rt.anchoredPosition = _guideBasePos;
                guidePanel.SetActive(false);
            }
        }

        public void SelectCharacter(int index)
        {
            if (characterOptions == null || characterOptions.Length == 0)
            {
                return;
            }

            _selectedIndex = Mathf.Clamp(index, 0, characterOptions.Length - 1);

            for (int i = 0; i < characterOptions.Length; i++)
            {
                bool isSelected = i == _selectedIndex;
                Transform preview = characterOptions[i].previewModel;
                if (preview != null)
                {
                    CharacterPreviewPoser poser = preview.GetComponentInChildren<CharacterPreviewPoser>();
                    if (poser != null) poser.SetSelected(isSelected);
                }

                Button btn = characterOptions[i].selectButton;
                if (btn != null)
                {
                    Image bg = btn.GetComponent<Image>();
                    if (bg != null)
                    {
                        bg.color = isSelected
                            ? new Color(0.14f, 0.20f, 0.30f, 1f)
                            : new Color(0.08f, 0.11f, 0.17f, 0.96f);
                    }
                    Transform pFrame = btn.transform.Find("PreviewFrame");
                    if (pFrame != null)
                    {
                        Image pfImg = pFrame.GetComponent<Image>();
                        if (pfImg != null)
                        {
                            pfImg.color = isSelected
                                ? new Color(0.07f, 0.11f, 0.18f, 1f)
                                : new Color(0.05f, 0.07f, 0.11f, 1f);
                        }
                    }
                }

                Outline outline = characterOptions[i].selectionOutline;
                if (outline != null)
                {
                    outline.effectColor = isSelected
                        ? new Color(0.98f, 0.78f, 0.24f, 1f)
                        : new Color(0.26f, 0.33f, 0.45f, 0.72f);
                    outline.effectDistance = isSelected ? new Vector2(3.2f, -3.2f) : new Vector2(1.4f, -1.4f);
                }
            }

            if (selectedCharacterLabel != null)
            {
                CharacterOption opt = characterOptions[_selectedIndex];
                selectedCharacterLabel.text = $"{opt.displayName}  —  {opt.description}";
            }
        }

        public void StartGame()
        {
            ApplySelectedCharacter();

            _guideRunning = false;
            if (guidePanel != null) guidePanel.SetActive(false);

            IsGameStarted = true;
            _inGame = true;
            _isPaused = false;
            Time.timeScale = 1f;

            if (menuPanel != null) menuPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (previewStage != null) previewStage.SetActive(false);

            if (gameplayHud != null)
            {
                string enteredName = playerNameInput != null ? playerNameInput.text : "Juan";
                gameplayHud.SetPlayerName(enteredName);
                gameplayHud.SetVisible(true);
            }

            if (playerController != null)
            {
                playerController.enabled = true;
            }
        }

        public void PauseGame()
        {
            _isPaused = true;
            Time.timeScale = 0f;

            if (playerController != null) playerController.enabled = false;
            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
                Transform cardTr = pausePanel.transform.Find("PauseCard");
                if (cardTr != null)
                {
                    UiPanelAnimator.PlayOpen(cardTr.gameObject, 0.22f, -24f);
                    UiPanelAnimator.PlayStaggered(new[]
                    {
                        cardTr.Find("ResumeButton"),
                        cardTr.Find("ChangeCharacterButton"),
                        cardTr.Find("QuitButton")
                    }, 0.06f, 0.045f, 0.22f, -16f);
                }
                else
                {
                    UiPanelAnimator.PlayOpen(pausePanel);
                }
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ResumeGame()
        {
            _isPaused = false;
            Time.timeScale = 1f;

            if (pausePanel != null) pausePanel.SetActive(false);
            if (playerController != null) playerController.enabled = true;
        }

        public static void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ApplySelectedCharacter()
        {
            Transform parentTransform = playerRoot != null ? playerRoot : cameraRig;
            if (parentTransform == null || characterOptions == null || characterOptions.Length == 0)
            {
                return;
            }

            GameObject prefab = characterOptions[_selectedIndex].characterPrefab;
            if (prefab == null)
            {
                Debug.LogError("MainMenuController: Selected characterPrefab is null.", this);
                return;
            }

            Transform existing = parentTransform.Find("ViewModel");
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            GameObject viewModelObj = Instantiate(prefab, parentTransform);
            viewModelObj.name = "ViewModel";
            viewModelObj.transform.localPosition = new Vector3(0f, 0f, -0.12f);
            viewModelObj.transform.localRotation = Quaternion.identity;
            viewModelObj.transform.localScale = Vector3.one;

            int viewModelLayer = LayerMask.NameToLayer(viewModelLayerName);
            if (viewModelLayer >= 0)
            {
                SetLayerRecursively(viewModelObj.transform, viewModelLayer);
            }

            SkinnedMeshRenderer[] renderers = viewModelObj.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer smr in renderers)
            {
                if (smr == null) continue;
                smr.updateWhenOffscreen = true;
                if (smr.gameObject.name != "Body")
                {
                    smr.enabled = false;
                }
            }

            MeshRenderer[] meshRends = viewModelObj.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer mr in meshRends)
            {
                if (mr != null && !IsUnderTransformNamed(mr.transform, "RealisticHandsRoot"))
                {
                    mr.enabled = false;
                }
            }

            FirstPersonViewModel vm = viewModelObj.GetComponent<FirstPersonViewModel>();
            if (vm == null)
            {
                vm = viewModelObj.AddComponent<FirstPersonViewModel>();
            }
            vm.SetCameraRig(cameraRig);
            vm.EnsureHandsVisible();

            if (playerController != null)
            {
                playerController.SetViewModel(vm);
            }
        }

        private static bool IsUnderTransformNamed(Transform t, string targetName)
        {
            while (t != null)
            {
                if (t.name == targetName) return true;
                t = t.parent;
            }
            return false;
        }

        private static void SetLayerRecursively(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            foreach (Transform child in root)
            {
                SetLayerRecursively(child, layer);
            }
        }
    }
}
