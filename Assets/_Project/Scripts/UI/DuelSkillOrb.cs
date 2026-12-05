using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>
    /// Animated circular duel skill button with 360-degree radial cooldown sweep,
    /// numeric countdown, spam-reject shake, ready shockwave flash, and cast recoil.
    /// </summary>
    public class DuelSkillOrb : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Color accentColor = new Color(0.24f, 0.90f, 0.56f, 1f);
        [SerializeField] private Color readyRingColor = Color.white;

        private RectTransform _selfRect;
        private RectTransform _outerGlowRect;
        private Image _outerGlowImg;
        private RectTransform _orbBodyRect;
        private Image _innerRingImg;
        private RectTransform _innerRingRect;
        private Image _skillIconImg;
        private Image _cooldownOverlayImg;
        private Image _cooldownRingImg;
        private TextMeshProUGUI _cooldownText;
        private RectTransform _readyFlashRect;
        private Image _readyFlashImg;

        private bool _cached;
        private Vector2 _baseAnchoredPos;
        private bool _hasBasePos;

        private bool _hovered;
        private bool _pressed;
        private bool _highlighted;
        private bool _onCooldown;
        private bool _wasOnCooldown;
        private float _curScale = 1f;
        private float _castTimer;
        private float _shakeTimer;
        private float _readyBurstTimer;
        private float _phase;

        public void ConfigureColors(Color accent, Color ringCol)
        {
            accentColor = accent;
            readyRingColor = ringCol;
        }

        private void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            CacheRefs();
        }

        private void CacheRefs()
        {
            if (_cached) return;

            _selfRect = GetComponent<RectTransform>();
            if (_selfRect != null && !_hasBasePos)
            {
                _baseAnchoredPos = _selfRect.anchoredPosition;
                _hasBasePos = true;
            }

            Transform og = transform.Find("OuterGlow");
            if (og != null)
            {
                _outerGlowRect = og.GetComponent<RectTransform>();
                _outerGlowImg = og.GetComponent<Image>();
            }

            Transform ob = transform.Find("OrbBody");
            if (ob != null) _orbBodyRect = ob.GetComponent<RectTransform>();

            Transform ir = transform.Find("InnerRing");
            if (ir != null)
            {
                _innerRingRect = ir.GetComponent<RectTransform>();
                _innerRingImg = ir.GetComponent<Image>();
            }

            Transform si = transform.Find("SkillIcon");
            if (si != null) _skillIconImg = si.GetComponent<Image>();

            Transform co = transform.Find("CooldownOverlay");
            if (co != null) _cooldownOverlayImg = co.GetComponent<Image>();

            Transform cr = transform.Find("CooldownRing");
            if (cr != null) _cooldownRingImg = cr.GetComponent<Image>();

            Transform ct = transform.Find("CooldownText");
            if (ct != null) _cooldownText = ct.GetComponent<TextMeshProUGUI>();

            Transform rf = transform.Find("ReadyFlashRing");
            if (rf != null)
            {
                _readyFlashRect = rf.GetComponent<RectTransform>();
                _readyFlashImg = rf.GetComponent<Image>();
            }

            _cached = true;
        }

        public void SetCooldownState(float remaining, float duration)
        {
            CacheRefs();

            bool nowCd = remaining > 0.02f;
            float ratio = duration > 0.01f ? Mathf.Clamp01(remaining / duration) : 0f;

            if (_wasOnCooldown && !nowCd)
            {
                _readyBurstTimer = 0.34f;
            }
            _wasOnCooldown = nowCd;
            _onCooldown = nowCd;

            if (_cooldownOverlayImg != null)
            {
                _cooldownOverlayImg.gameObject.SetActive(nowCd);
                if (nowCd) _cooldownOverlayImg.fillAmount = ratio;
            }
            if (_cooldownRingImg != null)
            {
                _cooldownRingImg.gameObject.SetActive(nowCd);
                if (nowCd) _cooldownRingImg.fillAmount = ratio;
            }
            if (_cooldownText != null)
            {
                _cooldownText.gameObject.SetActive(nowCd);
                if (nowCd) _cooldownText.text = $"{remaining:0.0}";
            }
            if (_skillIconImg != null)
            {
                _skillIconImg.color = nowCd ? new Color(0.55f, 0.58f, 0.64f, 0.72f) : Color.white;
            }
        }

        public void SetHighlighted(bool highlighted)
        {
            _highlighted = highlighted;
        }

        public void TriggerCast()
        {
            CacheRefs();
            _castTimer = 0.24f;
            _readyBurstTimer = 0.26f;
        }

        public void TriggerCooldownShake()
        {
            CacheRefs();
            _shakeTimer = 0.22f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            _pressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
        }

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            _castTimer = 0f;
            _shakeTimer = 0f;
            _readyBurstTimer = 0f;
            _curScale = 1f;
            transform.localScale = Vector3.one;
            if (_selfRect != null && _hasBasePos) _selfRect.anchoredPosition = _baseAnchoredPos;
            if (_innerRingRect != null) _innerRingRect.localRotation = Quaternion.identity;
            if (_readyFlashImg != null)
            {
                Color c = _readyFlashImg.color;
                c.a = 0f;
                _readyFlashImg.color = c;
            }
        }

        private void Update()
        {
            CacheRefs();
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime + _phase;

            // Cast recoil + hover/press spring
            float castScale = 0f;
            if (_castTimer > 0f)
            {
                _castTimer = Mathf.Max(0f, _castTimer - dt);
                float u = 1f - (_castTimer / 0.24f);
                castScale = u < 0.32f
                    ? Mathf.Lerp(0f, -0.16f, u / 0.32f)
                    : Mathf.Sin(((u - 0.32f) / 0.68f) * Mathf.PI) * 0.16f;
            }

            float readyPop = 0f;
            if (_readyBurstTimer > 0f)
            {
                _readyBurstTimer = Mathf.Max(0f, _readyBurstTimer - dt);
                float u = 1f - (_readyBurstTimer / 0.34f);
                readyPop = Mathf.Sin(u * Mathf.PI) * 0.14f;
                if (_readyFlashRect != null && _readyFlashImg != null)
                {
                    _readyFlashRect.localScale = Vector3.one * Mathf.Lerp(1.0f, 1.56f, 1f - Mathf.Pow(1f - u, 2f));
                    Color fc = accentColor;
                    fc.a = (1f - u) * 0.92f;
                    _readyFlashImg.color = fc;
                }
            }
            else if (_readyFlashImg != null && _readyFlashImg.color.a > 0.001f)
            {
                Color fc = _readyFlashImg.color;
                fc.a = 0f;
                _readyFlashImg.color = fc;
            }

            float targetScale = (_pressed && !_onCooldown) ? 0.90f : (_hovered && !_onCooldown ? 1.12f : 1.0f);
            targetScale += castScale + readyPop;
            _curScale = Mathf.Lerp(_curScale, targetScale, dt * 22f);
            transform.localScale = Vector3.one * _curScale;

            // Spam-reject shake
            if (_shakeTimer > 0f)
            {
                _shakeTimer = Mathf.Max(0f, _shakeTimer - dt);
                float decay = _shakeTimer / 0.22f;
                float shakeX = Mathf.Sin(_shakeTimer * 78f) * 7.5f * decay;
                if (_selfRect != null && _hasBasePos)
                {
                    _selfRect.anchoredPosition = _baseAnchoredPos + new Vector2(shakeX, 0f);
                }
            }
            else if (_selfRect != null && _hasBasePos && _selfRect.anchoredPosition != _baseAnchoredPos)
            {
                _selfRect.anchoredPosition = _baseAnchoredPos;
            }

            // Inner ring spin & outer glow breathing
            if (_innerRingRect != null)
            {
                float spinSpeed = _onCooldown ? 14f : (_highlighted ? 135f : (_hovered ? 95f : 38f));
                _innerRingRect.Rotate(0f, 0f, -spinSpeed * dt);
            }
            if (_innerRingImg != null)
            {
                Color ringCol = _shakeTimer > 0f
                    ? new Color(1f, 0.25f, 0.28f, 1f)
                    : (_highlighted ? new Color(1f, 0.90f, 0.34f, 1f) : (_onCooldown ? new Color(0.45f, 0.50f, 0.58f, 0.65f) : readyRingColor));
                _innerRingImg.color = ringCol;
            }

            if (_outerGlowImg != null && _outerGlowRect != null)
            {
                float pulse = 1.0f + Mathf.Sin(t * (_highlighted ? 6.5f : 3.4f)) * (_highlighted ? 0.08f : 0.04f);
                _outerGlowRect.localScale = Vector3.one * (pulse + (_hovered ? 0.08f : 0f));
                Color gCol = _highlighted ? new Color(1f, 0.86f, 0.26f, 1f) : accentColor;
                gCol.a = _onCooldown ? 0.14f : (_highlighted ? 0.72f : (_hovered ? 0.68f : 0.44f));
                _outerGlowImg.color = gCol;
            }
        }
    }
}
