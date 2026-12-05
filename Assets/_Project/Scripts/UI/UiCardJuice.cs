using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>
    /// Adds tactile unscaled-time hover lift, click press, outline glow, and subtle aura shimmer to UI cards.
    /// </summary>
    public class UiCardJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.038f;
        [SerializeField] private float pressScale = 0.975f;
        [SerializeField] private bool pulseAura;

        private bool _hovered;
        private bool _pressed;
        private Vector3 _baseScale = Vector3.one;
        private bool _hasBaseScale;
        private float _currentMult = 1f;
        private Outline _outline;
        private Color _baseOutlineColor;
        private bool _hasOutline;
        private float _outlineBlend;
        private Image _auraImage;
        private Color _baseAuraColor;
        private bool _hasAura;
        private float _phase;

        public static void Attach(GameObject go, float hoverScale = 1.038f, bool pulseAura = false)
        {
            if (go == null) return;
            UiCardJuice juice = go.GetComponent<UiCardJuice>();
            if (juice == null) juice = go.AddComponent<UiCardJuice>();
            juice.Configure(hoverScale, pulseAura);
        }

        public void Configure(float newHoverScale, bool enableAuraPulse)
        {
            hoverScale = Mathf.Max(1f, newHoverScale);
            pulseAura = enableAuraPulse;
            CacheTargets();
        }

        private void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            CacheTargets();
        }

        private void CacheTargets()
        {
            if (!_hasBaseScale)
            {
                _baseScale = transform.localScale;
                if (_baseScale.sqrMagnitude < 0.001f) _baseScale = Vector3.one;
                _hasBaseScale = true;
            }

            if (_outline == null)
            {
                _outline = GetComponent<Outline>();
                if (_outline != null)
                {
                    _baseOutlineColor = _outline.effectColor;
                    _hasOutline = true;
                }
            }

            if (_auraImage == null)
            {
                Transform auraTr = transform.Find("AuraGlow");
                if (auraTr == null) auraTr = transform.Find("IconGlow");
                if (auraTr != null)
                {
                    _auraImage = auraTr.GetComponent<Image>();
                    if (_auraImage != null)
                    {
                        _baseAuraColor = _auraImage.color;
                        _hasAura = true;
                    }
                }
            }
        }

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            _currentMult = 1f;
            if (_hasBaseScale) transform.localScale = _baseScale;
            if (_hasOutline && _outline != null) _outline.effectColor = _baseOutlineColor;
            if (_hasAura && _auraImage != null) _auraImage.color = _baseAuraColor;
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

        private void Update()
        {
            CacheTargets();
            float dt = Time.unscaledDeltaTime;

            UiPanelAnimator panelAnim = GetComponent<UiPanelAnimator>();
            bool isOpening = panelAnim != null && panelAnim.IsAnimating;

            float targetMult = _pressed ? pressScale : (_hovered ? hoverScale : 1f);
            _currentMult = Mathf.Lerp(_currentMult, targetMult, dt * 16f);

            if (!isOpening && (_hovered || _pressed || Mathf.Abs(_currentMult - 1f) > 0.001f))
            {
                transform.localScale = _baseScale * _currentMult;
            }
            else if (!isOpening && _hasBaseScale && (_hovered == false && _pressed == false) && Mathf.Abs(_currentMult - 1f) <= 0.001f)
            {
                _currentMult = 1f;
            }

            if (_hasOutline && _outline != null)
            {
                if (_hovered)
                {
                    if (_outlineBlend <= 0.001f)
                    {
                        _baseOutlineColor = _outline.effectColor;
                    }
                    _outlineBlend = Mathf.MoveTowards(_outlineBlend, 1f, dt * 8f);
                    _outline.effectColor = Color.Lerp(_baseOutlineColor, new Color(1f, 0.90f, 0.45f, 1f), 0.55f * _outlineBlend);
                }
                else if (_outlineBlend > 0.001f)
                {
                    _outlineBlend = Mathf.MoveTowards(_outlineBlend, 0f, dt * 8f);
                    _outline.effectColor = _outlineBlend <= 0.001f
                        ? _baseOutlineColor
                        : Color.Lerp(_baseOutlineColor, new Color(1f, 0.90f, 0.45f, 1f), 0.55f * _outlineBlend);
                }
                else
                {
                    _baseOutlineColor = _outline.effectColor;
                }
            }

            if (pulseAura && _hasAura && _auraImage != null && _auraImage.gameObject.activeInHierarchy)
            {
                if (!_hovered)
                {
                    // Track external alpha changes gently without drifting
                    if (Mathf.Abs(_auraImage.color.r - _baseAuraColor.r) > 0.02f ||
                        Mathf.Abs(_auraImage.color.g - _baseAuraColor.g) > 0.02f ||
                        Mathf.Abs(_auraImage.color.b - _baseAuraColor.b) > 0.02f)
                    {
                        _baseAuraColor = _auraImage.color;
                    }
                }
                float wave = 0.88f + Mathf.Sin(Time.unscaledTime * 2.6f + _phase) * 0.14f;
                float hoverBoost = _hovered ? 1.25f : 1f;
                Color c = _baseAuraColor;
                c.a = Mathf.Clamp01(_baseAuraColor.a * wave * hoverBoost);
                _auraImage.color = c;
            }
        }
    }
}
