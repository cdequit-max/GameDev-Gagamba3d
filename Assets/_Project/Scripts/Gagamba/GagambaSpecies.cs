using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Gagamba
{
    public enum SpiderSpeciesId
    {
        Bahay,
        Talbos,
        Gumamela,
        Kuryente,
        Bato,
        Hari,
        KidlatHari,
        LakanBato
    }

    [Serializable]
    public class SpiderSpeciesData
    {
        public SpiderSpeciesId id;
        public string displayName;
        public string rarity;
        public bool isKing;
        public int requiredStickTier = 1;
        public Color bodyColor;
        public Color stripeColor;
        public Color auraColor;
        public bool hasNeonAura;
        public int baseHp;
        public int baseAtk;
        public float baseSpd;
        public int baseGrip;
        public float catchWindow;
    }

    [Serializable]
    public class SpiderInstance
    {
        public string uid;
        public SpiderSpeciesId speciesId;
        public string displayName;
        public string rarity;
        public Color bodyColor;
        public Color stripeColor;
        public Color auraColor;
        public bool hasNeonAura;
        public int level;
        public int xp;
        public int hp;
        public int maxHp;
        public int atk;
        public float spd;
        public int grip;
        public int maxGrip;
    }

    public static class GagambaCatalog
    {
        private static readonly SpiderSpeciesData[] SpeciesList =
        {
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Bahay,
                displayName = "Gagambang Bahay",
                rarity = "Karaniwan",
                isKing = false,
                requiredStickTier = 1,
                bodyColor = new Color(0.47f, 0.21f, 0.06f),
                stripeColor = new Color(0.85f, 0.47f, 0.02f),
                auraColor = new Color(0.99f, 0.88f, 0.28f),
                hasNeonAura = false,
                baseHp = 85,
                baseAtk = 15,
                baseSpd = 1.0f,
                baseGrip = 85,
                catchWindow = 0.24f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Talbos,
                displayName = "Gagambang Talbos",
                rarity = "Di-Karaniwan",
                isKing = false,
                requiredStickTier = 1,
                bodyColor = new Color(0.09f, 0.64f, 0.29f),
                stripeColor = new Color(0.53f, 0.94f, 0.67f),
                auraColor = new Color(0.29f, 0.87f, 0.50f),
                hasNeonAura = false,
                baseHp = 100,
                baseAtk = 18,
                baseSpd = 1.15f,
                baseGrip = 92,
                catchWindow = 0.20f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Gumamela,
                displayName = "Gagambang Gumamela",
                rarity = "Pambihira",
                isKing = false,
                requiredStickTier = 1,
                bodyColor = new Color(0.88f, 0.11f, 0.28f),
                stripeColor = new Color(0.99f, 0.64f, 0.69f),
                auraColor = new Color(0.96f, 0.25f, 0.37f),
                hasNeonAura = true,
                baseHp = 118,
                baseAtk = 22,
                baseSpd = 1.25f,
                baseGrip = 98,
                catchWindow = 0.17f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Kuryente,
                displayName = "Gagambang Kuryente",
                rarity = "Pambihira",
                isKing = false,
                requiredStickTier = 2,
                bodyColor = new Color(0.15f, 0.39f, 0.92f),
                stripeColor = new Color(0.98f, 0.80f, 0.08f),
                auraColor = new Color(0.22f, 0.74f, 0.97f),
                hasNeonAura = true,
                baseHp = 112,
                baseAtk = 25,
                baseSpd = 1.38f,
                baseGrip = 95,
                catchWindow = 0.16f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Bato,
                displayName = "Gagambang Bato",
                rarity = "Napakabihira",
                isKing = false,
                requiredStickTier = 2,
                bodyColor = new Color(0.32f, 0.32f, 0.36f),
                stripeColor = new Color(0.83f, 0.83f, 0.85f),
                auraColor = new Color(0.75f, 0.52f, 0.99f),
                hasNeonAura = true,
                baseHp = 145,
                baseAtk = 24,
                baseSpd = 0.95f,
                baseGrip = 118,
                catchWindow = 0.14f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.Hari,
                displayName = "Gagambang Hari",
                rarity = "Hari",
                isKing = true,
                requiredStickTier = 2,
                bodyColor = new Color(0.73f, 0.11f, 0.11f),
                stripeColor = new Color(0.98f, 0.80f, 0.08f),
                auraColor = new Color(0.98f, 0.80f, 0.08f),
                hasNeonAura = true,
                baseHp = 175,
                baseAtk = 31,
                baseSpd = 1.30f,
                baseGrip = 130,
                catchWindow = 0.12f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.KidlatHari,
                displayName = "Haring Kidlat",
                rarity = "Hari ng Kidlat",
                isKing = true,
                requiredStickTier = 3,
                bodyColor = new Color(0.08f, 0.24f, 0.72f),
                stripeColor = new Color(0.20f, 0.92f, 1.00f),
                auraColor = new Color(0.20f, 0.92f, 1.00f),
                hasNeonAura = true,
                baseHp = 190,
                baseAtk = 36,
                baseSpd = 1.48f,
                baseGrip = 138,
                catchWindow = 0.11f
            },
            new SpiderSpeciesData
            {
                id = SpiderSpeciesId.LakanBato,
                displayName = "Haring Lakan-Bato",
                rarity = "Hari ng Bato",
                isKing = true,
                requiredStickTier = 3,
                bodyColor = new Color(0.18f, 0.14f, 0.26f),
                stripeColor = new Color(0.84f, 0.52f, 0.98f),
                auraColor = new Color(0.84f, 0.52f, 0.98f),
                hasNeonAura = true,
                baseHp = 230,
                baseAtk = 33,
                baseSpd = 1.10f,
                baseGrip = 160,
                catchWindow = 0.11f
            }
        };

        public static SpiderSpeciesData GetSpecies(SpiderSpeciesId id)
        {
            for (int i = 0; i < SpeciesList.Length; i++)
            {
                if (SpeciesList[i].id == id) return SpeciesList[i];
            }
            return SpeciesList[0];
        }

        public static SpiderInstance CreateInstance(SpiderSpeciesId id, int level = 1)
        {
            SpiderSpeciesData sp = GetSpecies(id);
            float scale = 1f + (level - 1) * 0.16f;
            int maxHp = Mathf.RoundToInt(sp.baseHp * scale);
            int maxGrip = Mathf.RoundToInt(sp.baseGrip * scale);

            return new SpiderInstance
            {
                uid = Guid.NewGuid().ToString("N").Substring(0, 8),
                speciesId = sp.id,
                displayName = sp.displayName,
                rarity = sp.rarity,
                bodyColor = sp.bodyColor,
                stripeColor = sp.stripeColor,
                auraColor = sp.auraColor,
                hasNeonAura = sp.hasNeonAura,
                level = level,
                xp = 0,
                hp = maxHp,
                maxHp = maxHp,
                atk = Mathf.RoundToInt(sp.baseAtk * scale),
                spd = Mathf.Round(sp.baseSpd * (1f + (level - 1) * 0.05f) * 100f) / 100f,
                grip = maxGrip,
                maxGrip = maxGrip
            };
        }
    }

    public static class SpiderModelBuilder
    {
        public static GameObject BuildSpeciesSpider(
            SpiderSpeciesId id,
            string name,
            float realScale,
            float fallbackScale,
            out List<Transform> legs,
            out Animator spiderAnimator)
        {
            legs = new List<Transform>();
            spiderAnimator = null;

            SpiderSpeciesData sp = GagambaCatalog.GetSpecies(id);
            SpiderVisualRegistry registry = SpiderVisualRegistry.Instance;
            if (registry != null)
            {
                GameObject realModel = registry.InstantiateSpeciesSpider(id, realScale, sp.isKing, sp.auraColor, out spiderAnimator);
                if (realModel != null)
                {
                    realModel.name = name;
                    return realModel;
                }
            }

            return BuildSpiderModel(name, sp.bodyColor, sp.stripeColor, sp.auraColor, sp.hasNeonAura, fallbackScale, out legs, sp.isKing);
        }

        public static GameObject BuildSpiderModel(string name, Color bodyColor, Color stripeColor, Color auraColor, bool hasAura, float scale, out List<Transform> legs, bool isKing = false)
        {
            legs = new List<Transform>();
            GameObject root = new GameObject(name);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            Shader fx = Shader.Find("Sprites/Default");
            Material bodyMat = new Material(lit) { color = bodyColor };
            Material stripeMat = new Material(lit) { color = stripeColor };
            Material legMat = new Material(lit) { color = Color.Lerp(bodyColor, Color.black, 0.25f) };
            Material jointMat = new Material(lit) { color = hasAura ? auraColor : stripeColor };
            Material eyeMat = new Material(fx) { color = isKing ? auraColor : Color.white };
            Material fangMat = new Material(lit) { color = new Color(0.92f, 0.90f, 0.85f) };

            // Sculpted Abdomen + Dorsal Armor Plates + Spinneret
            GameObject abdomen = CreatePart(PrimitiveType.Sphere, "Abdomen", root.transform, new Vector3(0f, 0.25f * scale, -0.26f * scale), new Vector3(0.46f, 0.35f, 0.56f) * scale, bodyMat);
            CreatePart(PrimitiveType.Sphere, "DorsalPlate1", abdomen.transform, new Vector3(0f, 0.34f, 0.05f), new Vector3(0.72f, 0.35f, 0.42f), stripeMat);
            CreatePart(PrimitiveType.Sphere, "DorsalPlate2", abdomen.transform, new Vector3(0f, 0.30f, -0.28f), new Vector3(0.52f, 0.28f, 0.30f), stripeMat);
            CreatePart(PrimitiveType.Sphere, "Spinneret", abdomen.transform, new Vector3(0f, -0.05f, -0.50f), new Vector3(0.24f, 0.22f, 0.24f), legMat);

            // Sculpted Cephalothorax + Pedicel waist
            CreatePart(PrimitiveType.Sphere, "Waist", root.transform, new Vector3(0f, 0.21f * scale, -0.02f * scale), new Vector3(0.16f, 0.14f, 0.16f) * scale, legMat);
            CreatePart(PrimitiveType.Sphere, "Thorax", root.transform, new Vector3(0f, 0.21f * scale, 0.15f * scale), new Vector3(0.32f, 0.24f, 0.32f) * scale, bodyMat);

            // 4 Compound Eyes + 2 Fangs (Chelicerae)
            CreatePart(PrimitiveType.Sphere, "EyeMainL", root.transform, new Vector3(-0.065f * scale, 0.24f * scale, 0.285f * scale), new Vector3(0.065f, 0.065f, 0.05f) * scale, eyeMat);
            CreatePart(PrimitiveType.Sphere, "EyeMainR", root.transform, new Vector3(0.065f * scale, 0.24f * scale, 0.285f * scale), new Vector3(0.065f, 0.065f, 0.05f) * scale, eyeMat);
            CreatePart(PrimitiveType.Sphere, "EyeSideL", root.transform, new Vector3(-0.12f * scale, 0.25f * scale, 0.24f * scale), new Vector3(0.04f, 0.04f, 0.04f) * scale, eyeMat);
            CreatePart(PrimitiveType.Sphere, "EyeSideR", root.transform, new Vector3(0.12f * scale, 0.25f * scale, 0.24f * scale), new Vector3(0.04f, 0.04f, 0.04f) * scale, eyeMat);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject fang = CreatePart(PrimitiveType.Capsule, "Fang", root.transform, new Vector3(side * 0.055f * scale, 0.14f * scale, 0.30f * scale), new Vector3(0.038f, 0.07f, 0.038f) * scale, fangMat);
                fang.transform.localRotation = Quaternion.Euler(35f, 0f, -side * 12f);
            }

            // Royal Crown Crest for Spider Kings
            if (isKing)
            {
                Material crownMat = new Material(fx) { color = auraColor };
                for (int c = -1; c <= 1; c++)
                {
                    GameObject spike = CreatePart(PrimitiveType.Cube, $"CrownSpike_{c}", root.transform, new Vector3(c * 0.08f * scale, 0.38f * scale, 0.15f * scale), new Vector3(0.04f, 0.14f, 0.04f) * scale, crownMat);
                    spike.transform.localRotation = Quaternion.Euler(0f, 0f, -c * 18f);
                }
            }

            // 8 Structured 3-Segment Articulated Spider Legs (Femur -> Knee Joint -> Tibia -> Foot Tip)
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    GameObject pivot = new GameObject($"LegPivot_{(side < 0 ? "L" : "R")}_{i}");
                    pivot.transform.SetParent(root.transform, false);
                    pivot.transform.localPosition = new Vector3(side * 0.12f * scale, 0.20f * scale, (0.16f - i * 0.08f) * scale);
                    float yaw = side * (42f - i * 26f);
                    pivot.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

                    GameObject femur = CreatePart(PrimitiveType.Cube, "Femur", pivot.transform, new Vector3(side * 0.17f * scale, 0.11f * scale, 0f), new Vector3(0.34f, 0.052f, 0.052f) * scale, legMat);
                    femur.transform.localRotation = Quaternion.Euler(0f, 0f, side * 32f);

                    CreatePart(PrimitiveType.Sphere, "Knee", pivot.transform, new Vector3(side * 0.31f * scale, 0.19f * scale, 0f), Vector3.one * (0.068f * scale), jointMat);

                    GameObject tibia = CreatePart(PrimitiveType.Cube, "Tibia", pivot.transform, new Vector3(side * 0.40f * scale, -0.02f * scale, 0f), new Vector3(0.044f, 0.42f, 0.044f) * scale, legMat);
                    tibia.transform.localRotation = Quaternion.Euler(0f, 0f, -side * 20f);

                    CreatePart(PrimitiveType.Sphere, "FootTip", pivot.transform, new Vector3(side * 0.46f * scale, -0.21f * scale, 0f), Vector3.one * (0.045f * scale), jointMat);
                    legs.Add(pivot.transform);
                }
            }

            return root;
        }

        private static GameObject CreatePart(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;
            part.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return part;
        }
    }
}
