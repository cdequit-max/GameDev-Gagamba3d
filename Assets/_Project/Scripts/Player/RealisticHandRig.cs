using System.Collections.Generic;
using UnityEngine;

namespace Project.Player
{
    public enum HandPoseMode
    {
        Relaxed,
        GripHandle,
        HoldMatchbox,
        WaveOpen,
        TalkGesture,
        SprintClench
    }

    /// <summary>
    /// Procedural anatomical hands with sculpted palm, wrist cuff, and 5 articulated fingers + nails.
    /// Attaches safely via a scale-compensated root so collapsing blocky avatar hand bones never shrinks it.
    /// </summary>
    public class RealisticHandRig : MonoBehaviour
    {
        private sealed class FingerRig
        {
            public Transform ProxJoint;
            public Transform MidJoint;
            public Transform DistJoint;
            public Quaternion BaseLocalRot;
            public Vector3 RestCurl; // x = prox, y = mid, z = dist
            public float SplaySign;
            public float CurProx;
            public float CurMid;
            public float CurDist;
            public float CurSplay;
        }

        private sealed class HandVisual
        {
            public Transform Root;
            public Transform PalmAnchor;
            public readonly FingerRig[] Fingers = new FingerRig[5]; // 0=Thumb,1=Index,2=Middle,3=Ring,4=Pinky
            public float SmoothedScale = 1f;
        }

        private static Mesh _wristCuffMesh;
        private static Mesh _rightPalmMesh;
        private static Mesh _leftPalmMesh;
        private static Mesh _phalanxMesh;
        private static Mesh _nailMesh;

        private Transform _leftLowerArm;
        private Transform _leftHandBone;
        private Transform _rightLowerArm;
        private Transform _rightHandBone;

        private Transform _handsRoot;
        private HandVisual _leftVisual;
        private HandVisual _rightVisual;
        private Material _skinMat;
        private Material _nailMat;
        private float _scaleMultiplier = 1f;
        private bool _initialized;

        public Transform LeftPalmAnchor => _leftVisual != null ? _leftVisual.PalmAnchor : null;
        public Transform RightPalmAnchor => _rightVisual != null ? _rightVisual.PalmAnchor : null;

        public Vector3 LeftGripWorldPosition
        {
            get
            {
                if (_leftVisual != null && _leftVisual.PalmAnchor != null) return _leftVisual.PalmAnchor.position;
                if (_leftHandBone != null) return _leftHandBone.position;
                return transform.position;
            }
        }

        public Vector3 RightGripWorldPosition
        {
            get
            {
                if (_rightVisual != null && _rightVisual.PalmAnchor != null) return _rightVisual.PalmAnchor.position;
                if (_rightHandBone != null) return _rightHandBone.position;
                return transform.position;
            }
        }

        public void Initialize(
            Transform leftLowerArm,
            Transform leftHand,
            Transform rightLowerArm,
            Transform rightHand,
            int layer,
            float scaleMultiplier = 1.0f,
            float skinWarmthVariation = 0f)
        {
            _leftLowerArm = leftLowerArm;
            _leftHandBone = leftHand;
            _rightLowerArm = rightLowerArm;
            _rightHandBone = rightHand;
            _scaleMultiplier = Mathf.Clamp(scaleMultiplier, 0.5f, 1.8f);

            if (_initialized && _handsRoot != null)
            {
                EnsureVisibleAndLayer(layer);
                return;
            }

            CreateMaterials(skinWarmthVariation);
            EnsureStaticMeshes();

            Transform existing = transform.Find("RealisticHandsRoot");
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            GameObject rootGo = new GameObject("RealisticHandsRoot");
            rootGo.transform.SetParent(transform, false);
            _handsRoot = rootGo.transform;
            CompensateRootScale();

            _leftVisual = BuildHandVisual("LeftRealisticHand", false);
            _rightVisual = BuildHandVisual("RightRealisticHand", true);

            EnsureVisibleAndLayer(layer);
            _initialized = true;
        }

        public void EnsureVisibleAndLayer(int layer)
        {
            if (_handsRoot == null) return;
            SetLayerAndRenderersRecursive(_handsRoot, layer);
        }

        private static void SetLayerAndRenderersRecursive(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            MeshRenderer mr = t.GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = true;
            for (int i = 0; i < t.childCount; i++)
            {
                SetLayerAndRenderersRecursive(t.GetChild(i), layer);
            }
        }

        public void UpdateHands(
            Vector3 leftBackHintWorld,
            HandPoseMode leftPose,
            float leftActionIntensity,
            Vector3 rightBackHintWorld,
            HandPoseMode rightPose,
            float rightActionIntensity,
            float animTime,
            float dt)
        {
            if (!_initialized || _handsRoot == null) return;
            CompensateRootScale();

            if (_leftHandBone != null) _leftHandBone.localScale = Vector3.one * 0.06f;
            if (_rightHandBone != null) _rightHandBone.localScale = Vector3.one * 0.06f;

            UpdateSingleHand(_leftVisual, _leftLowerArm, _leftHandBone, leftBackHintWorld, leftPose, leftActionIntensity, animTime, dt, false);
            UpdateSingleHand(_rightVisual, _rightLowerArm, _rightHandBone, rightBackHintWorld, rightPose, rightActionIntensity, animTime, dt, true);
        }

        private void CompensateRootScale()
        {
            if (_handsRoot == null) return;
            Vector3 ls = transform.localScale;
            _handsRoot.localRotation = Quaternion.identity;
            _handsRoot.localScale = new Vector3(
                1f / Mathf.Max(0.01f, Mathf.Abs(ls.x)),
                1f / Mathf.Max(0.01f, Mathf.Abs(ls.y)),
                1f / Mathf.Max(0.01f, Mathf.Abs(ls.z)));
        }

        private void UpdateSingleHand(
            HandVisual hand,
            Transform lowerArm,
            Transform handBone,
            Vector3 backHintWorld,
            HandPoseMode pose,
            float actionIntensity,
            float animTime,
            float dt,
            bool isRight)
        {
            if (hand == null || hand.Root == null) return;
            if (lowerArm == null || handBone == null)
            {
                hand.Root.gameObject.SetActive(false);
                return;
            }

            if (!hand.Root.gameObject.activeSelf) hand.Root.gameObject.SetActive(true);

            Vector3 armVec = handBone.position - lowerArm.position;
            float forearmLen = armVec.magnitude;
            if (forearmLen < 0.001f) return;

            Vector3 forward = armVec / forearmLen;
            Vector3 projectedUp = Vector3.ProjectOnPlane(backHintWorld, forward);
            if (projectedUp.sqrMagnitude < 0.0004f)
            {
                Vector3 fallbackUp = Mathf.Abs(Vector3.Dot(forward, Vector3.up)) > 0.9f ? transform.forward : Vector3.up;
                projectedUp = Vector3.ProjectOnPlane(fallbackUp, forward);
            }
            Vector3 up = projectedUp.sqrMagnitude > 0.0001f ? projectedUp.normalized : transform.up;

            float targetScale = Mathf.Clamp(forearmLen / 0.24f, 0.42f, 1.38f) * _scaleMultiplier;
            hand.SmoothedScale = hand.SmoothedScale <= 0.01f
                ? targetScale
                : Mathf.Lerp(hand.SmoothedScale, targetScale, dt > 0f ? Mathf.Clamp01(dt * 18f) : 1f);

            hand.Root.position = handBone.position - forward * (0.014f * hand.SmoothedScale);
            hand.Root.rotation = Quaternion.LookRotation(forward, up);
            hand.Root.localScale = Vector3.one * hand.SmoothedScale;

            ApplyFingerPose(hand, pose, actionIntensity, animTime, dt, isRight);
        }

        private static void ApplyFingerPose(HandVisual hand, HandPoseMode pose, float actionIntensity, float animTime, float dt, bool isRight)
        {
            float blend = dt > 0f ? Mathf.Clamp01(dt * 16f) : 1f;
            float phaseOffset = isRight ? 0f : 1.15f;
            float breathe = Mathf.Sin(animTime * 2.4f + phaseOffset);

            for (int f = 0; f < 5; f++)
            {
                FingerRig finger = hand.Fingers[f];
                if (finger == null || finger.ProxJoint == null) continue;

                float tProx;
                float tMid;
                float tDist;
                float tSplay;

                switch (pose)
                {
                    case HandPoseMode.GripHandle:
                        if (f == 0)
                        {
                            tProx = 34f + actionIntensity * 8f;
                            tMid = 0f;
                            tDist = 38f + actionIntensity * 10f;
                            tSplay = 12f;
                        }
                        else
                        {
                            float tightness = 1f + actionIntensity * 0.14f;
                            float ladder = (f - 1) * 4.5f;
                            tProx = (54f + ladder) * tightness;
                            tMid = (68f + ladder * 0.8f) * tightness;
                            tDist = (44f + ladder * 0.5f) * tightness;
                            tSplay = finger.SplaySign * 1.5f;
                        }
                        break;

                    case HandPoseMode.HoldMatchbox:
                        if (f == 0)
                        {
                            tProx = 24f + breathe * 2f;
                            tMid = 0f;
                            tDist = 28f;
                            tSplay = 10f;
                        }
                        else if (f <= 2)
                        {
                            tProx = 30f + f * 3f + breathe * 1.5f;
                            tMid = 44f + f * 4f;
                            tDist = 28f + f * 2f;
                            tSplay = finger.SplaySign * 3.5f;
                        }
                        else
                        {
                            tProx = 42f + f * 4f;
                            tMid = 56f + f * 4f;
                            tDist = 36f;
                            tSplay = finger.SplaySign * 2f;
                        }
                        break;

                    case HandPoseMode.WaveOpen:
                        float waveRipple = Mathf.Sin(animTime * 7.5f - f * 0.55f);
                        if (f == 0)
                        {
                            tProx = 12f + waveRipple * 4f;
                            tMid = 0f;
                            tDist = 14f;
                            tSplay = -6f;
                        }
                        else
                        {
                            tProx = 8f + waveRipple * 6f;
                            tMid = 10f + waveRipple * 7f;
                            tDist = 8f + waveRipple * 5f;
                            tSplay = finger.SplaySign * 9.5f;
                        }
                        break;

                    case HandPoseMode.TalkGesture:
                        float beat = Mathf.Sin(actionIntensity + f * 0.45f);
                        if (f == 0)
                        {
                            tProx = 22f + beat * 8f;
                            tMid = 0f;
                            tDist = 24f + beat * 8f;
                            tSplay = 4f;
                        }
                        else
                        {
                            tProx = 22f + f * 5f + beat * 11f;
                            tMid = 26f + f * 6f + beat * 14f;
                            tDist = 18f + f * 4f + beat * 10f;
                            tSplay = finger.SplaySign * (4.5f + beat * 2f);
                        }
                        break;

                    case HandPoseMode.SprintClench:
                        if (f == 0)
                        {
                            tProx = 38f;
                            tMid = 0f;
                            tDist = 42f;
                            tSplay = 14f;
                        }
                        else
                        {
                            tProx = 72f + f * 3f;
                            tMid = 84f + f * 3f;
                            tDist = 56f + f * 2f;
                            tSplay = finger.SplaySign * 0.5f;
                        }
                        break;

                    default: // Relaxed natural curl cascade
                        if (f == 0)
                        {
                            tProx = 18f + breathe * 2.5f;
                            tMid = 0f;
                            tDist = 20f + breathe * 2f;
                            tSplay = 2f;
                        }
                        else
                        {
                            tProx = finger.RestCurl.x + breathe * 2.8f;
                            tMid = finger.RestCurl.y + breathe * 3.4f;
                            tDist = finger.RestCurl.z + breathe * 2.2f;
                            tSplay = finger.SplaySign * 3.2f;
                        }
                        break;
                }

                finger.CurProx = Mathf.Lerp(finger.CurProx, tProx, blend);
                finger.CurMid = Mathf.Lerp(finger.CurMid, tMid, blend);
                finger.CurDist = Mathf.Lerp(finger.CurDist, tDist, blend);
                finger.CurSplay = Mathf.Lerp(finger.CurSplay, tSplay, blend);

                finger.ProxJoint.localRotation = finger.BaseLocalRot * Quaternion.Euler(finger.CurProx, finger.CurSplay, 0f);
                if (finger.MidJoint != null)
                {
                    finger.MidJoint.localRotation = Quaternion.Euler(finger.CurMid, 0f, 0f);
                }
                if (finger.DistJoint != null)
                {
                    finger.DistJoint.localRotation = Quaternion.Euler(finger.CurDist, 0f, 0f);
                }
            }
        }

        private void CreateMaterials(float skinWarmthVariation)
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            if (lit == null) return;

            Color baseSkin = new Color(
                Mathf.Clamp01(0.90f + skinWarmthVariation * 0.5f),
                Mathf.Clamp01(0.71f + skinWarmthVariation * 0.3f),
                Mathf.Clamp01(0.56f - skinWarmthVariation * 0.2f),
                1f);

            _skinMat = new Material(lit);
            _skinMat.color = baseSkin;
            if (_skinMat.HasProperty("_BaseColor")) _skinMat.SetColor("_BaseColor", baseSkin);
            if (_skinMat.HasProperty("_Smoothness")) _skinMat.SetFloat("_Smoothness", 0.28f);
            if (_skinMat.HasProperty("_Metallic")) _skinMat.SetFloat("_Metallic", 0f);

            Color nailCol = Color.Lerp(baseSkin, new Color(0.96f, 0.84f, 0.79f, 1f), 0.72f);
            _nailMat = new Material(lit);
            _nailMat.color = nailCol;
            if (_nailMat.HasProperty("_BaseColor")) _nailMat.SetColor("_BaseColor", nailCol);
            if (_nailMat.HasProperty("_Smoothness")) _nailMat.SetFloat("_Smoothness", 0.52f);
            if (_nailMat.HasProperty("_Metallic")) _nailMat.SetFloat("_Metallic", 0f);
        }

        private HandVisual BuildHandVisual(string name, bool isRight)
        {
            HandVisual hand = new HandVisual();
            GameObject rootGo = new GameObject(name);
            rootGo.transform.SetParent(_handsRoot, false);
            hand.Root = rootGo.transform;

            GameObject cuffGo = new GameObject("WristCuff");
            cuffGo.transform.SetParent(hand.Root, false);
            cuffGo.AddComponent<MeshFilter>().sharedMesh = _wristCuffMesh;
            MeshRenderer cuffMr = cuffGo.AddComponent<MeshRenderer>();
            if (_skinMat != null) cuffMr.sharedMaterial = _skinMat;

            GameObject palmGo = new GameObject("Palm");
            palmGo.transform.SetParent(hand.Root, false);
            palmGo.AddComponent<MeshFilter>().sharedMesh = isRight ? _rightPalmMesh : _leftPalmMesh;
            MeshRenderer palmMr = palmGo.AddComponent<MeshRenderer>();
            if (_skinMat != null) palmMr.sharedMaterial = _skinMat;

            GameObject anchorGo = new GameObject("PalmAnchor");
            anchorGo.transform.SetParent(hand.Root, false);
            anchorGo.transform.localPosition = new Vector3(0f, -0.024f, 0.056f);
            anchorGo.transform.localRotation = Quaternion.identity;
            hand.PalmAnchor = anchorGo.transform;

            // medial points toward thumb side: Right hand thumb = -X, Left hand thumb = +X
            float medial = isRight ? -1f : 1f;

            // Thumb (2 phalanges + opposition angle)
            hand.Fingers[0] = BuildFinger(
                hand.Root, "Thumb",
                new Vector3(medial * 0.036f, -0.008f, 0.024f),
                Quaternion.Euler(14f, medial * 34f, -medial * 42f),
                0.028f, 0f, 0.022f, 0.0112f,
                new Vector3(18f, 0f, 20f), 0f, false);

            // Index
            hand.Fingers[1] = BuildFinger(
                hand.Root, "Index",
                new Vector3(medial * 0.0285f, 0.002f, 0.084f),
                Quaternion.Euler(0f, medial * 5.0f, 0f),
                0.034f, 0.023f, 0.018f, 0.0092f,
                new Vector3(16f, 22f, 14f), medial * 1.0f, true);

            // Middle
            hand.Fingers[2] = BuildFinger(
                hand.Root, "Middle",
                new Vector3(medial * 0.0095f, 0.004f, 0.088f),
                Quaternion.Euler(0f, 0f, 0f),
                0.038f, 0.026f, 0.019f, 0.0095f,
                new Vector3(22f, 28f, 18f), 0f, true);

            // Ring
            hand.Fingers[3] = BuildFinger(
                hand.Root, "Ring",
                new Vector3(medial * -0.0105f, 0.002f, 0.084f),
                Quaternion.Euler(0f, medial * -4.5f, 0f),
                0.035f, 0.024f, 0.018f, 0.0090f,
                new Vector3(28f, 34f, 22f), medial * -0.9f, true);

            // Pinky
            hand.Fingers[4] = BuildFinger(
                hand.Root, "Pinky",
                new Vector3(medial * -0.0285f, -0.001f, 0.077f),
                Quaternion.Euler(0f, medial * -9.5f, 0f),
                0.027f, 0.019f, 0.015f, 0.0078f,
                new Vector3(34f, 40f, 26f), medial * -1.8f, true);

            return hand;
        }

        private FingerRig BuildFinger(
            Transform palmRoot,
            string fingerName,
            Vector3 rootPos,
            Quaternion rootRot,
            float proxLen,
            float midLen,
            float distLen,
            float radius,
            Vector3 restCurl,
            float splaySign,
            bool hasMiddlePhalanx)
        {
            FingerRig rig = new FingerRig
            {
                BaseLocalRot = rootRot,
                RestCurl = restCurl,
                SplaySign = splaySign,
                CurProx = restCurl.x,
                CurMid = restCurl.y,
                CurDist = restCurl.z,
                CurSplay = splaySign * 3f
            };

            Transform curParent = palmRoot;

            GameObject proxJoint = new GameObject($"{fingerName}_ProxJoint");
            proxJoint.transform.SetParent(curParent, false);
            proxJoint.transform.localPosition = rootPos;
            proxJoint.transform.localRotation = rootRot;
            rig.ProxJoint = proxJoint.transform;

            CreatePhalanxSegment(proxJoint.transform, $"{fingerName}_ProxMesh", radius, proxLen);
            curParent = proxJoint.transform;

            if (hasMiddlePhalanx && midLen > 0.001f)
            {
                GameObject midJoint = new GameObject($"{fingerName}_MidJoint");
                midJoint.transform.SetParent(curParent, false);
                midJoint.transform.localPosition = new Vector3(0f, 0f, proxLen * 0.94f);
                midJoint.transform.localRotation = Quaternion.identity;
                rig.MidJoint = midJoint.transform;

                CreatePhalanxSegment(midJoint.transform, $"{fingerName}_MidMesh", radius * 0.90f, midLen);
                curParent = midJoint.transform;
            }

            float prevLen = hasMiddlePhalanx && midLen > 0.001f ? midLen : proxLen;
            GameObject distJoint = new GameObject($"{fingerName}_DistJoint");
            distJoint.transform.SetParent(curParent, false);
            distJoint.transform.localPosition = new Vector3(0f, 0f, prevLen * 0.94f);
            distJoint.transform.localRotation = Quaternion.identity;
            rig.DistJoint = distJoint.transform;

            float distRadius = radius * (hasMiddlePhalanx ? 0.80f : 0.86f);
            CreatePhalanxSegment(distJoint.transform, $"{fingerName}_DistMesh", distRadius, distLen);

            // Fingernail on dorsal distal tip
            GameObject nailGo = new GameObject($"{fingerName}_Nail");
            nailGo.transform.SetParent(distJoint.transform, false);
            nailGo.transform.localPosition = new Vector3(0f, distRadius * 0.68f, distLen * 0.58f);
            nailGo.transform.localScale = new Vector3(distRadius * 1.18f, distRadius * 0.28f, distLen * 0.56f);
            nailGo.AddComponent<MeshFilter>().sharedMesh = _nailMesh;
            MeshRenderer nailMr = nailGo.AddComponent<MeshRenderer>();
            if (_nailMat != null) nailMr.sharedMaterial = _nailMat;

            return rig;
        }

        private void CreatePhalanxSegment(Transform parent, string objName, float radius, float length)
        {
            GameObject go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = new Vector3(radius, radius * 0.92f, length);
            go.AddComponent<MeshFilter>().sharedMesh = _phalanxMesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            if (_skinMat != null) mr.sharedMaterial = _skinMat;
        }

        private void OnDestroy()
        {
            if (_skinMat != null)
            {
                Destroy(_skinMat);
                _skinMat = null;
            }
            if (_nailMat != null)
            {
                Destroy(_nailMat);
                _nailMat = null;
            }
        }

        private static void EnsureStaticMeshes()
        {
            if (_wristCuffMesh == null) _wristCuffMesh = BuildWristCuffMesh();
            if (_rightPalmMesh == null) _rightPalmMesh = BuildPalmMesh(true);
            if (_leftPalmMesh == null) _leftPalmMesh = BuildPalmMesh(false);
            if (_phalanxMesh == null) _phalanxMesh = BuildPhalanxMesh();
            if (_nailMesh == null) _nailMesh = BuildNailMesh();
        }

        private static Mesh BuildWristCuffMesh()
        {
            const int segs = 14;
            float[] zs = { -0.028f, -0.014f, 0.000f, 0.014f };
            float[] rx = { 0.032f, 0.031f, 0.029f, 0.0295f };
            float[] ry = { 0.024f, 0.023f, 0.0205f, 0.020f };

            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = segs + 1;

            for (int r = 0; r < zs.Length; r++)
            {
                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rx[r], Mathf.Sin(a) * ry[r], zs[r]));
                }
            }

            for (int r = 0; r < zs.Length - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int i0 = r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i1); tris.Add(i2);
                    tris.Add(i1); tris.Add(i3); tris.Add(i2);
                }
            }

            // Cap back of wrist inside sleeve
            int centerBack = verts.Count;
            verts.Add(new Vector3(0f, 0f, zs[0]));
            for (int s = 0; s < segs; s++)
            {
                tris.Add(centerBack);
                tris.Add(s + 1);
                tris.Add(s);
            }

            Mesh m = new Mesh { name = "RealisticHand_WristCuff" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildPalmMesh(bool isRight)
        {
            float medial = isRight ? -1f : 1f;
            const int rings = 7;
            const int segs = 18;
            var verts = new List<Vector3>();
            var tris = new List<int>();

            float[] ringZ = { -0.004f, 0.012f, 0.028f, 0.048f, 0.068f, 0.084f, 0.091f };
            float[] ringW = { 0.028f, 0.032f, 0.037f, 0.0385f, 0.039f, 0.0375f, 0.029f };
            float[] ringH = { 0.019f, 0.020f, 0.0195f, 0.0175f, 0.0155f, 0.0135f, 0.0085f };
            float[] thenarBulge = { 0.0f, 0.006f, 0.011f, 0.007f, 0.001f, 0.0f, 0.0f };

            int stride = segs + 1;
            for (int r = 0; r < rings; r++)
            {
                float z = ringZ[r];
                float w = ringW[r];
                float h = ringH[r];
                float tb = thenarBulge[r];

                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    float ca = Mathf.Cos(a);
                    float sa = Mathf.Sin(a);

                    // Squircle cross-section for natural flat palm and gently arched back of hand
                    float xSign = Mathf.Sign(ca);
                    float ySign = Mathf.Sign(sa);
                    float x = xSign * Mathf.Pow(Mathf.Abs(ca), 0.84f) * w;
                    float y = ySign * Mathf.Pow(Mathf.Abs(sa), 0.78f) * h;

                    // Subtle concave palmar cup near center of palm
                    if (sa < -0.15f && r >= 2 && r <= 4 && Mathf.Abs(ca) < 0.7f)
                    {
                        y += 0.0032f * (-sa);
                    }

                    // Fleshy thenar muscle pad on medial (thumb) lower palm
                    if (x * medial > 0.008f && sa < 0.35f)
                    {
                        x += medial * tb * 0.72f;
                        y -= tb * 0.58f;
                    }

                    // Subtle dorsal knuckle arch
                    if (r == 5 && sa > 0.1f)
                    {
                        y += 0.0022f * sa;
                    }

                    verts.Add(new Vector3(x, y, z));
                }
            }

            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int i0 = r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i1); tris.Add(i2);
                    tris.Add(i1); tris.Add(i3); tris.Add(i2);
                }
            }

            int wristCenter = verts.Count;
            verts.Add(new Vector3(0f, 0f, ringZ[0]));
            for (int s = 0; s < segs; s++)
            {
                tris.Add(wristCenter);
                tris.Add(s + 1);
                tris.Add(s);
            }

            int tipCenter = verts.Count;
            verts.Add(new Vector3(0f, 0.001f, ringZ[rings - 1] + 0.002f));
            int lastRing = (rings - 1) * stride;
            for (int s = 0; s < segs; s++)
            {
                tris.Add(tipCenter);
                tris.Add(lastRing + s);
                tris.Add(lastRing + s + 1);
            }

            Mesh m = new Mesh { name = isRight ? "RealisticHand_PalmR" : "RealisticHand_PalmL" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildPhalanxMesh()
        {
            const int rings = 7;
            const int segs = 10;
            float[] zs = { -0.06f, 0.05f, 0.28f, 0.58f, 0.84f, 0.96f, 1.04f };
            float[] radii = { 0.82f, 1.04f, 0.94f, 0.90f, 0.93f, 0.72f, 0.25f };

            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = segs + 1;

            for (int r = 0; r < rings; r++)
            {
                float rad = radii[r];
                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rad, Mathf.Sin(a) * rad, zs[r]));
                }
            }

            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int i0 = r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i1); tris.Add(i2);
                    tris.Add(i1); tris.Add(i3); tris.Add(i2);
                }
            }

            int baseCenter = verts.Count;
            verts.Add(new Vector3(0f, 0f, zs[0] - 0.02f));
            for (int s = 0; s < segs; s++)
            {
                tris.Add(baseCenter);
                tris.Add(s + 1);
                tris.Add(s);
            }

            int tipCenter = verts.Count;
            verts.Add(new Vector3(0f, 0f, zs[rings - 1] + 0.03f));
            int lastRing = (rings - 1) * stride;
            for (int s = 0; s < segs; s++)
            {
                tris.Add(tipCenter);
                tris.Add(lastRing + s);
                tris.Add(lastRing + s + 1);
            }

            Mesh m = new Mesh { name = "RealisticHand_Phalanx" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildNailMesh()
        {
            const int segs = 10;
            var verts = new List<Vector3>();
            var tris = new List<int>();

            verts.Add(new Vector3(0f, 0.35f, 0f));
            for (int s = 0; s <= segs; s++)
            {
                float a = (s / (float)segs) * Mathf.PI * 2f;
                float x = Mathf.Cos(a) * 0.5f;
                float z = Mathf.Sin(a) * 0.5f;
                float curveY = -0.25f * (x * x);
                verts.Add(new Vector3(x, curveY, z));
            }

            for (int s = 1; s <= segs; s++)
            {
                tris.Add(0);
                tris.Add(s + 1);
                tris.Add(s);
            }

            Mesh m = new Mesh { name = "RealisticHand_Nail" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }
    }
}
