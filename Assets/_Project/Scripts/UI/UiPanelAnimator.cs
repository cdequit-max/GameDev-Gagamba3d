using UnityEngine;

namespace Project.UI
{
    /// <summary>
    /// Unscaled-time UI pop-in, slide, staggered card cascade, and HUD counter punch animations.
    /// </summary>
    public class UiPanelAnimator : MonoBehaviour
    {
        private enum AnimMode
        {
            None,
            Open,
            Punch
        }

        private AnimMode _mode;
        private float _elapsed;
        private float _delay;
        private float _duration;
        private float _slideY;
        private float _targetScale = 1f;
        private Vector3 _baseScale = Vector3.one;
        private bool _hasBaseScale;
        private RectTransform _rect;
        private Vector2 _baseAnchoredPos;
        private bool _hasBasePos;
        private CanvasGroup _canvasGroup;

        public bool IsAnimating => _mode != AnimMode.None;

        public static void PlayOpen(GameObject panel, float duration = 0.24f, float slideY = -24f, float delay = 0f)
        {
            if (panel == null) return;
            UiPanelAnimator anim = panel.GetComponent<UiPanelAnimator>();
            if (anim == null) anim = panel.AddComponent<UiPanelAnimator>();
            anim.StartOpen(duration, slideY, delay);
        }

        public static void PlaySlideDown(GameObject panel, float duration = 0.24f, float slideY = 26f, float delay = 0f)
        {
            PlayOpen(panel, duration, slideY, delay);
        }

        public static void PlayStaggered(GameObject[] items, float startDelay = 0.04f, float stagger = 0.045f, float duration = 0.26f, float slideY = -26f)
        {
            if (items == null) return;
            int idx = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == null || !items[i].activeInHierarchy) continue;
                PlayOpen(items[i], duration, slideY, startDelay + idx * stagger);
                idx++;
            }
        }

        public static void PlayStaggered(Transform[] items, float startDelay = 0.04f, float stagger = 0.045f, float duration = 0.26f, float slideY = -26f)
        {
            if (items == null) return;
            int idx = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == null || !items[i].gameObject.activeInHierarchy) continue;
                PlayOpen(items[i].gameObject, duration, slideY, startDelay + idx * stagger);
                idx++;
            }
        }

        public static void PlayPunch(Transform target, float scale = 1.16f, float duration = 0.20f)
        {
            if (target == null || !target.gameObject.activeInHierarchy) return;
            UiPanelAnimator anim = target.GetComponent<UiPanelAnimator>();
            if (anim == null) anim = target.gameObject.AddComponent<UiPanelAnimator>();
            anim.StartPunch(scale, duration);
        }

        private void CacheBaseTransform()
        {
            if (!_hasBaseScale)
            {
                _baseScale = transform.localScale;
                if (_baseScale.sqrMagnitude < 0.001f) _baseScale = Vector3.one;
                _hasBaseScale = true;
            }
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
            }
            if (!_hasBasePos && _rect != null)
            {
                _baseAnchoredPos = _rect.anchoredPosition;
                _hasBasePos = true;
            }
        }

        private void StartOpen(float duration, float slideY, float delay)
        {
            CacheBaseTransform();
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            _mode = AnimMode.Open;
            _elapsed = 0f;
            _delay = Mathf.Max(0f, delay);
            _duration = Mathf.Max(0.06f, duration);
            _slideY = slideY;

            transform.localScale = _baseScale * 0.86f;
            if (_hasBasePos && _rect != null && Mathf.Abs(_slideY) > 0.01f)
            {
                _rect.anchoredPosition = _baseAnchoredPos + new Vector2(0f, _slideY);
            }
            if (_canvasGroup != null) _canvasGroup.alpha = 0f;
        }

        private void StartPunch(float scale, float duration)
        {
            CacheBaseTransform();
            _mode = AnimMode.Punch;
            _elapsed = 0f;
            _delay = 0f;
            _duration = Mathf.Max(0.06f, duration);
            _targetScale = scale;
            transform.localScale = _baseScale * scale;
        }

        private void RestoreRestState()
        {
            if (_hasBaseScale) transform.localScale = _baseScale;
            if (_hasBasePos && _rect != null) _rect.anchoredPosition = _baseAnchoredPos;
            if (_canvasGroup != null) _canvasGroup.alpha = 1f;
        }

        private void OnDisable()
        {
            RestoreRestState();
            _mode = AnimMode.None;
        }

        private void Update()
        {
            if (_mode == AnimMode.None) return;

            if (_delay > 0f)
            {
                _delay -= Time.unscaledDeltaTime;
                if (_delay > 0f) return;
            }

            _elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_elapsed / _duration);

            if (_mode == AnimMode.Open)
            {
                float inv = 1f - t;
                float easeOut = 1f - inv * inv * inv;
                float spring = Mathf.Sin(t * Mathf.PI) * 0.035f;
                float s = Mathf.Lerp(0.86f, 1.0f, easeOut) + spring;
                transform.localScale = _baseScale * s;

                if (_hasBasePos && _rect != null && Mathf.Abs(_slideY) > 0.01f)
                {
                    _rect.anchoredPosition = _baseAnchoredPos + new Vector2(0f, Mathf.Lerp(_slideY, 0f, easeOut));
                }

                if (_canvasGroup != null)
                {
                    _canvasGroup.alpha = Mathf.Clamp01(t * 1.55f);
                }

                if (t >= 1f)
                {
                    RestoreRestState();
                    _mode = AnimMode.None;
                }
            }
            else if (_mode == AnimMode.Punch)
            {
                float ease = 1f - Mathf.Pow(1f - t, 2f);
                float s = Mathf.Lerp(_targetScale, 1f, ease);
                transform.localScale = _baseScale * s;

                if (t >= 1f)
                {
                    transform.localScale = _baseScale;
                    _mode = AnimMode.None;
                }
            }
        }
    }
}
