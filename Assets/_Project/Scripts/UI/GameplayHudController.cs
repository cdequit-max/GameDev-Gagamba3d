using Project.Environment;
using Project.Gagamba;
using Project.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class GameplayHudController : MonoBehaviour
    {
        [Header("HUD Root")]
        [SerializeField] private GameObject hudRoot;

        [Header("Player Name, Health & Stamina")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Image playerIconImage;
        [SerializeField] private Image heartIconImage;
        [SerializeField] private Image staminaIconImage;
        [SerializeField] private Image coinIconImage;
        [SerializeField] private Image compassIconImage;
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI levelBadgeText;
        [SerializeField] private TextMeshProUGUI baryaProfileText;
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private Image staminaFillImage;
        [SerializeField] private TextMeshProUGUI staminaText;
        [SerializeField] private float maxHealth = 100f;

        [Header("Navigation / Compass")]
        [SerializeField] private Transform cameraRig;
        [SerializeField] private TextMeshProUGUI compassDirectionText;
        [SerializeField] private TextMeshProUGUI compassDegreesText;

        [Header("Minimap & Quest")]
        [SerializeField] private Camera minimapCamera;
        [SerializeField] private RawImage minimapRawImage;
        [SerializeField] private RectTransform minimapArrowRect;
        [SerializeField] private TextMeshProUGUI clockText;
        [SerializeField] private TextMeshProUGUI questBodyText;

        private float _currentHealth;
        private float _displayedHealthRatio = 1f;
        private float _displayedStaminaRatio = 1f;
        private int _lastBarya = -1;
        private int _lastLevel = -1;
        private string _playerName = "JUAN";
        private RenderTexture _minimapRt;
        private float _gameMinutes = 8f * 60f + 2f;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => maxHealth;
        public string PlayerName => _playerName;

        private static readonly string[] Cardinals =
        {
            "N", "NE", "E", "SE", "S", "SW", "W", "NW"
        };

        private void Awake()
        {
            _currentHealth = maxHealth;
            EnsureIcons();
            ApplyPlainCompassStyle();
            RefreshHealthUI();
            SetVisible(false);
        }

        private void ApplyPlainCompassStyle()
        {
            if (compassDirectionText != null)
            {
                Transform panel = compassDirectionText.transform.parent;
                if (panel != null)
                {
                    Image bg = panel.GetComponent<Image>();
                    if (bg != null) bg.enabled = false;
                    Outline outline = panel.GetComponent<Outline>();
                    if (outline != null) outline.enabled = false;
                }

                RectTransform dirRect = compassDirectionText.rectTransform;
                dirRect.anchoredPosition = Vector2.zero;
                dirRect.sizeDelta = new Vector2(320f, 30f);
                compassDirectionText.alignment = TextAlignmentOptions.Center;
                compassDirectionText.fontSize = 20f;
                compassDirectionText.color = new Color(1f, 1f, 1f, 0.88f);

                Shadow sh = compassDirectionText.GetComponent<Shadow>();
                if (sh == null) sh = compassDirectionText.gameObject.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.88f);
                sh.effectDistance = new Vector2(1.2f, -1.2f);
            }

            if (compassIconImage != null)
            {
                compassIconImage.gameObject.SetActive(false);
            }
            if (compassDegreesText != null)
            {
                compassDegreesText.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            InitMinimapTexture();
        }

        private void InitMinimapTexture()
        {
            if (minimapCamera == null || minimapRawImage == null) return;
            if (_minimapRt == null)
            {
                _minimapRt = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
                _minimapRt.Create();
            }
            minimapCamera.targetTexture = _minimapRt;
            minimapRawImage.texture = _minimapRt;
        }

        private void OnDestroy()
        {
            if (minimapCamera != null) minimapCamera.targetTexture = null;
            if (minimapRawImage != null) minimapRawImage.texture = null;
            if (_minimapRt != null)
            {
                _minimapRt.Release();
                Destroy(_minimapRt);
                _minimapRt = null;
            }
        }

        private void EnsureIcons()
        {
            if (playerIconImage != null && playerIconImage.sprite == null) playerIconImage.sprite = HudIconFactory.GetPlayerIcon();
            if (heartIconImage != null && heartIconImage.sprite == null) heartIconImage.sprite = HudIconFactory.GetHeartIcon();
            if (staminaIconImage != null && staminaIconImage.sprite == null) staminaIconImage.sprite = HudIconFactory.GetStaminaIcon();
            if (coinIconImage != null && coinIconImage.sprite == null) coinIconImage.sprite = HudIconFactory.GetCoinIcon();
            if (compassIconImage != null && compassIconImage.sprite == null) compassIconImage.sprite = HudIconFactory.GetCompassIcon();
        }

        private void Update()
        {
            if (hudRoot == null || !hudRoot.activeSelf || cameraRig == null)
            {
                return;
            }

            UpdateCompass();
            UpdateHealthBarSmooth();
            UpdateStaminaUI();
            UpdateMinimap();
            UpdateClockAndQuest();
        }

        public void SetVisible(bool visible)
        {
            if (visible)
            {
                EnsureIcons();
                InitMinimapTexture();
            }
            if (hudRoot != null)
            {
                hudRoot.SetActive(visible);
            }
        }

        public void SetPlayerName(string newName)
        {
            _playerName = string.IsNullOrWhiteSpace(newName) ? "JUAN" : newName.Trim().ToUpperInvariant();
            if (playerNameText != null)
            {
                playerNameText.text = _playerName;
            }
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Clamp(_currentHealth + amount, 0f, maxHealth);
            RefreshHealthUI();
        }

        public void TakeDamage(float amount)
        {
            _currentHealth = Mathf.Clamp(_currentHealth - amount, 0f, maxHealth);
            RefreshHealthUI();
        }

        public void IncreaseMaxHealth(float bonus)
        {
            maxHealth += bonus;
            _currentHealth = maxHealth;
            RefreshHealthUI();
        }

        private void RefreshHealthUI()
        {
            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(_currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
            }
        }

        private void UpdateHealthBarSmooth()
        {
            float targetRatio = maxHealth > 0f ? Mathf.Clamp01(_currentHealth / maxHealth) : 0f;
            _displayedHealthRatio = Mathf.Lerp(_displayedHealthRatio, targetRatio, Time.deltaTime * 12f);
            if (healthFillImage != null)
            {
                RectTransform rt = healthFillImage.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = new Vector2(_displayedHealthRatio, 1f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
        }

        private void UpdateStaminaUI()
        {
            if (playerController == null) return;
            float maxStam = Mathf.Max(1f, playerController.MaxStamina);
            float targetRatio = Mathf.Clamp01(playerController.CurrentStamina / maxStam);
            _displayedStaminaRatio = Mathf.Lerp(_displayedStaminaRatio, targetRatio, Time.deltaTime * 14f);
            if (staminaFillImage != null)
            {
                RectTransform rt = staminaFillImage.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = new Vector2(_displayedStaminaRatio, 1f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                if (playerController.IsExhausted)
                {
                    float flash = 0.72f + Mathf.Sin(Time.time * 10f) * 0.28f;
                    staminaFillImage.color = new Color(0.86f, 0.26f, 0.22f, flash);
                }
                else
                {
                    staminaFillImage.color = new Color(0.95f, 0.68f, 0.14f, 1f);
                }
            }
            if (staminaText != null)
            {
                int shownStamina = Mathf.FloorToInt(playerController.CurrentStamina + 0.0001f);
                staminaText.text = $"{shownStamina} / {Mathf.RoundToInt(maxStam)}";
            }
        }

        private void UpdateMinimap()
        {
            if (minimapCamera != null && playerController != null)
            {
                Vector3 p = playerController.transform.position;
                minimapCamera.transform.position = new Vector3(p.x, p.y + 45f, p.z);
                minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            }

            if (minimapArrowRect != null && cameraRig != null)
            {
                minimapArrowRect.localRotation = Quaternion.Euler(0f, 0f, -cameraRig.eulerAngles.y);
            }
        }

        private void UpdateClockAndQuest()
        {
            int totalMins;
            int dayNum = 1;
            string weatherLabel = "Maaliwalas";

            EnvironmentAtmosphereController env = EnvironmentAtmosphereController.Instance;
            if (env != null)
            {
                totalMins = env.Hour24 * 60 + env.Minute;
                dayNum = env.DayNumber;
                weatherLabel = env.PeriodLabelTagalog;
            }
            else
            {
                _gameMinutes += Time.deltaTime * 2f;
                totalMins = Mathf.FloorToInt(_gameMinutes) % (24 * 60);
            }

            int hour24 = (totalMins / 60) % 24;
            int min = totalMins % 60;
            string ampm = hour24 >= 12 ? "PM" : "AM";
            int hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;

            if (clockText != null)
            {
                clockText.text = $"{hour12:00}:{min:00} {ampm} • Araw {dayNum} • {weatherLabel}";
            }

            PosporoManager pm = GetComponent<PosporoManager>();
            if (pm != null)
            {
                if (levelBadgeText != null)
                {
                    levelBadgeText.text = $"ANTAS {pm.PlayerLevel}";
                    if (_lastLevel >= 0 && pm.PlayerLevel != _lastLevel)
                    {
                        UiPanelAnimator.PlayPunch(levelBadgeText.transform.parent, 1.24f, 0.26f);
                    }
                    _lastLevel = pm.PlayerLevel;
                }
                if (baryaProfileText != null)
                {
                    baryaProfileText.text = $"{pm.Barya} Barya";
                    if (_lastBarya >= 0 && pm.Barya != _lastBarya)
                    {
                        UiPanelAnimator.PlayPunch(baryaProfileText.transform.parent, 1.15f, 0.22f);
                    }
                    _lastBarya = pm.Barya;
                }
                if (questBodyText != null)
                {
                    questBodyText.text = pm.RosterCount < 3
                        ? $"Manghuli ng Gagamba ({pm.RosterCount}/3)\n<color=#FFD166>XP: {pm.PlayerXp} / 100</color>"
                        : $"Hamunin ang mga NPC!\n<color=#FFD166>XP: {pm.PlayerXp} / 100</color>";
                }
            }
        }

        private void UpdateCompass()
        {
            float yaw = Mathf.Repeat(cameraRig.eulerAngles.y, 360f);
            int index = Mathf.RoundToInt(yaw / 45f) % 8;
            int leftIdx = (index + 7) % 8;
            int rightIdx = (index + 1) % 8;

            if (compassDirectionText != null)
            {
                compassDirectionText.text = $"{Cardinals[leftIdx]}   •   <color=#FFD166><b>{Cardinals[index]}</b></color>   •   {Cardinals[rightIdx]}";
            }
        }
    }
}
