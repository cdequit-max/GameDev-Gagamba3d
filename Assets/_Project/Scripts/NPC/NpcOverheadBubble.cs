using Project.Gagamba;
using Project.Inventory;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.NPC
{
    /// <summary>
    /// Displays an upright, auto-sized screen-space speech bubble smoothly anchored above the NPC's head.
    /// </summary>
    public class NpcOverheadBubble : MonoBehaviour
    {
        [SerializeField] private float heightOffset = 2.28f;
        [SerializeField] private float visibleDistance = 10.5f;
        [SerializeField] private string[] idlePhrases =
        {
            "Tara, laban sa tingting!",
            "May nakita akong Gagamba malapit sa mga puno!",
            "Ingat sa sapot ng gagamba!"
        };

        private static Sprite _pillSprite;
        private static RectTransform _bubblesLayer;

        private GameObject _bubbleRoot;
        private RectTransform _bubbleRect;
        private CanvasGroup _canvasGroup;
        private TextMeshProUGUI _nameLabel;
        private TextMeshProUGUI _label;
        private string _speakerName;
        private float _headWorldOffsetY = 2.15f;

        private Transform _playerTransform;
        private SteadyHandCatchUI _catchUi;
        private TingtingDuelManager _duelMgr;
        private InteractiveMapController _mapCtrl;
        private PosporoManager _posporoMgr;
        private GagambaShopManager _shopMgr;
        private BackpackManager _backpackMgr;
        private GameObject _menuPanel;
        private GameObject _pausePanel;
        private GameObject _dialoguePanel;

        private float _phraseTimer;
        private int _phraseIndex;

        public void Configure(string[] phrases, Transform player)
        {
            if (phrases != null && phrases.Length > 0)
            {
                idlePhrases = phrases;
            }
            _playerTransform = player;
        }

        private void Start()
        {
            if (_playerTransform == null)
            {
                GameObject p = GameObject.Find("Player");
                if (p != null) _playerTransform = p.transform;
            }

            NpcDialogue dlg = GetComponent<NpcDialogue>();
            if (dlg != null && !string.IsNullOrWhiteSpace(dlg.NpcName))
            {
                _speakerName = dlg.NpcName.Trim();
            }

            _headWorldOffsetY = ComputeHeadOffset();
            CacheUiControllers();
            BuildBubble();

            _phraseIndex = Random.Range(0, idlePhrases.Length);
            _phraseTimer = Random.Range(2f, 5f);
            UpdateText();
        }

        private void OnDestroy()
        {
            if (_bubbleRoot != null)
            {
                Destroy(_bubbleRoot);
            }
        }

        private float ComputeHeadOffset()
        {
            float maxY = float.MinValue;
            Renderer[] renderers = GetComponentsInChildren<Renderer>(false);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].enabled)
                {
                    maxY = Mathf.Max(maxY, renderers[i].bounds.max.y);
                }
            }

            if (maxY > float.MinValue + 1f)
            {
                float rel = Mathf.Clamp(maxY - transform.position.y, 1.05f, 2.20f);
                return rel + 0.24f;
            }

            return Mathf.Max(1.45f, heightOffset);
        }

        private void CacheUiControllers()
        {
            GameObject canvasObj = GameObject.Find("MainMenuCanvas");
            if (canvasObj == null) return;

            _catchUi = canvasObj.GetComponent<SteadyHandCatchUI>();
            _duelMgr = canvasObj.GetComponent<TingtingDuelManager>();
            _mapCtrl = canvasObj.GetComponent<InteractiveMapController>();
            _posporoMgr = canvasObj.GetComponent<PosporoManager>();
            _shopMgr = canvasObj.GetComponent<GagambaShopManager>();
            _backpackMgr = canvasObj.GetComponent<BackpackManager>();

            Transform t = canvasObj.transform.Find("MenuPanel");
            if (t != null) _menuPanel = t.gameObject;
            t = canvasObj.transform.Find("PausePanel");
            if (t != null) _pausePanel = t.gameObject;
            t = canvasObj.transform.Find("DialoguePanel");
            if (t != null) _dialoguePanel = t.gameObject;
        }

        private static RectTransform GetOrCreateBubblesLayer()
        {
            if (_bubblesLayer != null) return _bubblesLayer;

            GameObject canvasObj = GameObject.Find("MainMenuCanvas");
            if (canvasObj == null) return null;

            Transform existing = canvasObj.transform.Find("NpcBubblesLayer");
            if (existing != null)
            {
                _bubblesLayer = existing as RectTransform;
                _bubblesLayer.SetAsFirstSibling();
                return _bubblesLayer;
            }

            GameObject layerObj = new GameObject("NpcBubblesLayer");
            layerObj.transform.SetParent(canvasObj.transform, false);
            layerObj.transform.SetAsFirstSibling();

            RectTransform rect = layerObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _bubblesLayer = rect;
            return _bubblesLayer;
        }

        private static Sprite GetPillSprite()
        {
            if (_pillSprite != null) return _pillSprite;

            const int size = 32;
            const int r = 11;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset
            };
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = Mathf.Max(0, Mathf.Max(r - x, x - (size - 1 - r)));
                    int dy = Mathf.Max(0, Mathf.Max(r - y, y - (size - 1 - r)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    px[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(r + 0.5f - d));
                }
            }
            tex.SetPixels(px);
            tex.Apply();

            _pillSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
            _pillSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return _pillSprite;
        }

        private void BuildBubble()
        {
            RectTransform layer = GetOrCreateBubblesLayer();
            if (layer == null) return;

            _bubbleRoot = new GameObject($"Bubble_{name}");
            _bubbleRoot.transform.SetParent(layer, false);

            _bubbleRect = _bubbleRoot.AddComponent<RectTransform>();
            _bubbleRect.anchorMin = new Vector2(0.5f, 0.5f);
            _bubbleRect.anchorMax = new Vector2(0.5f, 0.5f);
            _bubbleRect.pivot = new Vector2(0.5f, 0f);
            _bubbleRect.sizeDelta = new Vector2(210f, 52f);

            _canvasGroup = _bubbleRoot.AddComponent<CanvasGroup>();
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;

            // Downward speech pointer behind body
            GameObject tailObj = new GameObject("Tail");
            tailObj.transform.SetParent(_bubbleRoot.transform, false);
            RectTransform tailRect = tailObj.AddComponent<RectTransform>();
            tailRect.anchorMin = new Vector2(0.5f, 0f);
            tailRect.anchorMax = new Vector2(0.5f, 0f);
            tailRect.pivot = new Vector2(0.5f, 0.5f);
            tailRect.anchoredPosition = new Vector2(0f, -1f);
            tailRect.sizeDelta = new Vector2(12f, 12f);
            tailRect.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image tailImg = tailObj.AddComponent<Image>();
            tailImg.color = new Color(0.98f, 0.96f, 0.90f, 0.97f);
            tailImg.raycastTarget = false;
            Outline tailOutline = tailObj.AddComponent<Outline>();
            tailOutline.effectColor = new Color(0.45f, 0.36f, 0.24f, 1f);
            tailOutline.effectDistance = new Vector2(1.4f, -1.4f);

            // Pill background
            GameObject bgObj = new GameObject("Bg");
            bgObj.transform.SetParent(_bubbleRoot.transform, false);
            RectTransform bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            Image bg = bgObj.AddComponent<Image>();
            bg.sprite = GetPillSprite();
            bg.type = Image.Type.Sliced;
            bg.color = new Color(0.98f, 0.96f, 0.90f, 0.97f);
            bg.raycastTarget = false;

            Outline outline = bgObj.AddComponent<Outline>();
            outline.effectColor = new Color(0.45f, 0.36f, 0.24f, 1f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            Shadow shadow = bgObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.30f);
            shadow.effectDistance = new Vector2(0f, -3f);

            // Speaker name header
            if (!string.IsNullOrEmpty(_speakerName))
            {
                GameObject nameObj = new GameObject("Speaker");
                nameObj.transform.SetParent(bgObj.transform, false);
                RectTransform nameRect = nameObj.AddComponent<RectTransform>();
                nameRect.anchorMin = new Vector2(0f, 1f);
                nameRect.anchorMax = new Vector2(1f, 1f);
                nameRect.pivot = new Vector2(0.5f, 1f);
                nameRect.anchoredPosition = new Vector2(0f, -5f);
                nameRect.sizeDelta = new Vector2(-20f, 18f);

                _nameLabel = nameObj.AddComponent<TextMeshProUGUI>();
                _nameLabel.text = _speakerName;
                _nameLabel.fontSize = 12.5f;
                _nameLabel.fontStyle = FontStyles.Bold;
                _nameLabel.alignment = TextAlignmentOptions.Center;
                _nameLabel.textWrappingMode = TextWrappingModes.NoWrap;
                _nameLabel.color = new Color(0.50f, 0.26f, 0.03f, 1f);
                _nameLabel.raycastTarget = false;
            }

            // Message body
            GameObject txtObj = new GameObject("Text");
            txtObj.transform.SetParent(bgObj.transform, false);
            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(12f, 6f);
            txtRect.offsetMax = new Vector2(-12f, string.IsNullOrEmpty(_speakerName) ? -6f : -21f);

            _label = txtObj.AddComponent<TextMeshProUGUI>();
            _label.fontSize = 14.5f;
            _label.fontStyle = FontStyles.Bold;
            _label.alignment = TextAlignmentOptions.Center;
            _label.textWrappingMode = TextWrappingModes.Normal;
            _label.overflowMode = TextOverflowModes.Overflow;
            _label.color = new Color(0.08f, 0.10f, 0.14f, 1f);
            _label.raycastTarget = false;
        }

        private void Update()
        {
            if (_bubbleRoot == null) return;

            _phraseTimer -= Time.deltaTime;
            if (_phraseTimer <= 0f)
            {
                _phraseTimer = Random.Range(3.8f, 6.8f);
                _phraseIndex = (_phraseIndex + 1) % idlePhrases.Length;
                UpdateText();

                if (_playerTransform != null && (_dialoguePanel == null || !_dialoguePanel.activeSelf))
                {
                    float dist = Vector3.Distance(_playerTransform.position, transform.position);
                    if (dist < 10f)
                    {
                        GetComponent<NpcWalker>()?.TriggerAmbientTalk(2.2f);
                    }
                    if (dist < 6.5f)
                    {
                        float pitch = 0.88f + (Mathf.Abs(name.GetHashCode()) % 5) * 0.07f;
                        Project.Audio.GameAudioManager.Instance?.PlayNpcVoiceSyllable(pitch, 0.35f);
                    }
                }
            }
        }

        private void LateUpdate()
        {
            if (_bubbleRoot == null || _bubblesLayer == null) return;

            Camera cam = Camera.main;
            if (cam == null || !cam.enabled || Time.timeScale == 0f)
            {
                _bubbleRoot.SetActive(false);
                return;
            }

            if ((_menuPanel != null && _menuPanel.activeSelf)
                || (_pausePanel != null && _pausePanel.activeSelf)
                || (_dialoguePanel != null && _dialoguePanel.activeSelf)
                || (_catchUi != null && _catchUi.IsCatching)
                || (_duelMgr != null && _duelMgr.IsInDuel)
                || (_mapCtrl != null && _mapCtrl.IsOpen)
                || (_posporoMgr != null && _posporoMgr.IsOpen)
                || (_shopMgr != null && _shopMgr.IsOpen)
                || (_backpackMgr != null && _backpackMgr.IsOpen))
            {
                _bubbleRoot.SetActive(false);
                return;
            }

            float dist = _playerTransform != null
                ? Vector3.Distance(_playerTransform.position, transform.position)
                : Vector3.Distance(cam.transform.position, transform.position);

            if (dist > visibleDistance)
            {
                _bubbleRoot.SetActive(false);
                return;
            }

            Vector3 worldPos = transform.position + Vector3.up * _headWorldOffsetY;
            Vector3 vp = cam.WorldToViewportPoint(worldPos);
            if (vp.z <= 0.35f || vp.x < -0.15f || vp.x > 1.15f || vp.y < -0.15f || vp.y > 1.15f)
            {
                _bubbleRoot.SetActive(false);
                return;
            }

            _bubbleRoot.SetActive(true);
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_bubblesLayer, screenPos, null, out Vector2 localPt))
            {
                _bubbleRect.anchoredPosition = localPt;
            }

            float scale = Mathf.Lerp(1.0f, 0.74f, Mathf.InverseLerp(2.5f, visibleDistance, dist));
            _bubbleRect.localScale = Vector3.one * scale;

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = Mathf.InverseLerp(visibleDistance, visibleDistance * 0.72f, dist);
            }
        }

        private void UpdateText()
        {
            if (_label == null || idlePhrases == null || idlePhrases.Length == 0) return;

            string raw = idlePhrases[_phraseIndex % idlePhrases.Length];
            if (!string.IsNullOrEmpty(_speakerName))
            {
                string prefix = _speakerName + ": ";
                if (raw.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
                {
                    raw = raw.Substring(prefix.Length);
                }
            }

            _label.text = raw;
            _label.ForceMeshUpdate();

            if (_bubbleRect != null)
            {
                Vector2 bodyPref = _label.GetPreferredValues(raw, 224f, 0f);
                float nameW = 0f;
                if (_nameLabel != null)
                {
                    _nameLabel.ForceMeshUpdate();
                    nameW = _nameLabel.GetPreferredValues(_nameLabel.text, 224f, 0f).x;
                }

                float w = Mathf.Clamp(Mathf.Max(bodyPref.x, nameW) + 28f, 118f, 260f);
                float topPad = string.IsNullOrEmpty(_speakerName) ? 14f : 28f;
                float h = Mathf.Clamp(bodyPref.y + topPad, 44f, 96f);
                _bubbleRect.sizeDelta = new Vector2(w, h);
            }
        }
    }
}
