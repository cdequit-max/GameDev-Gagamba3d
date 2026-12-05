using UnityEngine;

namespace Project.Gagamba
{
    /// <summary>
    /// Provides real rigged 3D spider prefabs and species-specific URP Lit materials for wild and duel spiders.
    /// </summary>
    public class SpiderVisualRegistry : MonoBehaviour
    {
        private static SpiderVisualRegistry _instance;

        [Header("Base Spider Prefabs (0=Bronze, 1=Gold, 2=Obsidian, 3=Sand)")]
        [SerializeField] private GameObject[] basePrefabs;

        [Header("Species Materials (indexed by SpiderSpeciesId 0..7)")]
        [SerializeField] private Material[] speciesMaterials;

        public static SpiderVisualRegistry Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindAnyObjectByType<SpiderVisualRegistry>();
                }
                return _instance;
            }
        }

        private void Awake()
        {
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public GameObject InstantiateSpeciesSpider(SpiderSpeciesId id, float scale, bool isKing, Color auraColor, out Animator animator)
        {
            animator = null;
            if (basePrefabs == null || basePrefabs.Length == 0) return null;

            int prefabIdx = GetPrefabIndex(id);
            GameObject prefab = basePrefabs[Mathf.Clamp(prefabIdx, 0, basePrefabs.Length - 1)];
            if (prefab == null)
            {
                for (int i = 0; i < basePrefabs.Length; i++)
                {
                    if (basePrefabs[i] != null)
                    {
                        prefab = basePrefabs[i];
                        break;
                    }
                }
            }
            if (prefab == null) return null;

            GameObject instance = Instantiate(prefab);
            instance.name = $"SpiderModel_{id}";
            instance.transform.localScale = Vector3.one * scale;

            int matIdx = (int)id;
            if (speciesMaterials != null && matIdx >= 0 && matIdx < speciesMaterials.Length && speciesMaterials[matIdx] != null)
            {
                Material mat = speciesMaterials[matIdx];
                Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                    {
                        renderers[i].sharedMaterial = mat;
                    }
                }
            }

            animator = instance.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.Play("Idle", 0, Random.value);
            }

            if (isKing)
            {
                AttachRoyalCrown(instance.transform, auraColor);
            }

            return instance;
        }

        private static int GetPrefabIndex(SpiderSpeciesId id)
        {
            switch (id)
            {
                case SpiderSpeciesId.Talbos:
                    return 3;
                case SpiderSpeciesId.Kuryente:
                case SpiderSpeciesId.Bato:
                case SpiderSpeciesId.KidlatHari:
                    return 2;
                case SpiderSpeciesId.Hari:
                case SpiderSpeciesId.LakanBato:
                    return 1;
                default:
                    return 0;
            }
        }

        private static void AttachRoyalCrown(Transform spiderRoot, Color auraColor)
        {
            GameObject crown = new GameObject("KingCrown");
            crown.transform.SetParent(spiderRoot, false);
            crown.transform.localPosition = new Vector3(0f, 0.92f, 0.16f);

            Shader fx = Shader.Find("Sprites/Default");
            if (fx == null) return;
            Material crownMat = new Material(fx) { color = auraColor };

            for (int c = -1; c <= 1; c++)
            {
                GameObject spike = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spike.name = $"CrownSpike_{c}";
                DestroyImmediate(spike.GetComponent<Collider>());
                spike.transform.SetParent(crown.transform, false);
                spike.transform.localPosition = new Vector3(c * 0.14f, c == 0 ? 0.08f : 0.03f, 0f);
                spike.transform.localRotation = Quaternion.Euler(0f, 0f, -c * 18f);
                spike.transform.localScale = new Vector3(0.06f, c == 0 ? 0.24f : 0.18f, 0.06f);
                spike.GetComponent<MeshRenderer>().sharedMaterial = crownMat;
            }
        }
    }
}
