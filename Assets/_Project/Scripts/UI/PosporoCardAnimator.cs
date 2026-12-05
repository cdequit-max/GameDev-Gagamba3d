using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>
    /// Drives unscaled-time collector card animations on Kahon ng Posporo cards:
    /// floating spider idle, rotating rarity ring, holographic sheen sweep,
    /// animated stat/XP bar reveals, and equip burst polish.
    /// </summary>
    public class PosporoCardAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private RectTransform _portraitRect;
        private Image _auraImg;
        private RectTransform _orbitRingRect;
        private Image _orbitRingImg;
        private RectTransform _sheenRect;
        private Image _sheenImg;
        private RectTransform _activePillRect;
        private RectTransform _powerBadgeRect;

        private RectTransform _hpFill;
        private RectTransform _atkFill;
        private RectTransform _spdFill;
        private RectTransform _gripFill;
        private RectTransform _xpFill;

        private bool _cached;
        private bool _hovered;
        private bool _hasSpider;
        private bool _isActive;
        private bool _isKing;

        private float _targetHp;
        private float _targetAtk;
        private float _targetSpd;
        private float _targetGrip;
        private float _targetXp;

        private float _curHp;
        private float _curAtk;
        private float _curSpd;
        private float _curGrip;
        private float _curXp;

        private float _revealDelay;
        private float _revealTimer;
        private float _sheenTimer = -1f;
        private float _idleSheenCooldown = 2.4f;
        private float _equipBurstTimer;
        private float _hoverLift;
        private float _phase;
        private Color _sheenBaseColor = new Color(1f, 0.96f, 0.82f, 0.28f);

        private const float BasePortraitY = 66f;

        private void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            CacheChildren();
        }

        private void CacheChildren()
        {
            if (_cached) return;

            Transform p = transform.Find("SpiderPortrait");
            if (p != null) _portraitRect = p.GetComponent<RectTransform>();

            Transform a = transform.Find("AuraGlow");
            if (a != null) _auraImg = a.GetComponent<Image>();

            Transform o = transform.Find("OrbitRing");
            if (o != null)
            {
                _orbitRingRect = o.GetComponent<RectTransform>();
                _orbitRingImg = o.GetComponent<Image>();
            }

            Transform sm = transform.Find("SheenMask");
            if (sm != null)
            {
                Transform s = sm.Find("CardSheen");
                if (s != null)
                {
                    _sheenRect = s.GetComponent<RectTransform>();
                    _sheenImg = s.GetComponent<Image>();
                }
            }

            Transform ap = transform.Find("ActivePill");
            if (ap != null) _activePillRect = ap.GetComponent<RectTransform>();

            Transform pb = transform.Find("PowerBadge");
            if (pb != null) _powerBadgeRect = pb.GetComponent<RectTransform>();

            _hpFill = FindFill("StatTile_HP", "StatBar_Bg/StatBarFill");
            _atkFill = FindFill("StatTile_ATK", "StatBar_Bg/StatBarFill");
            _spdFill = FindFill("StatTile_SPD", "StatBar_Bg/StatBarFill");
            _gripFill = FindFill("StatTile_GRIP", "StatBar_Bg/StatBarFill");
            _xpFill = FindFill("XpBar_Bg", "XpFill");

            _cached = true;
        }

        private RectTransform FindFill(string rootChild, string subPath)
        {
            Transform tile = transform.Find(rootChild);
            if (tile == null) return null;
            Transform fill = tile.Find(subPath);
            return fill != null ? fill.GetComponent<RectTransform>() : null;
        }

        public void ConfigureCardState(
            bool hasSpider,
            bool isActive,
            bool isKing,
            float hpRatio,
            float atkRatio,
            float spdRatio,
            float gripRatio,
            float xpRatio,
            Color sheenColor)
        {
            CacheChildren();
            _hasSpider = hasSpider;
            _isActive = isActive;
            _isKing = isKing;
            _targetHp = Mathf.Clamp01(hpRatio);
            _targetAtk = Mathf.Clamp01(atkRatio);
            _targetSpd = Mathf.Clamp01(spdRatio);
            _targetGrip = Mathf.Clamp01(gripRatio);
            _targetXp = Mathf.Clamp01(xpRatio);

            sheenColor.a = isActive || isKing ? 0.30f : 0.22f;
            _sheenBaseColor = sheenColor;
        }

        public void PlayRevealAnimation(float delay)
        {
            CacheChildren();
            _revealDelay = Mathf.Max(0f, delay);
            _revealTimer = 0.42f;
            _curHp = 0f;
            _curAtk = 0f;
            _curSpd = 0f;
            _curGrip = 0f;
            _curXp = 0f;
            ApplyFill(_hpFill, 0f);
            ApplyFill(_atkFill, 0f);
            ApplyFill(_spdFill, 0f);
            ApplyFill(_gripFill, 0f);
            ApplyFill(_xpFill, 0f);

            if (_hasSpider && (_isActive || _isKing))
            {
                TriggerSheenSweep();
            }
        }

        public void TriggerEquipBurst()
        {
            CacheChildren();
            _equipBurstTimer = 0.30f;
            TriggerSheenSweep();
        }

        private void TriggerSheenSweep()
        {
            _sheenTimer = 0f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            if (_hasSpider)
            {
                TriggerSheenSweep();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
        }

        private void OnDisable()
        {
            _hovered = false;
            _sheenTimer = -1f;
            _equipBurstTimer = 0f;
            _hoverLift = 0f;
            if (_sheenImg != null)
            {
                Color c = _sheenBaseColor;
                c.a = 0f;
                _sheenImg.color = c;
            }
            if (_portraitRect != null)
            {
                _portraitRect.anchoredPosition = new Vector2(0f, BasePortraitY);
                _portraitRect.localRotation = Quaternion.identity;
                _portraitRect.localScale = Vector3.one;
            }
            if (_orbitRingRect != null)
            {
                _orbitRingRect.localRotation = Quaternion.identity;
                _orbitRingRect.localScale = Vector3.one;
            }
        }

        private void Update()
        {
            CacheChildren();
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime + _phase;

            _hoverLift = Mathf.MoveTowards(_hoverLift, _hovered ? 1f : 0f, dt * 7f);

            if (_equipBurstTimer > 0f)
            {
                _equipBurstTimer = Mathf.Max(0f, _equipBurstTimer - dt);
            }

            UpdatePortraitAndOrbit(dt, t);
            UpdateBadges(t);
            UpdateStatBars(dt);
            UpdateSheenSweep(dt);
        }

        private void UpdatePortraitAndOrbit(float dt, float t)
        {
            float burstPop = _equipBurstTimer > 0f
                ? Mathf.Sin((_equipBurstTimer / 0.30f) * Mathf.PI) * 0.20f
                : 0f;

            if (_portraitRect != null)
            {
                if (_hasSpider)
                {
                    float speedMult = _isActive || _hovered ? 1.35f : 1f;
                    float bobY = Mathf.Sin(t * 2.6f * speedMult) * (2.6f + _hoverLift * 1.4f);
                    float scaleWave = 1.0f + Mathf.Sin(t * 2.1f) * 0.032f + _hoverLift * 0.12f + burstPop;
                    float tiltZ = Mathf.Sin(t * 1.9f) * (2.8f + _hoverLift * 3.0f);

                    _portraitRect.anchoredPosition = new Vector2(0f, BasePortraitY + bobY + _hoverLift * 3.0f);
                    _portraitRect.localScale = Vector3.one * scaleWave;
                    _portraitRect.localRotation = Quaternion.Euler(0f, 0f, tiltZ);
                }
                else
                {
                    float calmScale = 0.98f + Mathf.Sin(t * 1.8f) * 0.03f + _hoverLift * 0.06f;
                    _portraitRect.anchoredPosition = new Vector2(0f, BasePortraitY);
                    _portraitRect.localScale = Vector3.one * calmScale;
                    _portraitRect.localRotation = Quaternion.identity;
                }
            }

            if (_orbitRingRect != null && _orbitRingRect.gameObject.activeSelf)
            {
                float spinRate = (_isActive || _isKing || _hovered) ? -68f : -26f;
                _orbitRingRect.Rotate(0f, 0f, spinRate * dt);
                float ringScale = 1.0f + Mathf.Sin(t * 2.4f) * 0.038f + _hoverLift * 0.08f + burstPop * 0.5f;
                _orbitRingRect.localScale = Vector3.one * ringScale;
            }
        }

        private void UpdateBadges(float t)
        {
            if (_activePillRect != null && _activePillRect.gameObject.activeSelf)
            {
                float burst = _equipBurstTimer > 0f ? Mathf.Sin((_equipBurstTimer / 0.30f) * Mathf.PI) * 0.18f : 0f;
                float pulse = 1.0f + Mathf.Sin(t * 3.8f) * 0.035f + burst;
                _activePillRect.localScale = Vector3.one * pulse;
            }

            if (_powerBadgeRect != null && _powerBadgeRect.gameObject.activeSelf)
            {
                float s = 1.0f + _hoverLift * 0.05f;
                _powerBadgeRect.localScale = Vector3.one * s;
            }
        }

        private void UpdateStatBars(float dt)
        {
            if (!_hasSpider) return;

            if (_revealDelay > 0f)
            {
                _revealDelay = Mathf.Max(0f, _revealDelay - dt);
                return;
            }

            if (_revealTimer > 0f)
            {
                _revealTimer = Mathf.Max(0f, _revealTimer - dt);
            }

            float lerpSpeed = dt * 11.5f;
            _curHp = Mathf.Lerp(_curHp, _targetHp, lerpSpeed);
            _curAtk = Mathf.Lerp(_curAtk, _targetAtk, lerpSpeed);
            _curSpd = Mathf.Lerp(_curSpd, _targetSpd, lerpSpeed);
            _curGrip = Mathf.Lerp(_curGrip, _targetGrip, lerpSpeed);
            _curXp = Mathf.Lerp(_curXp, _targetXp, lerpSpeed);

            ApplyFill(_hpFill, _curHp);
            ApplyFill(_atkFill, _curAtk);
            ApplyFill(_spdFill, _curSpd);
            ApplyFill(_gripFill, _curGrip);
            ApplyFill(_xpFill, _curXp);
        }

        private static void ApplyFill(RectTransform fillRect, float ratio)
        {
            if (fillRect == null) return;
            fillRect.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
        }

        private void UpdateSheenSweep(float dt)
        {
            if (_sheenRect == null || _sheenImg == null) return;

            if (_sheenTimer < 0f && _hasSpider && (_isActive || _isKing))
            {
                _idleSheenCooldown -= dt;
                if (_idleSheenCooldown <= 0f)
                {
                    _idleSheenCooldown = Random.Range(3.6f, 5.2f);
                    TriggerSheenSweep();
                }
            }

            if (_sheenTimer >= 0f)
            {
                const float duration = 0.54f;
                _sheenTimer += dt;
                float u = Mathf.Clamp01(_sheenTimer / duration);
                float ease = 1f - Mathf.Pow(1f - u, 2f);
                _sheenRect.anchoredPosition = new Vector2(Mathf.Lerp(-280f, 280f, ease), 0f);

                Color c = _sheenBaseColor;
                c.a = _sheenBaseColor.a * Mathf.Sin(u * Mathf.PI);
                _sheenImg.color = c;

                if (_sheenTimer >= duration)
                {
                    _sheenTimer = -1f;
                    c.a = 0f;
                    _sheenImg.color = c;
                }
            }
            else if (_sheenImg.color.a > 0.001f)
            {
                Color c = _sheenBaseColor;
                c.a = 0f;
                _sheenImg.color = c;
            }
        }
    }
}
