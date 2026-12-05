using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Project.Environment
{
    /// <summary>
    /// Builds spatial chunked grass meshes from compact tuft placements and feeds player position to the wind shader.
    /// </summary>
    [ExecuteAlways]
    public class WindGrassField : MonoBehaviour
    {
        [System.Serializable]
        public struct GrassTuftData
        {
            public Vector3 position;
            public Vector3 normal;
            public float yaw;
            public float scaleXZ;
            public float scaleY;
            public byte shadeIndex;
        }

        [SerializeField] private Mesh baseTuftMesh;
        [SerializeField] private Material[] grassMaterials;
        [SerializeField] private float chunkSize = 24f;
        [SerializeField] private GrassTuftData[] tufts;

        private static readonly int PlayerPosPropId = Shader.PropertyToID("_GrassPlayerPos");
        private readonly List<Mesh> _runtimeMeshes = new List<Mesh>();
        private Transform _playerTransform;

        public int TuftCount => tufts != null ? tufts.Length : 0;

        public void Configure(Mesh mesh, Material[] materials, GrassTuftData[] tuftData)
        {
            baseTuftMesh = mesh;
            grassMaterials = materials;
            tufts = tuftData;
            RebuildChunks();
        }

        public int RemoveInRadius(Vector3 worldPos, float radius)
        {
            if (tufts == null || tufts.Length == 0) return 0;

            float radiusSq = radius * radius;
            var kept = new List<GrassTuftData>(tufts.Length);
            int removed = 0;
            for (int i = 0; i < tufts.Length; i++)
            {
                float dx = tufts[i].position.x - worldPos.x;
                float dz = tufts[i].position.z - worldPos.z;
                if (dx * dx + dz * dz <= radiusSq)
                {
                    removed++;
                }
                else
                {
                    kept.Add(tufts[i]);
                }
            }

            if (removed > 0)
            {
                tufts = kept.ToArray();
                RebuildChunks();
            }
            return removed;
        }

        private void OnEnable()
        {
            Shader.SetGlobalVector(PlayerPosPropId, new Vector4(0f, -9999f, 0f, 0f));
            if (tufts != null && tufts.Length > 0 && !HasValidChunks())
            {
                RebuildChunks();
            }
        }

        private bool HasValidChunks()
        {
            if (_runtimeMeshes.Count == 0) return false;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child != null && child.name.StartsWith("GrassChunk_"))
                {
                    MeshFilter mf = child.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) return true;
                }
            }
            return false;
        }

        private void OnDisable()
        {
            CleanupChunks();
        }

        private void OnDestroy()
        {
            CleanupChunks();
            Shader.SetGlobalVector(PlayerPosPropId, new Vector4(0f, -9999f, 0f, 0f));
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (_playerTransform == null)
            {
                GameObject player = GameObject.Find("Player");
                if (player != null) _playerTransform = player.transform;
            }

            if (_playerTransform != null)
            {
                Vector3 p = _playerTransform.position;
                Shader.SetGlobalVector(PlayerPosPropId, new Vector4(p.x, p.y, p.z, 1f));
            }
            else
            {
                Shader.SetGlobalVector(PlayerPosPropId, new Vector4(0f, -9999f, 0f, 0f));
            }
        }

        public void RebuildChunks()
        {
            CleanupChunks();
            if (baseTuftMesh == null || grassMaterials == null || grassMaterials.Length == 0 || tufts == null || tufts.Length == 0)
            {
                return;
            }

            Vector3[] srcVerts = baseTuftMesh.vertices;
            Vector3[] srcNorms = baseTuftMesh.normals;
            Vector2[] srcUvs = baseTuftMesh.uv;
            int[] srcTris = baseTuftMesh.triangles;
            if (srcVerts == null || srcVerts.Length == 0 || srcTris == null || srcTris.Length == 0)
            {
                return;
            }

            bool hasNorms = srcNorms != null && srcNorms.Length == srcVerts.Length;
            bool hasUvs = srcUvs != null && srcUvs.Length == srcVerts.Length;
            float invChunk = 1f / Mathf.Max(4f, chunkSize);

            var buckets = new Dictionary<long, List<int>>();
            for (int i = 0; i < tufts.Length; i++)
            {
                int cx = Mathf.FloorToInt(tufts[i].position.x * invChunk);
                int cz = Mathf.FloorToInt(tufts[i].position.z * invChunk);
                int shade = Mathf.Clamp(tufts[i].shadeIndex, 0, grassMaterials.Length - 1);
                long key = PackBucketKey(cx, cz, shade);
                if (!buckets.TryGetValue(key, out List<int> list))
                {
                    list = new List<int>(64);
                    buckets[key] = list;
                }
                list.Add(i);
            }

            int vertPerTuft = srcVerts.Length;
            int triPerTuft = srcTris.Length;

            foreach (KeyValuePair<long, List<int>> kvp in buckets)
            {
                UnpackBucketKey(kvp.Key, out int cx, out int cz, out int shade);
                List<int> indices = kvp.Value;
                int count = indices.Count;
                int totalVerts = count * vertPerTuft;
                int totalTris = count * triPerTuft;

                Vector3[] outVerts = new Vector3[totalVerts];
                Vector3[] outNorms = new Vector3[totalVerts];
                Vector2[] outUvs = new Vector2[totalVerts];
                int[] outTris = new int[totalTris];

                int vCursor = 0;
                int tCursor = 0;

                for (int k = 0; k < count; k++)
                {
                    GrassTuftData t = tufts[indices[k]];
                    Vector3 upN = t.normal.sqrMagnitude > 0.001f ? t.normal.normalized : Vector3.up;
                    Quaternion rot = Quaternion.FromToRotation(Vector3.up, upN) * Quaternion.Euler(0f, t.yaw, 0f);
                    Vector3 scale = new Vector3(t.scaleXZ, t.scaleY, t.scaleXZ);
                    Vector3 localPos = transform.InverseTransformPoint(t.position - upN * 0.03f);
                    Matrix4x4 trs = Matrix4x4.TRS(localPos, rot, scale);

                    int baseVertIndex = vCursor;
                    for (int v = 0; v < vertPerTuft; v++)
                    {
                        outVerts[vCursor] = trs.MultiplyPoint3x4(srcVerts[v]);
                        outNorms[vCursor] = hasNorms ? (rot * srcNorms[v]).normalized : upN;
                        outUvs[vCursor] = hasUvs ? srcUvs[v] : Vector2.zero;
                        vCursor++;
                    }

                    for (int ti = 0; ti < triPerTuft; ti++)
                    {
                        outTris[tCursor++] = baseVertIndex + srcTris[ti];
                    }
                }

                Mesh chunkMesh = new Mesh
                {
                    name = $"GrassChunkMesh_{cx}_{cz}_{shade}",
                    hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild
                };
                if (totalVerts > 65000)
                {
                    chunkMesh.indexFormat = IndexFormat.UInt32;
                }
                chunkMesh.SetVertices(outVerts);
                chunkMesh.SetNormals(outNorms);
                chunkMesh.SetUVs(0, outUvs);
                chunkMesh.SetTriangles(outTris, 0, true);
                chunkMesh.RecalculateBounds();
                chunkMesh.UploadMeshData(true);
                _runtimeMeshes.Add(chunkMesh);

                GameObject chunkGo = new GameObject($"GrassChunk_{cx}_{cz}_S{shade}")
                {
                    layer = 0,
                    hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild
                };
                chunkGo.transform.SetParent(transform, false);

                MeshFilter mf = chunkGo.AddComponent<MeshFilter>();
                mf.sharedMesh = chunkMesh;

                MeshRenderer mr = chunkGo.AddComponent<MeshRenderer>();
                mr.sharedMaterial = grassMaterials[shade];
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = true;
            }
        }

        private void CleanupChunks()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child != null && child.name.StartsWith("GrassChunk_"))
                {
                    if (Application.isPlaying) Destroy(child.gameObject);
                    else DestroyImmediate(child.gameObject);
                }
            }

            for (int i = 0; i < _runtimeMeshes.Count; i++)
            {
                if (_runtimeMeshes[i] != null)
                {
                    if (Application.isPlaying) Destroy(_runtimeMeshes[i]);
                    else DestroyImmediate(_runtimeMeshes[i]);
                }
            }
            _runtimeMeshes.Clear();
        }

        private static long PackBucketKey(int cx, int cz, int shade)
        {
            long ux = (long)(cx + 32768) & 0xFFFFL;
            long uz = (long)(cz + 32768) & 0xFFFFL;
            long us = (long)(shade & 0xFF);
            return (us << 32) | (ux << 16) | uz;
        }

        private static void UnpackBucketKey(long key, out int cx, out int cz, out int shade)
        {
            int uz = (int)(key & 0xFFFFL);
            int ux = (int)((key >> 16) & 0xFFFFL);
            shade = (int)((key >> 32) & 0xFFL);
            cx = ux - 32768;
            cz = uz - 32768;
        }
    }
}
