using UnityEngine;

namespace BridgeRace
{
    public class CachedMonoBehaviour : MonoBehaviour
    {
        #region -- Fields --

        // --- Cached refs ---
        private Transform _transform;
        private RectTransform _rectTransform;
        private bool _rectTransformSearched;

        #endregion

        #region -- Properties --

        // --- Transform ---
        public Transform CTransform
        {
            get
            {
                // Unity đã cache transform, nhưng field này tránh marshalling lặp
                return _transform ? _transform : (_transform = transform);
            }
        }

        // --- RectTransform (có thể không tồn tại) ---
        public RectTransform CRectTransform
        {
            get
            {
                if (_rectTransform) return _rectTransform;

                if (!_rectTransformSearched)
                {
                    _rectTransformSearched = true;
                    TryGetComponent(out _rectTransform); // nhanh hơn GetComponent
                }
                return _rectTransform; // có thể null
            }
        }

        // --- Convenience props cho Transform ---
        public Quaternion CRotation
        {
            get => CTransform.rotation;
            set => CTransform.rotation = value;
        }

        public Vector3 CWorldPosition
        {
            get => CTransform.position;
            set => CTransform.position = value;
        }

        public Vector3 CLocalPosition
        {
            get => CTransform.localPosition;
            set => CTransform.localPosition = value;
        }

        public Vector3 CEulerAngles
        {
            get => CTransform.eulerAngles;
            set => CTransform.eulerAngles = value;
        }

        public Vector3 CEulerLocalRotation => CTransform.localRotation.eulerAngles;

        public Vector3 CLocalScale
        {
            get => CTransform.localScale;
            set => CTransform.localScale = value;
        }

        // --- Convenience props cho RectTransform (an toàn NRE) ---
        public Vector2 CAnchoredPosition
        {
            get => CRectTransform ? CRectTransform.anchoredPosition : default;
            set { if (CRectTransform) CRectTransform.anchoredPosition = value; }
        }

        public Vector2 CSizeDelta
        {
            get => CRectTransform ? CRectTransform.sizeDelta : default;
            set { if (CRectTransform) CRectTransform.sizeDelta = value; }
        }

        // Nếu cần anchoredPosition3D:
        public Vector3 CAnchoredPosition3D
        {
            get => CRectTransform ? CRectTransform.anchoredPosition3D : default;
            set { if (CRectTransform) CRectTransform.anchoredPosition3D = value; }
        }

        // --- Time shorthands ---
        public float CDeltaTime => Time.deltaTime;
        public float CFixedDeltaTime => Time.fixedDeltaTime;

        #endregion

        #region -- Methods --

        // --- Enable/disable nhanh ---
        public virtual void EnableObject(bool enable) => gameObject.SetActive(enable);

        // --- Helper: cache generic component (tuỳ bạn dùng) ---
        protected T GetCached<T>(ref T field) where T : Component
        {
            if (field) return field;
            TryGetComponent(out field);
            return field;
        }

        #endregion
    }
}
