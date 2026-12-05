using UnityEngine;

namespace Project.Inventory
{
    public class WorldPickup : MonoBehaviour
    {
        [SerializeField] private string itemName = "Item";
        [SerializeField] private string category = "Weapon";
        [SerializeField] private string description = "A useful item.";
        [SerializeField] private GameObject itemPrefab;
        [SerializeField] private bool isEquippable = true;

        private Vector3 _basePos;
        private Vector3 _baseScale;
        private float _phase;
        private float _yaw;
        private Transform _playerTransform;

        public string ItemName => itemName;
        public string Category => category;
        public string Description => description;
        public GameObject ItemPrefab => itemPrefab;
        public bool IsEquippable => isEquippable;

        public void Configure(string newName, string newCategory, string newDescription, GameObject prefab, bool equippable)
        {
            itemName = newName;
            category = newCategory;
            description = newDescription;
            itemPrefab = prefab;
            isEquippable = equippable;
        }

        private void Start()
        {
            _basePos = transform.position;
            _baseScale = transform.localScale;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _yaw = transform.eulerAngles.y;

            GameObject p = GameObject.Find("Player");
            if (p != null) _playerTransform = p.transform;
        }

        private void Update()
        {
            bool nearPlayer = _playerTransform != null
                && (_playerTransform.position - _basePos).sqrMagnitude <= 3.6f * 3.6f;

            float t = Time.time + _phase;
            float spinSpeed = nearPlayer ? 135f : 58f;
            _yaw = Mathf.Repeat(_yaw + spinSpeed * Time.deltaTime, 360f);

            float bobAmp = nearPlayer ? 0.16f : 0.11f;
            float bobLift = nearPlayer ? 0.08f : 0f;
            float bobY = Mathf.Sin(t * 2.6f) * bobAmp + bobLift;

            transform.position = _basePos + new Vector3(0f, bobY, 0f);
            transform.rotation = Quaternion.Euler(Mathf.Sin(t * 1.9f) * 7f, _yaw, Mathf.Cos(t * 1.5f) * 5f);

            float pulse = nearPlayer
                ? 1.08f + Mathf.Sin(t * 5.2f) * 0.07f
                : 1.0f + Mathf.Sin(t * 2.6f) * 0.04f;
            transform.localScale = _baseScale * pulse;
        }
    }
}
