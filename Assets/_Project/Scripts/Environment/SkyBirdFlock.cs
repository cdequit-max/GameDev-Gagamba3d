using UnityEngine;

namespace Project.Environment
{
    /// <summary>
    /// Animates low-poly bird flocks soaring along figure-eight sky orbits with wing flaps and glide intervals.
    /// </summary>
    public class SkyBirdFlock : MonoBehaviour
    {
        [System.Serializable]
        public struct BirdActor
        {
            public Transform root;
            public Transform leftWing;
            public Transform rightWing;
            public Vector3 orbitCenter;
            public float radiusX;
            public float radiusZ;
            public float baseAltitude;
            public float verticalWave;
            public float angularSpeed;
            public float angle;
            public float flapPhase;
            public float flapSpeed;
        }

        [SerializeField] private BirdActor[] birds;
        private float _nightFactor;

        public void Configure(BirdActor[] actors)
        {
            birds = actors;
        }

        public void SetNightFactor(float nightFactor)
        {
            _nightFactor = Mathf.Clamp01(nightFactor);
        }

        private void Update()
        {
            if (birds == null || birds.Length == 0) return;

            float dt = Application.isPlaying ? Time.deltaTime : 0f;
            float speedScale = Mathf.Lerp(1f, 0.55f, _nightFactor);
            float altBoost = _nightFactor * 14f;

            for (int i = 0; i < birds.Length; i++)
            {
                BirdActor b = birds[i];
                if (b.root == null) continue;

                b.angle += b.angularSpeed * speedScale * dt;
                b.flapPhase += b.flapSpeed * speedScale * dt;
                birds[i] = b;

                float x = b.orbitCenter.x + Mathf.Cos(b.angle) * b.radiusX;
                float z = b.orbitCenter.z + Mathf.Sin(b.angle * 2f) * (b.radiusZ * 0.55f);
                float y = b.baseAltitude + altBoost + Mathf.Sin(b.angle * 1.5f) * b.verticalWave;
                Vector3 pos = new Vector3(x, y, z);

                float nextAng = b.angle + Mathf.Sign(b.angularSpeed) * 0.04f;
                float nx = b.orbitCenter.x + Mathf.Cos(nextAng) * b.radiusX;
                float nz = b.orbitCenter.z + Mathf.Sin(nextAng * 2f) * (b.radiusZ * 0.55f);
                float ny = b.baseAltitude + altBoost + Mathf.Sin(nextAng * 1.5f) * b.verticalWave;
                Vector3 vel = new Vector3(nx - x, ny - y, nz - z);

                b.root.position = pos;
                if (vel.sqrMagnitude > 0.0001f)
                {
                    float bank = Mathf.Clamp(Mathf.Sin(b.angle * 2f) * 18f, -24f, 24f);
                    Quaternion look = Quaternion.LookRotation(vel.normalized, Vector3.up);
                    b.root.rotation = look * Quaternion.Euler(0f, 0f, -bank);
                }

                // Alternate active flapping bursts with calm outstretched gliding
                float cycle = Mathf.Repeat(b.flapPhase * 0.08f, 1f);
                float flapBlend = cycle < 0.58f ? 1f : Mathf.Clamp01(1f - (cycle - 0.58f) * 6f);
                float wingAngle = Mathf.Lerp(9f, Mathf.Sin(b.flapPhase) * 38f, flapBlend);

                if (b.leftWing != null) b.leftWing.localRotation = Quaternion.Euler(0f, 0f, wingAngle);
                if (b.rightWing != null) b.rightWing.localRotation = Quaternion.Euler(0f, 0f, -wingAngle);
            }
        }
    }
}
