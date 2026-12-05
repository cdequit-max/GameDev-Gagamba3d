using System.Collections.Generic;
using Project.Audio;
using Project.Environment;
using Project.Inventory;
using Project.NPC;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project.EditorTools
{
    [InitializeOnLoad]
    public static class FirstPersonPlayerSetup
    {
        private const string SwordsmanPrefabPath = "Assets/Standout7/LOWPO_Mercenary/Prefabs/Characters/Mercenary_Swordsman.prefab";
        private const string ArcherPrefabPath = "Assets/Standout7/LOWPO_Mercenary/Prefabs/Characters/Mercenary_Archer.prefab";
        private const string CaptainPrefabPath = "Assets/Standout7/LOWPO_Mercenary/Prefabs/Characters/Mercenary_Captain.prefab";
        private const string BroModelPrefabPath = "Assets/Low Poly Bros/Prefabs/BroModel.prefab";
        private const string StickPrefabPath = "Assets/_Project/Prefabs/Stick.prefab";
        private const string StickMatPath = "Assets/_Project/Materials/Stick_Mat.mat";
        private const string ViewModelLayerName = "ViewModel";
        private const string SkyPropsLayerName = "SkyProps";
        private const float DefaultEyeHeight = 1.6f;

        static FirstPersonPlayerSetup()
        {
            EditorApplication.delayCall += AutoSetupIfMissing;
        }

        private static void AutoSetupIfMissing()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            GameObject canvas = GameObject.Find("MainMenuCanvas");
            Transform statusPanelTransform = canvas != null ? canvas.transform.Find("GameplayHud/PlayerStatusPanel") : null;
            Image statusBg = statusPanelTransform != null ? statusPanelTransform.GetComponent<Image>() : null;
            Transform heartTransform = statusPanelTransform != null ? statusPanelTransform.Find("Icon_Heart") : null;
            Image heartImg = heartTransform != null ? heartTransform.GetComponent<Image>() : null;
            string playerIconPath = "Assets/_Project/Sprites/Icons/Icon_Player.png";
            string staminaIconPath = "Assets/_Project/Sprites/Icons/Icon_Stamina.png";
            string coinIconPath = "Assets/_Project/Sprites/Icons/Icon_Coin.png";
            Transform menuPanelTr = canvas != null ? canvas.transform.Find("MenuPanel") : null;
            Image menuBg = menuPanelTr != null ? menuPanelTr.GetComponent<Image>() : null;
            Transform nameRowTr = menuPanelTr != null ? menuPanelTr.Find("NameInputRow") : null;
            bool oldMenuLayout = nameRowTr != null && nameRowTr.GetComponent<RectTransform>().anchoredPosition.y < -195f;
            bool hasOldRoleBadge = menuPanelTr != null && menuPanelTr.Find("Card_0/RoleBadge") != null;
            bool missingMap = canvas == null
                || canvas.transform.Find("InteractiveMapModal") == null
                || canvas.transform.Find("InteractiveMapModal/MapTopBar") == null
                || canvas.GetComponent<InteractiveMapController>() == null;
            bool missingClockPanel = canvas == null || canvas.transform.Find("GameplayHud/ClockPanel") == null;
            bool missingUniqueNpcs = GameObject.Find("NPCs/ModernStreetKidsV9") == null;
            GameObject mikaCheck = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/Kid_Mika.prefab");
            bool oldGirlStyle = mikaCheck == null || mikaCheck.transform.Find("GirlStyleV2") == null;
            GameObject previewStageObj = GameObject.Find("CharacterPreviewStage");
            Transform prevSlot0 = previewStageObj != null ? previewStageObj.transform.Find("PreviewSlot_0") : null;
            bool backwardsPreview = false;
            if (prevSlot0 != null)
            {
                for (int ci = 0; ci < prevSlot0.childCount; ci++)
                {
                    Transform ch = prevSlot0.GetChild(ci);
                    if (ch != null && !ch.name.StartsWith("PreviewCamera"))
                    {
                        float yaw = Mathf.DeltaAngle(0f, ch.localEulerAngles.y);
                        if (Mathf.Abs(yaw) > 45f) backwardsPreview = true;
                        break;
                    }
                }
            }
            GameObject grassRootCheck = GameObject.Find("MapGrass");
            WindGrassField grassFieldCheck = grassRootCheck != null ? grassRootCheck.GetComponent<WindGrassField>() : null;
            bool missingGrass = grassRootCheck == null
                || grassRootCheck.transform.Find("GrassWindV3") == null
                || grassFieldCheck == null
                || grassFieldCheck.TuftCount == 0;
            bool missingHudThemeV4 = canvas == null
                || canvas.transform.Find("GameplayHud/HudThemeV4") == null
                || canvas.transform.Find("GameplayHud/BaryaHudPanel") == null;
            bool missingEnvironment = GameObject.Find("WorldEnvironment/EnvAtmosphereV1") == null;
            bool missingKidCards = menuPanelTr == null || menuPanelTr.Find("Card_3") == null;
            Transform compassCheck = canvas != null ? canvas.transform.Find("GameplayHud/CompassPanel") : null;
            Image compassBg = compassCheck != null ? compassCheck.GetComponent<Image>() : null;
            bool oldCompass = compassCheck == null || (compassBg != null && compassBg.enabled && compassBg.color.a > 0.05f);
            Transform dlgPanelCheck = canvas != null ? canvas.transform.Find("DialoguePanel") : null;
            bool oldDialogueSize = dlgPanelCheck == null || dlgPanelCheck.GetComponent<RectTransform>().sizeDelta.y < 260f;
            Transform guideBodyTr = menuPanelTr != null ? menuPanelTr.Find("MainMenuGuide/GuideBody") : null;
            TextMeshProUGUI guideBodyTmp = guideBodyTr != null ? guideBodyTr.GetComponent<TextMeshProUGUI>() : null;
            bool missingCoolMenuV2 = menuPanelTr == null
                || menuPanelTr.Find("CoolMenuV2") == null
                || menuPanelTr.Find("MainMenuGuide") == null
                || (guideBodyTmp != null && guideBodyTmp.text.Contains("L Leaderboard"));
            GameObject stickCheck = AssetDatabase.LoadAssetAtPath<GameObject>(StickPrefabPath);
            bool oldStickModel = stickCheck == null || stickCheck.transform.Find("SmoothSilkNetV2") == null;
            if (GameObject.Find("Player") == null
                || canvas == null
                || canvas.transform.Find("PausePanel") == null
                || canvas.transform.Find("MenuPanel/HeaderBar") == null
                || GameObject.Find("NPCs") == null
                || GameObject.Find("MapBoundaryWalls") == null
                || GameObject.Find("MapBoundaryWalls/PerimeterWalls") == null
                || canvas.transform.Find("DialoguePanel/MerchantShopRow") == null
                || canvas.transform.Find("BackpackPanel") == null
                || canvas.transform.Find("GameplayHud/MinimapFrame") == null
                || canvas.transform.Find("HotbarPanel") == null
                || Object.FindAnyObjectByType<GameAudioManager>() == null
                || (menuBg != null && menuBg.color.r > 0.2f)
                || oldMenuLayout
                || hasOldRoleBadge
                || missingMap
                || missingClockPanel
                || missingUniqueNpcs
                || oldGirlStyle
                || backwardsPreview
                || missingGrass
                || missingHudThemeV4
                || missingEnvironment
                || missingKidCards
                || oldCompass
                || oldDialogueSize
                || missingCoolMenuV2
                || oldStickModel
                || heartImg == null
                || heartImg.sprite == null
                || statusBg == null
                || statusBg.color.r > 0.3f
                || !System.IO.File.Exists(playerIconPath)
                || !System.IO.File.Exists(staminaIconPath)
                || !System.IO.File.Exists(coinIconPath))
            {
                SetupPlayer();
            }
        }

        [MenuItem("Tools/Setup First Person Player")]
        public static void SetupPlayer()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("FirstPersonPlayerSetup: Exit Play Mode before running setup.");
                return;
            }
            GameObject swordsmanPrefab = LoadPrefab(SwordsmanPrefabPath);
            GameObject archerPrefab = LoadPrefab(ArcherPrefabPath);
            if (swordsmanPrefab == null)
            {
                return;
            }

            PrepareSmoothKidMaterials(
                out List<Material> boyBodyMats,
                out List<Material> girlBodyMats,
                out List<Material> kidHairMats,
                out Material baseSkinMat);
            (GameObject carloPrefab, GameObject mikaPrefab, GameObject totoPrefab, GameObject liraPrefab) = EnsurePlayableKidPrefabs(
                swordsmanPrefab, archerPrefab, boyBodyMats, girlBodyMats, kidHairMats, baseSkinMat);

            int viewModelLayer = EnsureLayerExists(ViewModelLayerName);
            if (viewModelLayer < 0)
            {
                Debug.LogError($"FirstPersonPlayerSetup: No free user layer slot found for '{ViewModelLayerName}'.");
                return;
            }
            int skyPropsLayer = EnsureLayerExists(SkyPropsLayerName);

            Undo.SetCurrentGroupName("Setup First Person Player");
            int undoGroup = Undo.GetCurrentGroup();

            EnsureEventSystemUsesInputSystem();
            DisableExistingMainCameras();

            GameObject player = FindOrCreateRoot("Player");
            Vector3 spawnPos = FindGroundSpawnPosition(player);
            player.transform.position = spawnPos;

            CharacterController cc = EnsureComponent<CharacterController>(player);
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;

            PlayerController playerController = EnsureComponent<PlayerController>(player);

            GameObject cameraRig = FindOrCreateChild(player.transform, "CameraRig");
            cameraRig.transform.localPosition = new Vector3(0f, DefaultEyeHeight, 0f);
            cameraRig.transform.localRotation = Quaternion.identity;

            Camera baseCamera = SetupBaseCamera(cameraRig.transform, viewModelLayer);
            Camera overlayCamera = SetupOverlayCamera(baseCamera.transform, viewModelLayer);
            ConfigureCameraStack(baseCamera, overlayCamera);

            FirstPersonViewModel viewModel = SetupViewModel(player.transform, cameraRig.transform, carloPrefab, viewModelLayer);
            AssignPlayerControllerReferences(playerController, cameraRig.transform, viewModel);

            GameObject canvasObj = SetupMainMenuAndPause(
                playerController,
                player.transform,
                cameraRig.transform,
                carloPrefab,
                mikaPrefab,
                totoPrefab,
                liraPrefab);

            GameplayHudController gameplayHud = SetupGameplayHud(canvasObj, cameraRig.transform, playerController, viewModelLayer, skyPropsLayer);

            SerializedObject menuSo = new SerializedObject(canvasObj.GetComponent<MainMenuController>());
            menuSo.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            menuSo.ApplyModifiedProperties();

            Bounds mapBounds = SetupMapBoundaryWalls(player);
            playerController.SetMinSafeY(mapBounds.min.y - 8f);

            SetupInteractiveMap(canvasObj, player.transform, cameraRig.transform, baseCamera, playerController, gameplayHud, mapBounds, viewModelLayer, skyPropsLayer);
            SetupBackpackAndPickups(player, playerController, canvasObj, gameplayHud);

            SetupNpcsAndDialogue(
                player,
                playerController,
                canvasObj,
                mapBounds,
                swordsmanPrefab,
                archerPrefab,
                boyBodyMats,
                girlBodyMats,
                kidHairMats,
                baseSkinMat);

            SpawnMapGrass(player, mapBounds);
            SetupWorldEnvironment(mapBounds, skyPropsLayer);

            if (GameObject.Find("GagambaSystem") != null)
            {
                GagambaSetup.SetupGagambaMode();
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

            if (viewModel != null)
            {
                EditorGUIUtility.PingObject(viewModel.gameObject);
            }
            Selection.activeGameObject = player;

            Debug.Log($"First Person Player & Character Select Menu setup complete at {spawnPos}. Press Ctrl+S to save the scene.");
        }

        private static GameObject LoadPrefab(string path)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"FirstPersonPlayerSetup: Could not load character prefab at '{path}'.");
            }
            return prefab;
        }

        private static int EnsureLayerExists(string layerName)
        {
            int existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0)
            {
                return existing;
            }

            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogError("FirstPersonPlayerSetup: Could not load ProjectSettings/TagManager.asset.");
                return -1;
            }

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            if (layers == null || !layers.isArray)
            {
                return -1;
            }

            for (int i = 8; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(slot.stringValue))
                {
                    slot.stringValue = layerName;
                    tagManager.ApplyModifiedProperties();
                    return i;
                }
            }

            return -1;
        }

        private static void EnsureEventSystemUsesInputSystem()
        {
            EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                Undo.RegisterCreatedObjectUndo(esObj, "Create EventSystem");
                eventSystem = Undo.AddComponent<EventSystem>(esObj);
            }

            StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
            {
                Undo.DestroyObjectImmediate(legacyModule);
            }

            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                Undo.AddComponent<InputSystemUIInputModule>(eventSystem.gameObject);
            }
        }

        [MenuItem("Tools/Rebuild Map Grass")]
        public static void RebuildMapGrassMenu()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("FirstPersonPlayerSetup: Exit Play Mode before rebuilding grass.");
                return;
            }

            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("FirstPersonPlayerSetup: Player not found. Run 'Tools/Setup First Person Player' first.");
                return;
            }

            AddCollidersToSceneRenderers(player);
            Bounds mapBounds = ComputeMapBounds(player);
            SpawnMapGrass(player, mapBounds);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        private static bool IsGrassRoot(Transform t)
        {
            return t != null && (t.root.name == "MapGrass" || t.root.name == "GrassContainer");
        }

        private static Mesh EnsureLowPolyGrassMesh()
        {
            const string folder = "Assets/_Project/Meshes";
            const string meshPath = folder + "/LowPolyGrassTuft_WindTall.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (existing != null)
            {
                return existing;
            }

            System.IO.Directory.CreateDirectory(folder);

            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            void AddWindBlade(float azimRad, float baseDist, float height, float halfWidth, float bendDist, float phase)
            {
                Vector3 dir = new Vector3(Mathf.Cos(azimRad), 0f, Mathf.Sin(azimRad));
                Vector3 right = new Vector3(-dir.z, 0f, dir.x);

                Vector3 baseCenter = dir * baseDist;
                Vector3 midCenter = baseCenter + dir * (bendDist * 0.36f) + Vector3.up * (height * 0.54f);
                Vector3 tip = baseCenter + dir * bendDist + Vector3.up * height;

                Vector3 baseL = baseCenter - right * halfWidth;
                Vector3 baseR = baseCenter + right * halfWidth;
                Vector3 midL = midCenter - right * (halfWidth * 0.52f);
                Vector3 midR = midCenter + right * (halfWidth * 0.52f);

                Vector3 faceN = Vector3.Cross(baseR - baseL, tip - baseCenter);
                if (faceN.sqrMagnitude < 0.0001f) faceN = Vector3.up;
                faceN.Normalize();
                Vector3 softN = Vector3.Slerp(faceN, Vector3.up, 0.55f).normalized;

                int start = verts.Count;
                verts.Add(baseL);
                verts.Add(baseR);
                verts.Add(midL);
                verts.Add(midR);
                verts.Add(tip);

                for (int k = 0; k < 5; k++)
                {
                    norms.Add(softN);
                }

                uvs.Add(new Vector2(phase, 0f));
                uvs.Add(new Vector2(phase, 0f));
                uvs.Add(new Vector2(phase, 0.54f));
                uvs.Add(new Vector2(phase, 0.54f));
                uvs.Add(new Vector2(phase, 1f));

                tris.Add(start + 0);
                tris.Add(start + 1);
                tris.Add(start + 3);

                tris.Add(start + 0);
                tris.Add(start + 3);
                tris.Add(start + 2);

                tris.Add(start + 2);
                tris.Add(start + 3);
                tris.Add(start + 4);
            }

            Random.State prevState = Random.state;
            Random.InitState(90211);
            const int bladeCount = 16;
            for (int i = 0; i < bladeCount; i++)
            {
                float azim = (i / (float)bladeCount) * Mathf.PI * 2f + Random.Range(-0.22f, 0.22f);
                bool inner = i < 6;
                bool mid = i >= 6 && i < 11;
                float baseDist = inner ? Random.Range(0.02f, 0.11f) : (mid ? Random.Range(0.09f, 0.20f) : Random.Range(0.16f, 0.28f));
                float height = inner ? Random.Range(0.95f, 1.48f) : (mid ? Random.Range(0.74f, 1.15f) : Random.Range(0.52f, 0.92f));
                float halfWidth = inner ? Random.Range(0.042f, 0.062f) : (mid ? Random.Range(0.038f, 0.056f) : Random.Range(0.034f, 0.050f));
                float bendDist = inner ? Random.Range(0.20f, 0.44f) : (mid ? Random.Range(0.24f, 0.48f) : Random.Range(0.28f, 0.52f));
                float phase = i / (float)bladeCount;
                AddWindBlade(azim, baseDist, height, halfWidth, bendDist, phase);
            }
            Random.state = prevState;

            Mesh mesh = new Mesh
            {
                name = "LowPolyGrassTuft_WindTall"
            };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();

            AssetDatabase.CreateAsset(mesh, meshPath);
            return mesh;
        }

        private static Material[] EnsureWindGrassMaterials()
        {
            System.IO.Directory.CreateDirectory("Assets/_Project/Materials");

            const string windShaderPath = "Assets/_Project/Shaders/LowPolyWindGrass.shader";
            Shader windShader = Shader.Find("Project/URP/LowPolyWindGrass");
            if (windShader == null && System.IO.File.Exists(windShaderPath))
            {
                AssetDatabase.ImportAsset(windShaderPath, ImportAssetOptions.Default);
                windShader = Shader.Find("Project/URP/LowPolyWindGrass");
            }
            if (windShader == null) windShader = Shader.Find("Universal Render Pipeline/Lit");
            if (windShader == null) windShader = Shader.Find("Standard");

            Color[] rootShades =
            {
                new Color(0.26f, 0.41f, 0.12f, 1f),
                new Color(0.22f, 0.36f, 0.10f, 1f),
                new Color(0.32f, 0.46f, 0.15f, 1f),
                new Color(0.28f, 0.43f, 0.14f, 1f)
            };
            Color[] tipShades =
            {
                new Color(0.56f, 0.72f, 0.24f, 1f),
                new Color(0.46f, 0.64f, 0.19f, 1f),
                new Color(0.66f, 0.78f, 0.28f, 1f),
                new Color(0.52f, 0.69f, 0.23f, 1f)
            };

            Material[] mats = new Material[rootShades.Length];
            for (int i = 0; i < rootShades.Length; i++)
            {
                string matPath = $"Assets/_Project/Materials/GrassWind_{i}.mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(windShader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else if (mat.shader != windShader)
                {
                    mat.shader = windShader;
                }

                mat.SetColor("_BaseColor", rootShades[i]);
                mat.color = rootShades[i];
                if (mat.HasProperty("_TipColor")) mat.SetColor("_TipColor", tipShades[i]);
                if (mat.HasProperty("_WindSpeed")) mat.SetFloat("_WindSpeed", 2.0f);
                if (mat.HasProperty("_WindStrength")) mat.SetFloat("_WindStrength", 0.30f);
                if (mat.HasProperty("_WindGustSpeed")) mat.SetFloat("_WindGustSpeed", 0.90f);
                if (mat.HasProperty("_WindGustStrength")) mat.SetFloat("_WindGustStrength", 0.26f);
                if (mat.HasProperty("_WindDirection")) mat.SetVector("_WindDirection", new Vector4(0.85f, 0f, 0.52f, 0f));
                if (mat.HasProperty("_WaveScale")) mat.SetFloat("_WaveScale", 0.15f);
                if (mat.HasProperty("_PlayerPushRadius")) mat.SetFloat("_PlayerPushRadius", 1.35f);
                if (mat.HasProperty("_PlayerPushStrength")) mat.SetFloat("_PlayerPushStrength", 0.55f);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.10f);
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
                mat.enableInstancing = true;
                EditorUtility.SetDirty(mat);
                mats[i] = mat;
            }

            AssetDatabase.SaveAssets();
            return mats;
        }

        private static bool IsGrassBlockedSurface(GameObject obj)
        {
            if (obj == null) return true;
            if (IsNonGroundObstacle(obj)) return true;

            Transform cur = obj.transform;
            for (int depth = 0; depth < 4 && cur != null; depth++, cur = cur.parent)
            {
                string n = cur.name;
                if (IsWaterName(n)
                    || n.IndexOf("Road", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Street", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Asphalt", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bridge", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stairs", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pavement", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Sidewalk", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mountain", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Doghouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Warehouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mill", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Tent", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Watch Tower", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Fram", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Gate", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Traffic", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Cart", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Basket", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Well", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pickup", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("MapBoundaryWalls", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryRaycastGrassGround(GameObject player, Vector3 origin, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 500f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.transform.IsChildOf(player.transform)) continue;
                if (hit.collider.transform.root.name == "CharacterPreviewStage") continue;
                if (hit.collider.transform.root.name == "MapBoundaryWalls") continue;
                if (IsGrassRoot(hit.collider.transform)) continue;

                if (IsGrassBlockedSurface(hit.collider.gameObject))
                {
                    hitPoint = Vector3.zero;
                    hitNormal = Vector3.up;
                    return false;
                }

                if (hit.normal.y < 0.88f)
                {
                    hitPoint = Vector3.zero;
                    hitNormal = Vector3.up;
                    return false;
                }

                Collider[] nearby = Physics.OverlapSphere(hit.point + Vector3.up * 0.45f, 0.42f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < nearby.Length; i++)
                {
                    Collider c = nearby[i];
                    if (c == null || c == hit.collider) continue;
                    if (c.transform.root.name == "MapBoundaryWalls") continue;
                    if (IsGrassRoot(c.transform)) continue;
                    if (c.transform.IsChildOf(player.transform)
                        || c.transform.root.name == "NPCs"
                        || IsGrassBlockedSurface(c.gameObject))
                    {
                        hitPoint = Vector3.zero;
                        hitNormal = Vector3.up;
                        return false;
                    }
                }

                hitPoint = hit.point;
                hitNormal = hit.normal;
                return true;
            }

            hitPoint = Vector3.zero;
            hitNormal = Vector3.up;
            return false;
        }

        private static void SpawnMapGrass(GameObject player, Bounds mapBounds, int targetTufts = 6200)
        {
            GameObject oldLegacy = GameObject.Find("GrassContainer");
            if (oldLegacy != null) Undo.DestroyObjectImmediate(oldLegacy);

            GameObject oldGrass = GameObject.Find("MapGrass");
            if (oldGrass != null) Undo.DestroyObjectImmediate(oldGrass);

            GameObject grassRoot = new GameObject("MapGrass");
            Undo.RegisterCreatedObjectUndo(grassRoot, "Create MapGrass");

            GameObject marker = new GameObject("GrassWindV3");
            marker.transform.SetParent(grassRoot.transform, false);

            Mesh tuftMesh = EnsureLowPolyGrassMesh();
            Material[] grassMats = EnsureWindGrassMaterials();
            if (tuftMesh == null || grassMats == null || grassMats.Length == 0 || mapBounds.size.sqrMagnitude < 1f) return;

            GameObject shopObj = GameObject.Find("GagambaShopStall");
            bool hasShop = shopObj != null;
            Vector3 shopPos = hasShop ? shopObj.transform.position : Vector3.zero;
            const float shopExclusionRadiusSq = 4.0f * 4.0f;

            float minX = mapBounds.size.x > 4f ? mapBounds.min.x + 1.5f : mapBounds.min.x;
            float maxX = mapBounds.size.x > 4f ? mapBounds.max.x - 1.5f : mapBounds.max.x;
            float minZ = mapBounds.size.z > 4f ? mapBounds.min.z + 1.5f : mapBounds.min.z;
            float maxZ = mapBounds.size.z > 4f ? mapBounds.max.z - 1.5f : mapBounds.max.z;
            float rayTop = mapBounds.max.y + 60f;

            Random.State prevState = Random.state;
            Random.InitState(421339);

            var tufts = new List<WindGrassField.GrassTuftData>(targetTufts);
            int maxAttempts = targetTufts * 8;

            void AddTuft(Vector3 p, Vector3 n)
            {
                if (hasShop)
                {
                    float dx = p.x - shopPos.x;
                    float dz = p.z - shopPos.z;
                    if (dx * dx + dz * dz <= shopExclusionRadiusSq) return;
                }

                tufts.Add(new WindGrassField.GrassTuftData
                {
                    position = p,
                    normal = n,
                    yaw = Random.Range(0f, 360f),
                    scaleXZ = Random.Range(1.05f, 1.80f),
                    scaleY = Random.Range(1.05f, 1.58f),
                    shadeIndex = (byte)Random.Range(0, grassMats.Length)
                });
            }

            for (int attempt = 0; attempt < maxAttempts && tufts.Count < targetTufts; attempt++)
            {
                float x = Random.Range(minX, maxX);
                float z = Random.Range(minZ, maxZ);
                if (!TryRaycastGrassGround(player, new Vector3(x, rayTop, z), out Vector3 hitPoint, out Vector3 hitNormal))
                {
                    continue;
                }

                AddTuft(hitPoint, hitNormal);

                int extraInCluster = Random.Range(5, 12);
                for (int c = 0; c < extraInCluster && tufts.Count < targetTufts; c++)
                {
                    float ang = Random.Range(0f, Mathf.PI * 2f);
                    float dist = Random.Range(0.35f, 2.25f);
                    float cx = x + Mathf.Cos(ang) * dist;
                    float cz = z + Mathf.Sin(ang) * dist;
                    if (TryRaycastGrassGround(player, new Vector3(cx, rayTop, cz), out Vector3 cPoint, out Vector3 cNormal))
                    {
                        AddTuft(cPoint, cNormal);
                    }
                }
            }

            Random.state = prevState;

            WindGrassField field = grassRoot.AddComponent<WindGrassField>();
            field.Configure(tuftMesh, grassMats, tufts.ToArray());
            EditorUtility.SetDirty(field);

            Debug.Log($"FirstPersonPlayerSetup: Spawned {tufts.Count} tall wind-swaying low-poly grass tufts in spatial chunks across the map.");
        }



        private static void DisableExistingMainCameras()
        {
            Camera[] cameras = Object.FindObjectsByType<Camera>();
            foreach (Camera cam in cameras)
            {
                if (cam == null) continue;
                if (cam.transform.root.name == "Player" || cam.transform.root.name == "CharacterPreviewStage") continue;

                if (cam.CompareTag("MainCamera"))
                {
                    Undo.RecordObject(cam.gameObject, "Disable Existing Main Camera");
                    cam.gameObject.SetActive(false);

                    AudioListener listener = cam.GetComponent<AudioListener>();
                    if (listener != null)
                    {
                        Undo.RecordObject(listener, "Disable Old AudioListener");
                        listener.enabled = false;
                    }
                }
            }
        }

        private static GameObject FindOrCreateRoot(string name)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null)
            {
                Undo.RecordObject(existing.transform, "Update " + name);
                return existing;
            }

            GameObject go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        private static Vector3 FindGroundSpawnPosition(GameObject player)
        {
            AddCollidersToSceneRenderers(player);

            Bounds mapBounds = ComputeMapBounds(player);
            if (mapBounds.size.sqrMagnitude > 0.01f)
            {
                float rayTop = mapBounds.max.y + 50f;
                Vector3 center = mapBounds.center;

                for (int ring = 0; ring <= 4; ring++)
                {
                    float step = ring * 8f;
                    Vector2[] samples = ring == 0
                        ? new[] { Vector2.zero }
                        : new[]
                        {
                            new Vector2(step, 0f), new Vector2(-step, 0f),
                            new Vector2(0f, step), new Vector2(0f, -step),
                            new Vector2(step, step), new Vector2(-step, -step),
                            new Vector2(step, -step), new Vector2(-step, step)
                        };

                    foreach (Vector2 offset in samples)
                    {
                        Vector3 origin = new Vector3(center.x + offset.x, rayTop, center.z + offset.y);
                        if (TryRaycastSolidGround(player, origin, out Vector3 hitPoint))
                        {
                            return hitPoint + Vector3.up * 0.05f;
                        }
                    }
                }
            }

            if (TryRaycastSolidGround(player, new Vector3(0f, 100f, 0f), out Vector3 fallbackHit))
            {
                return fallbackHit + Vector3.up * 0.05f;
            }

            Debug.LogWarning("FirstPersonPlayerSetup: Could not find solid ground hit; spawning at (0, 2, 0).");
            return new Vector3(0f, 2f, 0f);
        }

        private static Bounds ComputeMapBounds(GameObject player)
        {
            GameObject mapObj = GameObject.Find("Map");
            MeshRenderer[] renderers = mapObj != null
                ? mapObj.GetComponentsInChildren<MeshRenderer>()
                : Object.FindObjectsByType<MeshRenderer>();

            bool hasBounds = false;
            Bounds combined = new Bounds();

            foreach (MeshRenderer mr in renderers)
            {
                if (mr == null) continue;
                if (mr.transform.IsChildOf(player.transform)) continue;
                if (mr.transform.root.name == "CharacterPreviewStage") continue;
                if (mr.transform.root.name == "WorldEnvironment") continue;
                if (IsGrassRoot(mr.transform)) continue;
                if (IsWaterName(mr.gameObject.name)) continue;

                if (!hasBounds)
                {
                    combined = mr.bounds;
                    hasBounds = true;
                }
                else
                {
                    combined.Encapsulate(mr.bounds);
                }
            }

            return combined;
        }

        private static bool TryRaycastSolidGround(GameObject player, Vector3 origin, out Vector3 hitPoint)
        {
            Ray ray = new Ray(origin, Vector3.down);
            RaycastHit[] hits = Physics.RaycastAll(ray, 500f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.transform.IsChildOf(player.transform)) continue;
                if (hit.collider.transform.root.name == "CharacterPreviewStage") continue;
                if (hit.collider.transform.root.name == "MapBoundaryWalls") continue;
                if (IsGrassRoot(hit.collider.transform)) continue;

                if (IsWaterHierarchy(hit.collider.gameObject) || IsNonGroundObstacle(hit.collider.gameObject))
                {
                    hitPoint = Vector3.zero;
                    return false;
                }

                if (hit.normal.y > 0.82f)
                {
                    hitPoint = hit.point;
                    return true;
                }

                hitPoint = Vector3.zero;
                return false;
            }

            hitPoint = Vector3.zero;
            return false;
        }

        private static bool IsWaterHierarchy(GameObject obj)
        {
            Transform cur = obj != null ? obj.transform : null;
            for (int depth = 0; depth < 4 && cur != null; depth++, cur = cur.parent)
            {
                string n = cur.name;
                if (n.IndexOf("Lake", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Water", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("River", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stream", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pond", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pool", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsNonGroundObstacle(GameObject obj)
        {
            Transform cur = obj != null ? obj.transform : null;
            for (int depth = 0; depth < 4 && cur != null; depth++, cur = cur.parent)
            {
                string n = cur.name;
                if (n.IndexOf("Tree", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bush", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Leaf", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Leaves", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Branch", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pine", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Oak", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Palm", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Foliage", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Rock", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stone", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("House", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Barn", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Roof", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Fence", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Car", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Crate", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Barrel", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mountain", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Doghouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Warehouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Mill", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Tent", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Watch Tower", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Fram", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Gate", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Traffic", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Cart", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Basket", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Well", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bridge", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Stairs", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("NPC_", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Merchant_", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("WildSpider", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("GagambaShop", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("ShopStall", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Shopkeeper", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("WorldEnvironment", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("SkyClouds", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("SkyBirds", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsClearNpcSpot(GameObject player, Bounds mapBounds, Vector3 hitPoint)
        {
            if (mapBounds.size.sqrMagnitude > 1f)
            {
                if (hitPoint.x < mapBounds.min.x + 4f || hitPoint.x > mapBounds.max.x - 4f
                    || hitPoint.z < mapBounds.min.z + 4f || hitPoint.z > mapBounds.max.z - 4f)
                {
                    return false;
                }
            }

            // Overhead canopy / roof check
            RaycastHit[] upHits = Physics.RaycastAll(hitPoint + Vector3.up * 0.25f, Vector3.up, 14f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < upHits.Length; i++)
            {
                Collider c = upHits[i].collider;
                if (c == null || c.transform.IsChildOf(player.transform) || IsGrassRoot(c.transform)) continue;
                if (c.transform.root.name == "MapBoundaryWalls") continue;
                if (IsNonGroundObstacle(c.gameObject) || IsWaterHierarchy(c.gameObject)) return false;
            }

            // 3D body clearance capsule check
            Collider[] nearby = Physics.OverlapCapsule(
                hitPoint + Vector3.up * 0.45f,
                hitPoint + Vector3.up * 1.85f,
                1.35f,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < nearby.Length; i++)
            {
                Collider c = nearby[i];
                if (c == null || c.transform.IsChildOf(player.transform) || IsGrassRoot(c.transform)) continue;
                if (c.transform.root.name == "MapBoundaryWalls" || c.transform.root.name == "CharacterPreviewStage") continue;
                if (IsWaterHierarchy(c.gameObject) || IsNonGroundObstacle(c.gameObject)) return false;
            }

            // 2.2m water & cliff drop-off perimeter ring check
            for (int k = 0; k < 8; k++)
            {
                float a = (k / 8f) * Mathf.PI * 2f;
                Vector3 ringProbe = new Vector3(
                    hitPoint.x + Mathf.Cos(a) * 2.2f,
                    hitPoint.y + 6f,
                    hitPoint.z + Mathf.Sin(a) * 2.2f);
                if (!TryRaycastSolidGround(player, ringProbe, out Vector3 ringHit)) return false;
                if (ringHit.y < hitPoint.y - 1.8f) return false;
            }

            return true;
        }

        private static bool IsTooCloseToUsed(Vector3 hitPoint, List<Vector3> usedPositions, float minDist)
        {
            if (usedPositions == null) return false;
            Vector2 a = new Vector2(hitPoint.x, hitPoint.z);
            for (int u = 0; u < usedPositions.Count; u++)
            {
                Vector2 b = new Vector2(usedPositions[u].x, usedPositions[u].z);
                if (Vector2.Distance(a, b) < minDist) return true;
            }
            return false;
        }

        private static Vector3 FindClearNpcGround(GameObject player, Bounds mapBounds, Vector3 basePos, Vector2 offset, List<Vector3> usedPositions = null)
        {
            float[] radii = { 0f, 3f, 6f, 10f, 15f, 22f, 30f };
            for (int r = 0; r < radii.Length; r++)
            {
                int steps = r == 0 ? 1 : 16;
                for (int s = 0; s < steps; s++)
                {
                    float ang = (s / (float)steps) * Mathf.PI * 2f;
                    Vector3 probe = new Vector3(
                        basePos.x + offset.x + Mathf.Cos(ang) * radii[r],
                        mapBounds.size.sqrMagnitude > 1f ? mapBounds.max.y + 45f : basePos.y + 45f,
                        basePos.z + offset.y + Mathf.Sin(ang) * radii[r]);
                    if (!TryRaycastSolidGround(player, probe, out Vector3 hitPoint)) continue;
                    if (!IsClearNpcSpot(player, mapBounds, hitPoint)) continue;
                    if (IsTooCloseToUsed(hitPoint, usedPositions, 10f)) continue;

                    Vector3 chosen = hitPoint + Vector3.up * 0.05f;
                    usedPositions?.Add(chosen);
                    return chosen;
                }
            }

            // Deterministic interior map scan fallback (never place unvalidated spots in trees/water)
            if (mapBounds.size.sqrMagnitude > 16f)
            {
                float minX = mapBounds.min.x + 6f;
                float maxX = mapBounds.max.x - 6f;
                float minZ = mapBounds.min.z + 6f;
                float maxZ = mapBounds.max.z - 6f;
                float rayTop = mapBounds.max.y + 45f;
                float[] spacingThresholds = { 8f, 4f };

                Random.State prev = Random.state;
                Random.InitState(Mathf.RoundToInt(offset.x * 73f + offset.y * 139f) ^ 0x51A7);
                for (int pass = 0; pass < spacingThresholds.Length; pass++)
                {
                    for (int attempt = 0; attempt < 120; attempt++)
                    {
                        float rx = Random.Range(minX, maxX);
                        float rz = Random.Range(minZ, maxZ);
                        if (!TryRaycastSolidGround(player, new Vector3(rx, rayTop, rz), out Vector3 hitPoint)) continue;
                        if (!IsClearNpcSpot(player, mapBounds, hitPoint)) continue;
                        if (IsTooCloseToUsed(hitPoint, usedPositions, spacingThresholds[pass])) continue;

                        Random.state = prev;
                        Vector3 chosen = hitPoint + Vector3.up * 0.05f;
                        usedPositions?.Add(chosen);
                        return chosen;
                    }
                }
                Random.state = prev;
            }

            // Final validated dry-ground fallback near player spawn
            float[] fallbackRadii = { 1.5f, 3f, 5f, 8f };
            for (int r = 0; r < fallbackRadii.Length; r++)
            {
                for (int s = 0; s < 12; s++)
                {
                    float ang = (s / 12f) * Mathf.PI * 2f;
                    Vector3 probe = new Vector3(
                        basePos.x + Mathf.Cos(ang) * fallbackRadii[r],
                        basePos.y + 45f,
                        basePos.z + Mathf.Sin(ang) * fallbackRadii[r]);
                    if (TryRaycastSolidGround(player, probe, out Vector3 hitPoint))
                    {
                        Vector3 chosen = hitPoint + Vector3.up * 0.05f;
                        usedPositions?.Add(chosen);
                        return chosen;
                    }
                }
            }

            usedPositions?.Add(basePos);
            return basePos;
        }

        private static bool IsWaterName(string objName)
        {
            return objName.IndexOf("Lake", System.StringComparison.OrdinalIgnoreCase) >= 0
                || objName.IndexOf("Water", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void AddCollidersToSceneRenderers(GameObject player)
        {
            MeshRenderer[] renderers = Object.FindObjectsByType<MeshRenderer>();
            foreach (MeshRenderer mr in renderers)
            {
                if (mr == null) continue;
                if (mr.transform.IsChildOf(player.transform)) continue;
                if (mr.transform.root.name == "CharacterPreviewStage") continue;
                if (mr.transform.root.name == "WorldEnvironment") continue;
                if (IsGrassRoot(mr.transform)) continue;
                if (mr.GetComponent<Collider>() != null) continue;

                MeshFilter mf = mr.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    Undo.AddComponent<MeshCollider>(mr.gameObject);
                }
            }
        }

        private static Camera SetupBaseCamera(Transform cameraRig, int viewModelLayer)
        {
            GameObject camObj = FindOrCreateChild(cameraRig, "Main Camera");
            camObj.transform.localPosition = Vector3.zero;
            camObj.transform.localRotation = Quaternion.identity;
            camObj.tag = "MainCamera";

            Camera cam = EnsureComponent<Camera>(camObj);
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = Mathf.Max(cam.farClipPlane, 450f);
            cam.fieldOfView = 94f;
            cam.cullingMask = ~(1 << viewModelLayer);

            UniversalAdditionalCameraData camData = EnsureComponent<UniversalAdditionalCameraData>(camObj);
            camData.renderType = CameraRenderType.Base;

            AudioListener listener = EnsureComponent<AudioListener>(camObj);
            listener.enabled = true;

            return cam;
        }

        private static Camera SetupOverlayCamera(Transform baseCamTransform, int viewModelLayer)
        {
            GameObject camObj = FindOrCreateChild(baseCamTransform, "ViewModelCamera");
            camObj.transform.localPosition = Vector3.zero;
            camObj.transform.localRotation = Quaternion.identity;

            Camera cam = EnsureComponent<Camera>(camObj);
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 5f;
            cam.fieldOfView = 76f;
            cam.clearFlags = CameraClearFlags.Depth;
            cam.cullingMask = 1 << viewModelLayer;

            AudioListener extraListener = camObj.GetComponent<AudioListener>();
            if (extraListener != null)
            {
                Undo.DestroyObjectImmediate(extraListener);
            }

            UniversalAdditionalCameraData camData = EnsureComponent<UniversalAdditionalCameraData>(camObj);
            camData.renderType = CameraRenderType.Overlay;

            return cam;
        }

        private static void ConfigureCameraStack(Camera baseCamera, Camera overlayCamera)
        {
            UniversalAdditionalCameraData baseData = baseCamera.GetComponent<UniversalAdditionalCameraData>();
            if (baseData == null)
            {
                return;
            }

            Undo.RecordObject(baseData, "Configure Camera Stack");
            List<Camera> stack = baseData.cameraStack;
            if (!stack.Contains(overlayCamera))
            {
                stack.Add(overlayCamera);
            }
        }

        private static FirstPersonViewModel SetupViewModel(
            Transform playerRoot,
            Transform cameraRig,
            GameObject characterPrefab,
            int viewModelLayer)
        {
            Transform oldUnderRig = cameraRig.Find("ViewModel");
            if (oldUnderRig != null)
            {
                Undo.DestroyObjectImmediate(oldUnderRig.gameObject);
            }

            Transform existing = playerRoot.Find("ViewModel");
            if (existing != null)
            {
                Undo.DestroyObjectImmediate(existing.gameObject);
            }

            GameObject viewModelObj = PrefabUtility.InstantiatePrefab(characterPrefab, playerRoot) as GameObject;
            if (viewModelObj == null)
            {
                Debug.LogError("FirstPersonPlayerSetup: Failed to instantiate playable kid ViewModel prefab.");
                return null;
            }

            viewModelObj.name = "ViewModel";
            Undo.RegisterCreatedObjectUndo(viewModelObj, "Create ViewModel");

            viewModelObj.transform.localPosition = new Vector3(0f, 0f, -0.12f);
            viewModelObj.transform.localRotation = Quaternion.identity;
            viewModelObj.transform.localScale = Vector3.one;

            SetLayerRecursively(viewModelObj, viewModelLayer);
            ConfigureViewModelRenderers(viewModelObj);

            FirstPersonViewModel vmScript = EnsureComponent<FirstPersonViewModel>(viewModelObj);
            Animator anim = viewModelObj.GetComponent<Animator>();

            SerializedObject vmSo = new SerializedObject(vmScript);
            vmSo.FindProperty("animator").objectReferenceValue = anim;
            vmSo.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            vmSo.ApplyModifiedProperties();

            return vmScript;
        }

        private static GameObject SetupMainMenuAndPause(
            PlayerController playerController,
            Transform playerRoot,
            Transform cameraRig,
            GameObject carloPrefab,
            GameObject mikaPrefab,
            GameObject totoPrefab,
            GameObject liraPrefab)
        {
            GameObject existingCanvas = GameObject.Find("MainMenuCanvas");
            if (existingCanvas != null)
            {
                Undo.DestroyObjectImmediate(existingCanvas);
            }

            GameObject existingStage = GameObject.Find("CharacterPreviewStage");
            if (existingStage != null)
            {
                foreach (Camera prevCam in existingStage.GetComponentsInChildren<Camera>(true))
                {
                    if (prevCam != null && prevCam.targetTexture != null)
                    {
                        RenderTexture oldRt = prevCam.targetTexture;
                        prevCam.targetTexture = null;
                        oldRt.Release();
                        Object.DestroyImmediate(oldRt);
                    }
                }
                Undo.DestroyObjectImmediate(existingStage);
            }

            GameObject stageObj = new GameObject("CharacterPreviewStage");
            Undo.RegisterCreatedObjectUndo(stageObj, "Create CharacterPreviewStage");
            stageObj.transform.position = new Vector3(0f, -250f, 0f);

            GameObject previewLightObj = new GameObject("PreviewLight");
            previewLightObj.transform.SetParent(stageObj.transform, false);
            previewLightObj.transform.rotation = Quaternion.Euler(26f, 162f, 0f);
            Light previewLight = previewLightObj.AddComponent<Light>();
            previewLight.type = LightType.Directional;
            previewLight.intensity = 1.45f;

            GameObject previewFillObj = new GameObject("PreviewFillLight");
            previewFillObj.transform.SetParent(stageObj.transform, false);
            previewFillObj.transform.rotation = Quaternion.Euler(14f, -148f, 0f);
            Light previewFill = previewFillObj.AddComponent<Light>();
            previewFill.type = LightType.Directional;
            previewFill.intensity = 0.55f;
            previewFill.color = new Color(0.86f, 0.92f, 1.0f, 1f);

            GameObject canvasObj = new GameObject("MainMenuCanvas");
            Undo.RegisterCreatedObjectUndo(canvasObj, "Create MainMenuCanvas");

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject menuPanel = CreatePanel(canvasObj.transform, "MenuPanel", new Color(0.04f, 0.06f, 0.10f, 0.94f));
            GameObject coolMenuMarker = new GameObject("CoolMenuV2");
            coolMenuMarker.transform.SetParent(menuPanel.transform, false);
            if (canvasObj.GetComponent<GameAudioManager>() == null)
            {
                canvasObj.AddComponent<GameAudioManager>();
            }

            GameObject headerBar = new GameObject("HeaderBar");
            headerBar.transform.SetParent(menuPanel.transform, false);
            RectTransform headerRect = headerBar.AddComponent<RectTransform>();
            headerRect.anchoredPosition = new Vector2(0f, 418f);
            headerRect.sizeDelta = new Vector2(960f, 96f);

            CreateText(headerBar.transform, "TitleText", "GAGAMBA FIGHT 3D", 50, new Vector2(0f, 18f), new Vector2(820f, 56f), FontStyles.Bold, new Color(0.98f, 0.98f, 1f, 1f));
            CreateText(headerBar.transform, "SubtitleText", "Piliin ang batang mangangaso bago pindutin ang MAGSIMULA", 20, new Vector2(0f, -24f), new Vector2(820f, 32f), FontStyles.Normal, new Color(0.76f, 0.84f, 0.96f, 1f));
            CreateSolidBox(headerBar.transform, "AccentLine", new Vector2(0f, -46f), new Vector2(360f, 3f), new Color(0.96f, 0.74f, 0.20f, 1f));

            // Transient Main Menu Guide Banner (fades in, shows countdown, fades out cleanly)
            GameObject guideObj = CreateSolidBox(menuPanel.transform, "MainMenuGuide", new Vector2(0f, 294f), new Vector2(980f, 88f), new Color(0.08f, 0.12f, 0.20f, 0.97f));
            AddOutline(guideObj, new Color(0.32f, 0.88f, 0.64f, 0.85f), new Vector2(1.5f, -1.5f));
            AddShadow(guideObj);
            Button guideDismissBtn = guideObj.AddComponent<Button>();
            guideDismissBtn.targetGraphic = guideObj.GetComponent<Image>();
            CanvasGroup guideCg = guideObj.AddComponent<CanvasGroup>();
            CreateSolidBox(guideObj.transform, "TopAccentBar", new Vector2(0f, 42f), new Vector2(980f, 4f), new Color(0.28f, 0.90f, 0.62f, 1f));
            GameObject guideBadge = CreateSolidBox(guideObj.transform, "GuideBadge", new Vector2(-404f, 12f), new Vector2(146f, 26f), new Color(0.95f, 0.72f, 0.18f, 1f));
            CreateText(guideBadge.transform, "GuideBadgeText", "GABAY SA LARO", 13.5f, Vector2.zero, new Vector2(138f, 22f), FontStyles.Bold, new Color(0.06f, 0.08f, 0.12f, 1f));
            TextMeshProUGUI guideMainTxt = CreateText(guideObj.transform, "GuideBody", "WASD Lakad  •  Shift Takbo  •  T/Click Lambat  •  E Usap/Tindahan  •  P Posporo  •  R Leaderboard", 16f, new Vector2(72f, 12f), new Vector2(796f, 26f), FontStyles.Bold, Color.white);
            guideMainTxt.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI guideSubTxt = CreateText(guideObj.transform, "GuideSub", "Tip: Ang mundo ay magsisimula lamang pagkatapos pindutin ang MAGSIMULA. (Pindutin ang kahon upang isara)", 13.5f, new Vector2(-10f, -18f), new Vector2(930f, 22f), FontStyles.Normal, new Color(0.75f, 0.85f, 0.96f, 1f));
            guideSubTxt.alignment = TextAlignmentOptions.Left;
            GameObject guideProgBg = CreateSolidBox(guideObj.transform, "GuideProgressBg", new Vector2(0f, -41f), new Vector2(980f, 4f), new Color(1f, 1f, 1f, 0.12f));
            GameObject guideProgFill = new GameObject("GuideProgressFill");
            guideProgFill.transform.SetParent(guideProgBg.transform, false);
            RectTransform guideFillRect = guideProgFill.AddComponent<RectTransform>();
            guideFillRect.anchorMin = Vector2.zero;
            guideFillRect.anchorMax = Vector2.one;
            guideFillRect.offsetMin = Vector2.zero;
            guideFillRect.offsetMax = Vector2.zero;
            Image guideFillImg = guideProgFill.AddComponent<Image>();
            guideFillImg.color = new Color(0.32f, 0.92f, 0.64f, 1f);
            guideFillImg.raycastTarget = false;

            var entries = new List<(string name, string role, string desc, Color badgeColor, GameObject prefab, Vector2 pos)>();
            if (carloPrefab != null) entries.Add(("Carlo", "Batang Lalaki", "Masiglang mangangaso ng gagamba sa baryo", new Color(0.22f, 0.56f, 0.96f, 1f), carloPrefab, new Vector2(-384f, 54f)));
            if (mikaPrefab != null) entries.Add(("Mika", "Batang Babae", "Mabilis maghanap ng sapot sa damuhan", new Color(0.94f, 0.36f, 0.64f, 1f), mikaPrefab, new Vector2(-128f, 54f)));
            if (totoPrefab != null) entries.Add(("Toto", "Batang Lalaki", "Bihasa sa lambat at laban sa tingting", new Color(0.20f, 0.78f, 0.52f, 1f), totoPrefab, new Vector2(128f, 54f)));
            if (liraPrefab != null) entries.Add(("Lira", "Batang Babae", "Matalas ang mata sa mga bihirang gagamba", new Color(0.96f, 0.68f, 0.18f, 1f), liraPrefab, new Vector2(384f, 54f)));

            var cardButtons = new List<Button>();
            var cardOutlines = new List<Outline>();
            var previewModels = new List<Transform>();
            var previewCameras = new List<Camera>();
            var previewImages = new List<RawImage>();

            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                (RenderTexture rt, Transform modelTransform, Camera previewCam) = CreateCharacterPreview(stageObj.transform, entry.prefab, i);
                (Button cardBtn, RawImage rawImg, Outline outline) = CreateCharacterCard(
                    menuPanel.transform,
                    $"Card_{i}",
                    entry.name,
                    entry.role,
                    entry.desc,
                    entry.badgeColor,
                    rt,
                    entry.pos);
                cardButtons.Add(cardBtn);
                cardOutlines.Add(outline);
                previewModels.Add(modelTransform);
                previewCameras.Add(previewCam);
                previewImages.Add(rawImg);
            }

            GameObject nameRow = CreateSolidBox(menuPanel.transform, "NameInputRow", new Vector2(0f, -170f), new Vector2(580f, 54f), new Color(0.08f, 0.11f, 0.18f, 0.97f));
            AddOutline(nameRow, new Color(0.38f, 0.48f, 0.68f, 0.85f), new Vector2(1.5f, -1.5f));
            CreateText(nameRow.transform, "NamePrompt", "PANGALAN MO:", 16, new Vector2(-195f, 0f), new Vector2(160f, 40f), FontStyles.Bold, new Color(0.98f, 0.80f, 0.30f, 1f));
            TMP_InputField playerNameInput = CreateInputField(nameRow.transform, "PlayerNameInput", "Ilagay ang pangalan...", "Juan", new Vector2(82f, 0f), new Vector2(376f, 40f));

            GameObject footerBox = CreateSolidBox(menuPanel.transform, "FooterBar", new Vector2(0f, -278f), new Vector2(1010f, 112f), new Color(0.08f, 0.11f, 0.18f, 0.97f));
            AddOutline(footerBox, new Color(0.96f, 0.76f, 0.24f, 0.82f), new Vector2(1.8f, -1.8f));

            TextMeshProUGUI selectedLabel = CreateText(footerBox.transform, "SelectedLabel", "Carlo  —  Masiglang mangangaso ng gagamba sa baryo", 22, new Vector2(-185f, 22f), new Vector2(570f, 40f), FontStyles.Bold, Color.white);
            selectedLabel.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI controlsLabel = CreateText(footerBox.transform, "ControlsHint", "WASD: Lakad   •   Shift: Takbo   •   Space: Talon   •   M: Mapa   •   Esc: I-pause", 16, new Vector2(-185f, -18f), new Vector2(570f, 32f), FontStyles.Normal, new Color(0.75f, 0.83f, 0.95f, 1f));
            controlsLabel.alignment = TextAlignmentOptions.Left;

            Button playBtn = CreateButton(footerBox.transform, "PlayButton", "MAGSIMULA", new Vector2(245f, 0f), new Vector2(236f, 66f), new Color(0.14f, 0.68f, 0.40f, 1f));
            AddOutline(playBtn.gameObject, new Color(0.42f, 0.98f, 0.68f, 0.85f), new Vector2(1.5f, -1.5f));
            Button menuQuitBtn = CreateButton(footerBox.transform, "MainMenuQuitButton", "UMALIS", new Vector2(428f, 0f), new Vector2(114f, 66f), new Color(0.68f, 0.20f, 0.24f, 1f));

            GameObject pausePanel = CreatePanel(canvasObj.transform, "PausePanel", new Color(0.02f, 0.03f, 0.06f, 0.82f));
            GameObject pauseCard = CreateSolidBox(pausePanel.transform, "PauseCard", Vector2.zero, new Vector2(476f, 476f), new Color(0.08f, 0.11f, 0.18f, 0.98f));
            AddOutline(pauseCard, new Color(0.96f, 0.76f, 0.24f, 0.90f), new Vector2(2f, -2f));
            AddShadow(pauseCard);
            CreateSolidBox(pauseCard.transform, "TopAccentBar", new Vector2(0f, 235f), new Vector2(476f, 6f), new Color(0.96f, 0.74f, 0.20f, 1f));

            CreateText(pauseCard.transform, "PauseTitle", "NAKA-PAUSE", 38, new Vector2(0f, 175f), new Vector2(400f, 52f), FontStyles.Bold, Color.white);
            CreateSolidBox(pauseCard.transform, "AccentLine", new Vector2(0f, 136f), new Vector2(200f, 3f), new Color(0.96f, 0.74f, 0.20f, 1f));
            CreateText(pauseCard.transform, "PauseControls", "WASD: Lakad  |  Shift: Takbo  |  M: Mapa  |  P: Posporo", 15, new Vector2(0f, 102f), new Vector2(428f, 28f), FontStyles.Normal, new Color(0.75f, 0.83f, 0.94f, 1f));

            Button resumeBtn = CreateButton(pauseCard.transform, "ResumeButton", "IPAGPATULOY", new Vector2(0f, 28f), new Vector2(336f, 64f), new Color(0.14f, 0.68f, 0.40f, 1f));
            Button changeCharBtn = CreateButton(pauseCard.transform, "ChangeCharacterButton", "PALITAN ANG KARAKTER", new Vector2(0f, -54f), new Vector2(336f, 64f), new Color(0.20f, 0.46f, 0.84f, 1f));
            Button quitBtn = CreateButton(pauseCard.transform, "QuitButton", "ISARA ANG LARO", new Vector2(0f, -136f), new Vector2(336f, 64f), new Color(0.68f, 0.20f, 0.24f, 1f));
            pausePanel.SetActive(false);

            MainMenuController menu = canvasObj.AddComponent<MainMenuController>();

            SerializedObject so = new SerializedObject(menu);
            so.FindProperty("menuPanel").objectReferenceValue = menuPanel;
            so.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            so.FindProperty("previewStage").objectReferenceValue = stageObj;
            so.FindProperty("playerNameInput").objectReferenceValue = playerNameInput;
            so.FindProperty("playButton").objectReferenceValue = playBtn;
            so.FindProperty("mainMenuQuitButton").objectReferenceValue = menuQuitBtn;
            so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("changeCharacterButton").objectReferenceValue = changeCharBtn;
            so.FindProperty("quitButton").objectReferenceValue = quitBtn;
            so.FindProperty("selectedCharacterLabel").objectReferenceValue = selectedLabel;
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("playerRoot").objectReferenceValue = playerRoot;
            so.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            so.FindProperty("guidePanel").objectReferenceValue = guideObj;
            so.FindProperty("guideCanvasGroup").objectReferenceValue = guideCg;
            so.FindProperty("guideProgressFill").objectReferenceValue = guideFillRect;
            so.FindProperty("guideDismissButton").objectReferenceValue = guideDismissBtn;

            SerializedProperty optionsProp = so.FindProperty("characterOptions");
            optionsProp.arraySize = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                SerializedProperty elem = optionsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("displayName").stringValue = entries[i].name;
                elem.FindPropertyRelative("roleTag").stringValue = entries[i].role;
                elem.FindPropertyRelative("description").stringValue = entries[i].desc;
                elem.FindPropertyRelative("characterPrefab").objectReferenceValue = entries[i].prefab;
                elem.FindPropertyRelative("selectButton").objectReferenceValue = cardButtons[i];
                elem.FindPropertyRelative("selectionOutline").objectReferenceValue = cardOutlines[i];
                elem.FindPropertyRelative("previewModel").objectReferenceValue = previewModels[i];
                elem.FindPropertyRelative("previewCamera").objectReferenceValue = previewCameras[i];
                elem.FindPropertyRelative("previewImage").objectReferenceValue = previewImages[i];
            }

            so.ApplyModifiedProperties();
            return canvasObj;
        }

        private static Bounds SetupMapBoundaryWalls(GameObject player)
        {
            GameObject existingWalls = GameObject.Find("MapBoundaryWalls");
            if (existingWalls != null)
            {
                Undo.DestroyObjectImmediate(existingWalls);
            }

            Bounds mapBounds = ComputeMapBounds(player);
            if (mapBounds.size.sqrMagnitude < 1f)
            {
                mapBounds = new Bounds(player.transform.position, new Vector3(120f, 30f, 120f));
            }

            GameObject wallsRoot = new GameObject("MapBoundaryWalls");
            Undo.RegisterCreatedObjectUndo(wallsRoot, "Create MapBoundaryWalls");
            int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
            if (ignoreRaycastLayer >= 0) wallsRoot.layer = ignoreRaycastLayer;

            GameObject perimeterRoot = new GameObject("PerimeterWalls");
            perimeterRoot.transform.SetParent(wallsRoot.transform, false);
            if (ignoreRaycastLayer >= 0) perimeterRoot.layer = ignoreRaycastLayer;

            const int gridN = 48;
            float cellX = mapBounds.size.x / gridN;
            float cellZ = mapBounds.size.z / gridN;
            float rayTop = mapBounds.max.y + 50f;
            bool[,] hasTerrain = new bool[gridN, gridN];

            float validMinX = float.MaxValue;
            float validMaxX = float.MinValue;
            float validMinZ = float.MaxValue;
            float validMaxZ = float.MinValue;
            float validMinY = float.MaxValue;
            bool anyHit = false;

            for (int ix = 0; ix < gridN; ix++)
            {
                for (int iz = 0; iz < gridN; iz++)
                {
                    float wx = mapBounds.min.x + (ix + 0.5f) * cellX;
                    float wz = mapBounds.min.z + (iz + 0.5f) * cellZ;
                    RaycastHit[] hits = Physics.RaycastAll(new Vector3(wx, rayTop, wz), Vector3.down, 500f);
                    foreach (RaycastHit hit in hits)
                    {
                        if (hit.collider == null) continue;
                        if (hit.collider.transform.IsChildOf(player.transform)) continue;
                        if (hit.collider.transform.root.name == "CharacterPreviewStage") continue;
                        if (hit.collider.transform.root.name == "NPCs") continue;
                        if (hit.collider.transform.root.name == "MapBoundaryWalls") continue;
                        if (IsGrassRoot(hit.collider.transform)) continue;

                        hasTerrain[ix, iz] = true;
                        anyHit = true;
                        validMinX = Mathf.Min(validMinX, wx);
                        validMaxX = Mathf.Max(validMaxX, wx);
                        validMinZ = Mathf.Min(validMinZ, wz);
                        validMaxZ = Mathf.Max(validMaxZ, wz);
                        validMinY = Mathf.Min(validMinY, hit.point.y);
                        break;
                    }
                }
            }

            float wallHeight = mapBounds.size.y + 120f;
            float centerY = mapBounds.center.y + 10f;
            float wallThickness = 2f;

            for (int ix = 0; ix < gridN; ix++)
            {
                for (int iz = 0; iz < gridN; iz++)
                {
                    if (!hasTerrain[ix, iz]) continue;

                    float cx = mapBounds.min.x + (ix + 0.5f) * cellX;
                    float cz = mapBounds.min.z + (iz + 0.5f) * cellZ;

                    if (ix == 0 || !hasTerrain[ix - 1, iz])
                    {
                        CreateBoundaryWall(perimeterRoot.transform, $"P_W_{ix}_{iz}", new Vector3(cx - cellX * 0.5f, centerY, cz), new Vector3(wallThickness, wallHeight, cellZ + 0.5f), ignoreRaycastLayer);
                    }
                    if (ix == gridN - 1 || !hasTerrain[ix + 1, iz])
                    {
                        CreateBoundaryWall(perimeterRoot.transform, $"P_E_{ix}_{iz}", new Vector3(cx + cellX * 0.5f, centerY, cz), new Vector3(wallThickness, wallHeight, cellZ + 0.5f), ignoreRaycastLayer);
                    }
                    if (iz == 0 || !hasTerrain[ix, iz - 1])
                    {
                        CreateBoundaryWall(perimeterRoot.transform, $"P_S_{ix}_{iz}", new Vector3(cx, centerY, cz - cellZ * 0.5f), new Vector3(cellX + 0.5f, wallHeight, wallThickness), ignoreRaycastLayer);
                    }
                    if (iz == gridN - 1 || !hasTerrain[ix, iz + 1])
                    {
                        CreateBoundaryWall(perimeterRoot.transform, $"P_N_{ix}_{iz}", new Vector3(cx, centerY, cz + cellZ * 0.5f), new Vector3(cellX + 0.5f, wallHeight, wallThickness), ignoreRaycastLayer);
                    }
                }
            }

            if (!anyHit)
            {
                validMinX = mapBounds.min.x + 2.5f;
                validMaxX = mapBounds.max.x - 2.5f;
                validMinZ = mapBounds.min.z + 2.5f;
                validMaxZ = mapBounds.max.z - 2.5f;
                validMinY = mapBounds.min.y;
            }

            float thickness = 4f;
            float spanX = (validMaxX - validMinX) + thickness * 2f;
            float spanZ = (validMaxZ - validMinZ) + thickness * 2f;

            CreateBoundaryWall(wallsRoot.transform, "Wall_North", new Vector3((validMinX + validMaxX) * 0.5f, centerY, validMaxZ + thickness * 0.5f), new Vector3(spanX, wallHeight, thickness), ignoreRaycastLayer);
            CreateBoundaryWall(wallsRoot.transform, "Wall_South", new Vector3((validMinX + validMaxX) * 0.5f, centerY, validMinZ - thickness * 0.5f), new Vector3(spanX, wallHeight, thickness), ignoreRaycastLayer);
            CreateBoundaryWall(wallsRoot.transform, "Wall_East", new Vector3(validMaxX + thickness * 0.5f, centerY, (validMinZ + validMaxZ) * 0.5f), new Vector3(thickness, wallHeight, spanZ), ignoreRaycastLayer);
            CreateBoundaryWall(wallsRoot.transform, "Wall_West", new Vector3(validMinX - thickness * 0.5f, centerY, (validMinZ + validMaxZ) * 0.5f), new Vector3(thickness, wallHeight, spanZ), ignoreRaycastLayer);

            Bounds tightBounds = new Bounds();
            tightBounds.SetMinMax(new Vector3(validMinX, validMinY, validMinZ), new Vector3(validMaxX, mapBounds.max.y, validMaxZ));
            return tightBounds;
        }

        private static void CreateBoundaryWall(Transform parent, string name, Vector3 pos, Vector3 size, int layer)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            if (layer >= 0) wall.layer = layer;

            BoxCollider col = wall.AddComponent<BoxCollider>();
            col.size = size;
            col.isTrigger = false;
        }

        private static void SetupNpcsAndDialogue(
            GameObject player,
            PlayerController playerController,
            GameObject canvasObj,
            Bounds mapBounds,
            GameObject swordsmanPrefab,
            GameObject archerPrefab,
            List<Material> boyBodyMats,
            List<Material> girlBodyMats,
            List<Material> kidHairMats,
            Material baseSkinMat)
        {
            GameObject existingNpcs = GameObject.Find("NPCs");
            if (existingNpcs != null)
            {
                Undo.DestroyObjectImmediate(existingNpcs);
            }

            GameObject npcsRoot = new GameObject("NPCs");
            Undo.RegisterCreatedObjectUndo(npcsRoot, "Create NPCs");

            var npcSpecs = new List<(string name, string role, bool isGirl, Vector2 offset, string[] lines)>
            {
                ("Kiko", "Batang Mangangaso", false, new Vector2(-12f, 10f), new[]
                {
                    "Uy! Tara maghanap ng malalaking gagamba sa mga puno!",
                    "Nakakita ako ng may sapot sa gawing silangan kanina."
                }),
                ("Nene", "Batang Mangangaso", true, new Vector2(-28f, 24f), new[]
                {
                    "Hala, ang daming gagamba sa matataas na damo rito!",
                    "Sabihan mo ako kung handa ka nang maglaban sa tingting!"
                }),
                ("Jun-Jun", "Kalaro sa Baryo", false, new Vector2(24f, -14f), new[]
                {
                    "Paborito ko ang Gagambang Talbos! Ang bilis niya kumapit!",
                    "Pindutin ang Shift kung gusto mong tumakbo nang mabilis."
                }),
                ("Bea", "Tagahanap ng Sapot", true, new Vector2(-26f, -24f), new[]
                {
                    "Ingat sa malalim na ilog at matarik na bato, ha?",
                    "Laging dalhin ang lambat mo baka may biglang lumabas!"
                }),
                ("Bong", "Bida sa Tingting", false, new Vector2(36f, 22f), new[]
                {
                    "Walang tatalo sa alaga kong gagamba sa tingting!",
                    "Subukan natin kung sino ang mas mabilis bumalanse!"
                }),
                ("Chloie", "Bida sa Tingting", true, new Vector2(46f, -26f), new[]
                {
                    "Kapag marami ka nang Barya, palakasin mo agad ang lambat mo!",
                    "Pindutin ang B para buksan ang bag anumang oras."
                }),
                ("Miggy", "Tagahanap ng Sapot", false, new Vector2(-48f, 18f), new[]
                {
                    "Nag-iipon ako ng Barya para sa Lambat Antas 3.",
                    "Magdala palagi ng Gamot sa Buhay baka makagat ka."
                }),
                ("Yna", "Kalaro sa Baryo", true, new Vector2(18f, -44f), new[]
                {
                    "Ang saya maglaro rito sa lambak pagkatapos ng klase!",
                    "Pindutin ang M para makita ang buong mapa ng lugar."
                }),
                ("Emman", "Batang Kalaban", false, new Vector2(-42f, -38f), new[]
                {
                    "Tinuturuan ko si Kuryente ng bagong talon sa tingting!",
                    "Talo ang unang mahulog sa patpat, game!"
                }),
                ("Pia", "Batang Kalaban", true, new Vector2(14f, 48f), new[]
                {
                    "Sabi nila may Haring Gagamba raw na nagtatago sa mga puno!",
                    "Pindutin ang P para ayusin ang mga gagamba sa Posporo mo."
                }),
                ("Ramon", "Kampeon ng Kalye", false, new Vector2(-22f, 52f), new[]
                {
                    "Nakita ko lahat ng kalaro natin naghahanap ng sapot sa kalsada.",
                    "Tara, laban ng tingting!"
                }),
                ("Gela", "Kampeon ng Kalye", true, new Vector2(58f, 6f), new[]
                {
                    "Huwag kalimutang pakainin ng Pulot ang alaga mo para lumakas!",
                    "Handa na ang gagamba ko!"
                })
            };

            Vector3 scoutMin = new Vector3(mapBounds.min.x + 5f, mapBounds.min.y, mapBounds.min.z + 5f);
            Vector3 scoutMax = new Vector3(mapBounds.max.x - 5f, mapBounds.max.y, mapBounds.max.z - 5f);

            GameObject uniqueMarker = new GameObject("ModernStreetKidsV9");
            uniqueMarker.transform.SetParent(npcsRoot.transform, false);

            GameObject stickPrefab = EnsureStickPrefab();
            Vector3 basePos = player.transform.position;
            List<Vector3> spawnedNpcPositions = new List<Vector3> { basePos };

            int boyCounter = 0;
            int girlCounter = 0;
            for (int i = 0; i < npcSpecs.Count; i++)
            {
                var spec = npcSpecs[i];
                int varIdx = spec.isGirl ? girlCounter++ : boyCounter++;
                if (swordsmanPrefab == null) continue;

                Vector3 spawnPos = FindClearNpcGround(player, mapBounds, basePos, spec.offset, spawnedNpcPositions);

                GameObject npcObj = PrefabUtility.InstantiatePrefab(swordsmanPrefab, npcsRoot.transform) as GameObject;
                if (npcObj == null) continue;

                npcObj.name = $"NPC_{spec.name}";
                npcObj.transform.position = spawnPos;
                npcObj.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                ApplySmoothKidStyle(npcObj, spec.isGirl, false, varIdx, boyBodyMats, girlBodyMats, kidHairMats, baseSkinMat, false);

                CharacterController cc = npcObj.AddComponent<CharacterController>();
                cc.height = 1.42f;
                cc.radius = 0.30f;
                cc.center = new Vector3(0f, 0.71f, 0f);

                NpcWalker walker = npcObj.AddComponent<NpcWalker>();
                walker.SetScoutBounds(scoutMin, scoutMax);
                SerializedObject wSo = new SerializedObject(walker);
                wSo.FindProperty("heldStickPrefab").objectReferenceValue = stickPrefab;
                wSo.ApplyModifiedProperties();
                NpcDialogue dialogue = npcObj.AddComponent<NpcDialogue>();
                dialogue.Configure(spec.name, spec.role, spec.lines);
            }

            var merchantSpecs = new List<(string name, string role, bool isGirl, Vector2 offset, string[] lines, NpcDialogue.MerchantOffer[] offers)>
            {
                ("Peping", "Batang Tindero", false, new Vector2(10f, -6f),
                    new[] { "Uy! May baon akong gamot at hamog galing bahay. Kuha ka lang!" },
                    new[]
                    {
                        new NpcDialogue.MerchantOffer { itemName = "Gamot sa Buhay", category = "Inumin", description = "Nagbabalik ng +25 Buhay kapag ininom.", isEquippable = false, stock = 3 },
                        new NpcDialogue.MerchantOffer { itemName = "Lunas na Tsaa", category = "Inumin", description = "Mabisa laban sa kagat. Nagbabalik ng +25 Buhay.", isEquippable = false, stock = 3 }
                    }),
                ("Selya", "Batang Maglalako", true, new Vector2(28f, 16f),
                    new[] { "Nagdadala ako ng ekstrang gamot at lambat para sa mga kalaro!" },
                    new[]
                    {
                        new NpcDialogue.MerchantOffer { itemName = "Lunas na Tsaa", category = "Inumin", description = "Mabisa laban sa kagat. Nagbabalik ng +25 Buhay.", isEquippable = false, stock = 3 },
                        new NpcDialogue.MerchantOffer { itemName = "Lambat na Panghuli", category = "Gamit", description = "Matibay na lambat na panghuli ng gagamba sa mga puno at damo.", isEquippable = true, stock = 2, worldPrefab = stickPrefab }
                    }),
                ("Ruben", "Batang Gumagawa ng Lambat", false, new Vector2(-18f, 2f),
                    new[] { "Gawa ko 'tong mga lambat na panghuli! Kailangan mo ba?" },
                    new[]
                    {
                        new NpcDialogue.MerchantOffer { itemName = "Lambat na Panghuli", category = "Gamit", description = "Matibay na lambat na panghuli ng gagamba sa mga puno at damo.", isEquippable = true, stock = 2, worldPrefab = stickPrefab },
                        new NpcDialogue.MerchantOffer { itemName = "Gamot sa Buhay", category = "Inumin", description = "Nagbabalik ng +25 Buhay kapag ininom.", isEquippable = false, stock = 2 }
                    }),
                ("Trina", "Batang Tagabigay ng Hamog", true, new Vector2(-34f, -20f),
                    new[] { "Naghahanda sa paghahanap ng Haring Gagamba? Magbaon ka!" },
                    new[]
                    {
                        new NpcDialogue.MerchantOffer { itemName = "Gamot sa Buhay", category = "Inumin", description = "Nagbabalik ng +25 Buhay kapag ininom.", isEquippable = false, stock = 4 },
                        new NpcDialogue.MerchantOffer { itemName = "Lambat na Panghuli", category = "Gamit", description = "Matibay na lambat na panghuli ng gagamba sa mga puno at damo.", isEquippable = true, stock = 2, worldPrefab = stickPrefab }
                    })
            };

            for (int i = 0; i < merchantSpecs.Count; i++)
            {
                var m = merchantSpecs[i];
                int varIdx = m.isGirl ? girlCounter++ : boyCounter++;
                if (swordsmanPrefab == null) continue;

                Vector3 spawnPos = FindClearNpcGround(player, mapBounds, basePos, m.offset, spawnedNpcPositions);

                GameObject mObj = PrefabUtility.InstantiatePrefab(swordsmanPrefab, npcsRoot.transform) as GameObject;
                if (mObj == null) continue;

                mObj.name = $"Merchant_{m.name}";
                mObj.transform.position = spawnPos;
                mObj.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                ApplySmoothKidStyle(mObj, m.isGirl, false, varIdx, boyBodyMats, girlBodyMats, kidHairMats, baseSkinMat, false);

                CharacterController cc = mObj.AddComponent<CharacterController>();
                cc.height = 1.42f;
                cc.radius = 0.30f;
                cc.center = new Vector3(0f, 0.71f, 0f);

                NpcWalker walker = mObj.AddComponent<NpcWalker>();
                walker.SetScoutBounds(scoutMin, scoutMax);
                SerializedObject mSo = new SerializedObject(walker);
                mSo.FindProperty("heldStickPrefab").objectReferenceValue = stickPrefab;
                mSo.ApplyModifiedProperties();
                NpcDialogue dialogue = mObj.AddComponent<NpcDialogue>();
                dialogue.ConfigureMerchant(m.name, m.role, m.lines, m.offers);
            }

            GameObject promptPanel = CreateSolidBox(canvasObj.transform, "InteractPromptPanel", new Vector2(0f, -260f), new Vector2(400f, 46f), new Color(0.08f, 0.10f, 0.14f, 0.82f));
            AddOutline(promptPanel, new Color(1f, 0.82f, 0.40f, 0.75f), new Vector2(1f, -1f));
            TextMeshProUGUI promptText = CreateText(promptPanel.transform, "PromptText", "[E] Makipag-usap", 17.5f, Vector2.zero, new Vector2(380f, 38f), FontStyles.Bold, Color.white);
            promptPanel.SetActive(false);

            GameObject dialoguePanel = CreateSolidBox(canvasObj.transform, "DialoguePanel", new Vector2(0f, -296f), new Vector2(840f, 268f), new Color(0.88f, 0.86f, 0.80f, 0.98f));
            AddOutline(dialoguePanel, new Color(0.45f, 0.38f, 0.28f, 1f), new Vector2(2f, -2f));
            AddShadow(dialoguePanel);

            TextMeshProUGUI speakerName = CreateText(dialoguePanel.transform, "SpeakerName", "Tao", 26, new Vector2(-200f, 98f), new Vector2(380f, 36f), FontStyles.Bold, new Color(0.45f, 0.24f, 0.02f, 1f));
            speakerName.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI speakerRole = CreateText(dialoguePanel.transform, "SpeakerRole", "Tungkulin", 17, new Vector2(200f, 98f), new Vector2(380f, 30f), FontStyles.Italic, new Color(0.20f, 0.24f, 0.32f, 1f));
            speakerRole.alignment = TextAlignmentOptions.Right;

            CreateSolidBox(dialoguePanel.transform, "AccentLine", new Vector2(0f, 74f), new Vector2(780f, 2f), new Color(0.45f, 0.38f, 0.28f, 0.6f));

            TextMeshProUGUI bodyText = CreateText(dialoguePanel.transform, "DialogueBody", "", 21, new Vector2(0f, 30f), new Vector2(780f, 72f), FontStyles.Normal, new Color(0.08f, 0.10f, 0.14f, 1f));
            bodyText.alignment = TextAlignmentOptions.TopLeft;

            GameObject merchantShopRow = new GameObject("MerchantShopRow");
            merchantShopRow.transform.SetParent(dialoguePanel.transform, false);
            RectTransform shopRect = merchantShopRow.AddComponent<RectTransform>();
            shopRect.anchoredPosition = new Vector2(-95f, -36f);
            shopRect.sizeDelta = new Vector2(580f, 46f);

            Button merchantBtn1 = CreateButton(merchantShopRow.transform, "MerchantOfferBtn1", "Kunin 1", new Vector2(-145f, 0f), new Vector2(275f, 42f), new Color(0.16f, 0.56f, 0.36f, 1f));
            TextMeshProUGUI merchantBtn1Txt = merchantBtn1.GetComponentInChildren<TextMeshProUGUI>();
            merchantBtn1Txt.fontSize = 15;
            Button merchantBtn2 = CreateButton(merchantShopRow.transform, "MerchantOfferBtn2", "Kunin 2", new Vector2(145f, 0f), new Vector2(275f, 42f), new Color(0.20f, 0.44f, 0.72f, 1f));
            TextMeshProUGUI merchantBtn2Txt = merchantBtn2.GetComponentInChildren<TextMeshProUGUI>();
            merchantBtn2Txt.fontSize = 15;
            merchantShopRow.SetActive(false);

            TextMeshProUGUI continueHint = CreateText(dialoguePanel.transform, "ContinueHint", "[E] Susunod", 16, new Vector2(290f, -90f), new Vector2(220f, 28f), FontStyles.Bold, new Color(0.32f, 0.22f, 0.08f, 1f));
            continueHint.alignment = TextAlignmentOptions.Right;

            dialoguePanel.SetActive(false);

            NpcInteractionManager mgr = canvasObj.GetComponent<NpcInteractionManager>();
            if (mgr == null) mgr = canvasObj.AddComponent<NpcInteractionManager>();

            SerializedObject mgrSo = new SerializedObject(mgr);
            mgrSo.FindProperty("playerTransform").objectReferenceValue = player.transform;
            mgrSo.FindProperty("playerController").objectReferenceValue = playerController;
            mgrSo.FindProperty("backpackManager").objectReferenceValue = canvasObj.GetComponent<BackpackManager>();
            mgrSo.FindProperty("promptPanel").objectReferenceValue = promptPanel;
            mgrSo.FindProperty("promptText").objectReferenceValue = promptText;
            mgrSo.FindProperty("dialoguePanel").objectReferenceValue = dialoguePanel;
            mgrSo.FindProperty("speakerNameText").objectReferenceValue = speakerName;
            mgrSo.FindProperty("speakerRoleText").objectReferenceValue = speakerRole;
            mgrSo.FindProperty("dialogueBodyText").objectReferenceValue = bodyText;
            mgrSo.FindProperty("continueHintText").objectReferenceValue = continueHint;
            mgrSo.FindProperty("merchantShopRow").objectReferenceValue = merchantShopRow;
            mgrSo.FindProperty("merchantButton1").objectReferenceValue = merchantBtn1;
            mgrSo.FindProperty("merchantButton1Text").objectReferenceValue = merchantBtn1Txt;
            mgrSo.FindProperty("merchantButton2").objectReferenceValue = merchantBtn2;
            mgrSo.FindProperty("merchantButton2Text").objectReferenceValue = merchantBtn2Txt;
            mgrSo.ApplyModifiedProperties();
        }

        private static void SetupBackpackAndPickups(GameObject player, PlayerController playerController, GameObject canvasObj, GameplayHudController gameplayHud)
        {
            GameObject stickPrefab = EnsureStickPrefab();

            GameObject existingPickups = GameObject.Find("WorldPickups");
            if (existingPickups != null)
            {
                Undo.DestroyObjectImmediate(existingPickups);
            }

            GameObject pickupsRoot = new GameObject("WorldPickups");
            Undo.RegisterCreatedObjectUndo(pickupsRoot, "Create WorldPickups");

            var pickupOffsets = new[] { new Vector2(3.5f, 2.5f), new Vector2(-4.5f, 4.0f) };
            Vector3 basePos = player.transform.position;
            for (int i = 0; i < pickupOffsets.Length; i++)
            {
                if (stickPrefab == null) continue;

                Vector2 offset = pickupOffsets[i];
                Vector3 probe = new Vector3(basePos.x + offset.x, basePos.y + 25f, basePos.z + offset.y);
                Vector3 spawnPos = TryRaycastSolidGround(player, probe, out Vector3 hitPoint)
                    ? hitPoint + Vector3.up * 0.55f
                    : basePos + new Vector3(offset.x, 0.55f, offset.y);

                GameObject itemObj = PrefabUtility.InstantiatePrefab(stickPrefab, pickupsRoot.transform) as GameObject;
                if (itemObj == null) continue;

                itemObj.name = $"Pickup_Stick_{i + 1}";
                itemObj.transform.position = spawnPos;
                itemObj.transform.localScale = Vector3.one * 1.4f;

                WorldPickup wp = itemObj.AddComponent<WorldPickup>();
                wp.Configure("Lambat na Panghuli", "Gamit", "Matibay na lambat na panghuli ng gagamba sa mga puno at damo.", stickPrefab, true);
            }

            // Refresh icon asset for the Catching Net so bag & hotbar show the net immediately
            EnsureIconSprite("Icon_Stick", HudIconFactory.CreateCatchNet);

            GameObject hudBar = CreateSolidBox(canvasObj.transform, "BackpackHudBar", new Vector2(-20f, 18f), new Vector2(360f, 82f), new Color(0.08f, 0.10f, 0.14f, 0.72f));
            RectTransform hudRect = hudBar.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(1f, 0f);
            hudRect.anchorMax = new Vector2(1f, 0f);
            hudRect.pivot = new Vector2(1f, 0f);
            hudRect.anchoredPosition = new Vector2(-20f, 18f);
            AddOutline(hudBar, new Color(1f, 1f, 1f, 0.18f), new Vector2(1f, -1f));
            Image hudBackpackIcon = CreateIcon(hudBar.transform, "Icon_Backpack", new Vector2(-132f, 0f), new Vector2(46f, 46f), EnsureIconSprite("Icon_Backpack", HudIconFactory.CreateBackpack));
            TextMeshProUGUI hudCountText = CreateText(hudBar.transform, "HudCountText", "[B] Bag (0/12)", 18, new Vector2(28f, 16f), new Vector2(250f, 30f), FontStyles.Bold, Color.white);
            hudCountText.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI hudEquippedText = CreateText(hudBar.transform, "HudEquippedText", "Hawakan: Wala", 14.5f, new Vector2(28f, -16f), new Vector2(250f, 26f), FontStyles.Normal, new Color(1f, 0.82f, 0.40f, 1f));
            hudEquippedText.alignment = TextAlignmentOptions.Left;

            GameObject pickupPromptPanel = CreateSolidBox(canvasObj.transform, "PickupPromptPanel", new Vector2(0f, -200f), new Vector2(380f, 44f), new Color(0.08f, 0.10f, 0.14f, 0.82f));
            AddOutline(pickupPromptPanel, new Color(0.43f, 0.91f, 0.72f, 0.75f), new Vector2(1f, -1f));
            TextMeshProUGUI pickupPromptText = CreateText(pickupPromptPanel.transform, "PickupPromptText", "[F] Pulutin", 17, Vector2.zero, new Vector2(356f, 36f), FontStyles.Bold, Color.white);
            pickupPromptPanel.SetActive(false);

            GameObject backpackPanel = CreateSolidBox(canvasObj.transform, "BackpackPanel", Vector2.zero, new Vector2(900f, 580f), new Color(0.08f, 0.11f, 0.18f, 0.98f));
            AddOutline(backpackPanel, new Color(0.96f, 0.76f, 0.24f, 0.85f), new Vector2(2f, -2f));
            AddShadow(backpackPanel);
            CreateSolidBox(backpackPanel.transform, "TopAccentBar", new Vector2(0f, 287f), new Vector2(900f, 6f), new Color(0.96f, 0.74f, 0.20f, 1f));

            CreateText(backpackPanel.transform, "BackpackTitle", "BAG NG KAGAMITAN", 30, new Vector2(-220f, 240f), new Vector2(400f, 44f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f)).alignment = TextAlignmentOptions.Left;
            CreateSolidBox(backpackPanel.transform, "AccentLine", new Vector2(0f, 206f), new Vector2(840f, 2f), new Color(1f, 1f, 1f, 0.16f));

            Button closeBtn = CreateButton(backpackPanel.transform, "CloseBackpackButton", "X", new Vector2(405f, 240f), new Vector2(44f, 44f), new Color(0.68f, 0.20f, 0.24f, 1f));

            const int slotCount = 12;
            Button[] slotBtns = new Button[slotCount];
            Image[] slotIcons = new Image[slotCount];
            TextMeshProUGUI[] slotNames = new TextMeshProUGUI[slotCount];
            TextMeshProUGUI[] slotCounts = new TextMeshProUGUI[slotCount];

            for (int i = 0; i < slotCount; i++)
            {
                int col = i % 4;
                int row = i / 4;
                Vector2 pos = new Vector2(-345f + col * 145f, 125f - row * 125f);

                GameObject slotObj = CreateSolidBox(backpackPanel.transform, $"Slot_{i}", pos, new Vector2(132f, 112f), new Color(0.11f, 0.15f, 0.23f, 1f));
                AddOutline(slotObj, new Color(0.32f, 0.42f, 0.60f, 0.85f), new Vector2(1.5f, -1.5f));
                Button btn = slotObj.AddComponent<Button>();
                btn.targetGraphic = slotObj.GetComponent<Image>();

                Image iconImg = CreateIcon(slotObj.transform, "Icon_Slot", new Vector2(0f, 16f), new Vector2(50f, 50f));
                TextMeshProUGUI nameTxt = CreateText(slotObj.transform, "ItemName", "Bakante", 13, new Vector2(0f, -24f), new Vector2(120f, 30f), FontStyles.Bold, Color.white);
                TextMeshProUGUI countTxt = CreateText(slotObj.transform, "ItemCount", "", 13, new Vector2(0f, -42f), new Vector2(116f, 20f), FontStyles.Bold, new Color(0.98f, 0.82f, 0.36f, 1f));
                countTxt.alignment = TextAlignmentOptions.Right;

                slotBtns[i] = btn;
                slotIcons[i] = iconImg;
                slotNames[i] = nameTxt;
                slotCounts[i] = countTxt;
            }

            GameObject detailsBox = CreateSolidBox(backpackPanel.transform, "DetailsBox", new Vector2(265f, 0f), new Vector2(290f, 360f), new Color(0.11f, 0.15f, 0.23f, 1f));
            AddOutline(detailsBox, new Color(0.36f, 0.56f, 0.78f, 0.85f), new Vector2(1.5f, -1.5f));

            Image detailIcon = CreateIcon(detailsBox.transform, "Icon_Detail", new Vector2(0f, 132f), new Vector2(68f, 68f));
            TextMeshProUGUI detailTitle = CreateText(detailsBox.transform, "DetailTitle", "Pumili ng Gamit", 20, new Vector2(0f, 76f), new Vector2(260f, 44f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));
            TextMeshProUGUI detailDesc = CreateText(detailsBox.transform, "DetailDesc", "", 15, new Vector2(0f, -2f), new Vector2(256f, 92f), FontStyles.Normal, new Color(0.84f, 0.89f, 0.96f, 1f));
            detailDesc.alignment = TextAlignmentOptions.TopLeft;

            Button useEquipBtn = CreateButton(detailsBox.transform, "UseEquipButton", "ISUOT", new Vector2(0f, -85f), new Vector2(240f, 54f), new Color(0.14f, 0.66f, 0.38f, 1f));
            TextMeshProUGUI useEquipBtnText = useEquipBtn.GetComponentInChildren<TextMeshProUGUI>();
            Button dropBtn = CreateButton(detailsBox.transform, "DropButton", "ITAPON", new Vector2(0f, -148f), new Vector2(240f, 48f), new Color(0.64f, 0.22f, 0.24f, 1f));

            backpackPanel.SetActive(false);

            BackpackManager bm = canvasObj.GetComponent<BackpackManager>();
            if (bm == null) bm = canvasObj.AddComponent<BackpackManager>();

            SerializedObject bmSo = new SerializedObject(bm);
            bmSo.FindProperty("playerController").objectReferenceValue = playerController;
            bmSo.FindProperty("playerTransform").objectReferenceValue = player.transform;
            bmSo.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            bmSo.FindProperty("hudBar").objectReferenceValue = hudBar;
            bmSo.FindProperty("hudBackpackIcon").objectReferenceValue = hudBackpackIcon;
            bmSo.FindProperty("hudCountText").objectReferenceValue = hudCountText;
            bmSo.FindProperty("hudEquippedText").objectReferenceValue = hudEquippedText;
            bmSo.FindProperty("backpackPanel").objectReferenceValue = backpackPanel;
            bmSo.FindProperty("pickupPromptPanel").objectReferenceValue = pickupPromptPanel;
            bmSo.FindProperty("pickupPromptText").objectReferenceValue = pickupPromptText;
            bmSo.FindProperty("detailIconImage").objectReferenceValue = detailIcon;
            bmSo.FindProperty("detailTitleText").objectReferenceValue = detailTitle;
            bmSo.FindProperty("detailDescText").objectReferenceValue = detailDesc;
            bmSo.FindProperty("useEquipButton").objectReferenceValue = useEquipBtn;
            bmSo.FindProperty("useEquipButtonText").objectReferenceValue = useEquipBtnText;
            bmSo.FindProperty("dropButton").objectReferenceValue = dropBtn;
            bmSo.FindProperty("closeButton").objectReferenceValue = closeBtn;
            bmSo.FindProperty("stickPrefab").objectReferenceValue = stickPrefab;

            AssignObjectArray(bmSo.FindProperty("slotButtons"), slotBtns);
            AssignObjectArray(bmSo.FindProperty("slotIcons"), slotIcons);
            AssignObjectArray(bmSo.FindProperty("slotNameTexts"), slotNames);
            AssignObjectArray(bmSo.FindProperty("slotCountTexts"), slotCounts);

            GameObject hotbarPanel = CreateSolidBox(canvasObj.transform, "HotbarPanel", Vector2.zero, new Vector2(376f, 86f), new Color(0.08f, 0.10f, 0.14f, 0.72f));
            RectTransform hbRect = hotbarPanel.GetComponent<RectTransform>();
            hbRect.anchorMin = new Vector2(0.5f, 0f);
            hbRect.anchorMax = new Vector2(0.5f, 0f);
            hbRect.pivot = new Vector2(0.5f, 0f);
            hbRect.anchoredPosition = new Vector2(0f, 18f);
            AddOutline(hotbarPanel, new Color(1f, 1f, 1f, 0.18f), new Vector2(1f, -1f));

            const int hbCount = 5;
            Outline[] hbOutlines = new Outline[hbCount];
            Image[] hbIcons = new Image[hbCount];
            TextMeshProUGUI[] hbCounts = new TextMeshProUGUI[hbCount];
            for (int i = 0; i < hbCount; i++)
            {
                float x = -140f + i * 70f;
                GameObject slot = CreateSolidBox(hotbarPanel.transform, $"HotbarSlot_{i + 1}", new Vector2(x, 8f), new Vector2(58f, 58f), new Color(1f, 1f, 1f, 0.08f));
                hbOutlines[i] = AddOutline(slot, new Color(1f, 1f, 1f, 0.20f), new Vector2(1f, -1f));
                hbIcons[i] = CreateIcon(slot.transform, $"Icon_Hb_{i + 1}", Vector2.zero, new Vector2(40f, 40f));
                hbIcons[i].enabled = false;

                TextMeshProUGUI cnt = CreateText(slot.transform, "Count", "", 14.5f, new Vector2(18f, -17f), new Vector2(26f, 20f), FontStyles.Bold, Color.white);
                Shadow cntSh = cnt.gameObject.AddComponent<Shadow>();
                cntSh.effectColor = new Color(0f, 0f, 0f, 0.85f);
                cntSh.effectDistance = new Vector2(1f, -1f);
                hbCounts[i] = cnt;

                CreateText(hotbarPanel.transform, $"Key_{i + 1}", $"[{i + 1}]", 13, new Vector2(x, -31f), new Vector2(44f, 18f), FontStyles.Bold, new Color(0.86f, 0.90f, 0.96f, 0.92f));
            }

            bmSo.FindProperty("hotbarPanel").objectReferenceValue = hotbarPanel;
            AssignObjectArray(bmSo.FindProperty("hotbarOutlines"), hbOutlines);
            AssignObjectArray(bmSo.FindProperty("hotbarIcons"), hbIcons);
            AssignObjectArray(bmSo.FindProperty("hotbarCountTexts"), hbCounts);
            bmSo.ApplyModifiedProperties();
        }

        private static GameplayHudController SetupGameplayHud(GameObject canvasObj, Transform cameraRig, PlayerController playerController, int viewModelLayer, int skyPropsLayer)
        {
            GameObject hudRoot = new GameObject("GameplayHud");
            hudRoot.transform.SetParent(canvasObj.transform, false);
            RectTransform rootRect = hudRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            GameObject themeMarker = new GameObject("HudThemeV4");
            themeMarker.transform.SetParent(hudRoot.transform, false);

            GameObject statusPanel = CreateSolidBox(hudRoot.transform, "PlayerStatusPanel", Vector2.zero, new Vector2(336f, 88f), new Color(0f, 0f, 0f, 0f));
            statusPanel.GetComponent<Image>().raycastTarget = false;
            RectTransform statusRect = statusPanel.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0f, 1f);
            statusRect.anchorMax = new Vector2(0f, 1f);
            statusRect.pivot = new Vector2(0f, 1f);
            statusRect.anchoredPosition = new Vector2(20f, -18f);

            GameObject avatarFrame = CreateSolidBox(statusPanel.transform, "AvatarFrame", new Vector2(-134f, 14f), new Vector2(68f, 60f), new Color(0.06f, 0.08f, 0.11f, 0.82f));
            AddOutline(avatarFrame, new Color(1f, 1f, 1f, 0.34f), new Vector2(1.5f, -1.5f));
            Image playerIcon = CreateIcon(avatarFrame.transform, "Icon_Player", Vector2.zero, new Vector2(46f, 46f), EnsureIconSprite("Icon_Player", HudIconFactory.CreatePlayer));

            GameObject lvlBadge = CreateSolidBox(statusPanel.transform, "LevelBadge", new Vector2(-134f, -30f), new Vector2(68f, 24f), new Color(0.95f, 0.72f, 0.18f, 1f));
            Image starIcon = CreateIcon(lvlBadge.transform, "Icon_Star", new Vector2(-24f, 0f), new Vector2(13f, 13f), EnsureIconSprite("Icon_Star", HudIconFactory.CreateStar));
            starIcon.color = new Color(0.06f, 0.08f, 0.11f, 1f);
            TextMeshProUGUI lvlText = CreateText(lvlBadge.transform, "LevelText", "ANTAS 1", 13f, new Vector2(7f, 0f), new Vector2(52f, 20f), FontStyles.Bold, new Color(0.06f, 0.08f, 0.11f, 1f));
            lvlText.enableAutoSizing = true;
            lvlText.fontSizeMin = 10.5f;
            lvlText.fontSizeMax = 13.5f;

            TextMeshProUGUI nameText = CreateText(statusPanel.transform, "PlayerNameText", "JUAN", 22f, new Vector2(22f, 30f), new Vector2(232f, 28f), FontStyles.Bold, Color.white);
            nameText.alignment = TextAlignmentOptions.Left;
            nameText.textWrappingMode = TextWrappingModes.NoWrap;
            Shadow nameSh = nameText.gameObject.GetComponent<Shadow>();
            if (nameSh == null) nameSh = nameText.gameObject.AddComponent<Shadow>();
            nameSh.effectColor = new Color(0f, 0f, 0f, 0.90f);
            nameSh.effectDistance = new Vector2(1.4f, -1.4f);

            Image heartIcon = CreateIcon(statusPanel.transform, "Icon_Heart", new Vector2(-80f, 0f), new Vector2(22f, 22f), EnsureIconSprite("Icon_Heart", HudIconFactory.CreateHeart));
            Shadow heartSh = heartIcon.gameObject.AddComponent<Shadow>();
            heartSh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            heartSh.effectDistance = new Vector2(1f, -1f);
            GameObject hpBg = CreateSolidBox(statusPanel.transform, "HealthBarBg", new Vector2(46f, 0f), new Vector2(222f, 22f), new Color(0.04f, 0.06f, 0.09f, 0.84f));
            AddOutline(hpBg, new Color(1f, 1f, 1f, 0.24f), new Vector2(1f, -1f));
            GameObject hpFillObj = CreateSolidBox(hpBg.transform, "HealthFill", Vector2.zero, new Vector2(222f, 22f), new Color(0.15f, 0.76f, 0.42f, 1f));
            Image hpFill = hpFillObj.GetComponent<Image>();
            TextMeshProUGUI hpText = CreateText(hpBg.transform, "HealthText", "100 / 100", 16f, Vector2.zero, new Vector2(212f, 20f), FontStyles.Bold, Color.white);
            Shadow hpSh = hpText.gameObject.GetComponent<Shadow>();
            if (hpSh == null) hpSh = hpText.gameObject.AddComponent<Shadow>();
            hpSh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            hpSh.effectDistance = new Vector2(1.2f, -1.2f);

            Image stamIcon = CreateIcon(statusPanel.transform, "Icon_Stamina", new Vector2(-80f, -28f), new Vector2(22f, 22f), EnsureIconSprite("Icon_Stamina", HudIconFactory.CreateStamina));
            Shadow stamSh = stamIcon.gameObject.AddComponent<Shadow>();
            stamSh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            stamSh.effectDistance = new Vector2(1f, -1f);
            GameObject stamBg = CreateSolidBox(statusPanel.transform, "StaminaBarBg", new Vector2(46f, -28f), new Vector2(222f, 20f), new Color(0.04f, 0.06f, 0.09f, 0.84f));
            AddOutline(stamBg, new Color(1f, 1f, 1f, 0.24f), new Vector2(1f, -1f));
            GameObject stamFillObj = CreateSolidBox(stamBg.transform, "StaminaFill", Vector2.zero, new Vector2(222f, 20f), new Color(0.95f, 0.68f, 0.14f, 1f));
            Image stamFill = stamFillObj.GetComponent<Image>();
            TextMeshProUGUI stamText = CreateText(stamBg.transform, "StaminaText", "100 / 100", 15f, Vector2.zero, new Vector2(212f, 18f), FontStyles.Bold, Color.white);
            Shadow stSh = stamText.gameObject.GetComponent<Shadow>();
            if (stSh == null) stSh = stamText.gameObject.AddComponent<Shadow>();
            stSh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            stSh.effectDistance = new Vector2(1.2f, -1.2f);

            // Separated Bottom-Left Barya Counter
            GameObject baryaPanel = CreateSolidBox(hudRoot.transform, "BaryaHudPanel", Vector2.zero, new Vector2(196f, 48f), new Color(0.06f, 0.08f, 0.11f, 0.82f));
            RectTransform baryaPanelRect = baryaPanel.GetComponent<RectTransform>();
            baryaPanelRect.anchorMin = Vector2.zero;
            baryaPanelRect.anchorMax = Vector2.zero;
            baryaPanelRect.pivot = Vector2.zero;
            baryaPanelRect.anchoredPosition = new Vector2(20f, 20f);
            AddOutline(baryaPanel, new Color(1f, 0.82f, 0.36f, 0.45f), new Vector2(1f, -1f));

            CreateSolidBox(baryaPanel.transform, "BaryaAccent", new Vector2(-96f, 0f), new Vector2(4f, 48f), new Color(0.96f, 0.74f, 0.20f, 1f));
            Image coinIcon = CreateIcon(baryaPanel.transform, "Icon_Coin", new Vector2(-66f, 0f), new Vector2(30f, 30f), EnsureIconSprite("Icon_Coin", HudIconFactory.CreateCoin));
            Shadow coinSh = coinIcon.gameObject.AddComponent<Shadow>();
            coinSh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            coinSh.effectDistance = new Vector2(1.2f, -1.2f);

            TextMeshProUGUI baryaText = CreateText(baryaPanel.transform, "BaryaProfileText", "25 Barya", 21f, new Vector2(22f, 0f), new Vector2(132f, 34f), FontStyles.Bold, new Color(1f, 0.82f, 0.40f, 1f));
            baryaText.alignment = TextAlignmentOptions.Left;
            baryaText.textWrappingMode = TextWrappingModes.NoWrap;
            baryaText.enableAutoSizing = true;
            baryaText.fontSizeMin = 16f;
            baryaText.fontSizeMax = 21f;
            Shadow baryaSh = baryaText.gameObject.GetComponent<Shadow>();
            if (baryaSh == null) baryaSh = baryaText.gameObject.AddComponent<Shadow>();
            baryaSh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            baryaSh.effectDistance = new Vector2(1.3f, -1.3f);

            GameObject compassPanel = new GameObject("CompassPanel");
            compassPanel.transform.SetParent(hudRoot.transform, false);
            RectTransform compassRect = compassPanel.AddComponent<RectTransform>();
            compassRect.anchorMin = new Vector2(0.5f, 1f);
            compassRect.anchorMax = new Vector2(0.5f, 1f);
            compassRect.pivot = new Vector2(0.5f, 1f);
            compassRect.anchoredPosition = new Vector2(0f, -14f);
            compassRect.sizeDelta = new Vector2(320f, 32f);

            TextMeshProUGUI compassDir = CreateText(compassPanel.transform, "CompassDirection", "W   •   NW   •   N", 20, Vector2.zero, new Vector2(320f, 30f), FontStyles.Bold, new Color(1f, 1f, 1f, 0.88f));
            Shadow compassDirSh = compassDir.gameObject.AddComponent<Shadow>();
            compassDirSh.effectColor = new Color(0f, 0f, 0f, 0.88f);
            compassDirSh.effectDistance = new Vector2(1.2f, -1.2f);

            TextMeshProUGUI compassDeg = CreateText(compassPanel.transform, "CompassDegrees", "", 12, Vector2.zero, new Vector2(80f, 20f), FontStyles.Normal, Color.white);
            compassDeg.gameObject.SetActive(false);

            // Top-Right Clickable Circular Minimap + Readable Clock + Current Quest
            Sprite circleSprite = EnsureCircleSprite("MinimapCircle", Color.white);
            GameObject minimapFrame = new GameObject("MinimapFrame");
            minimapFrame.transform.SetParent(hudRoot.transform, false);
            RectTransform mmFrameRect = minimapFrame.AddComponent<RectTransform>();
            mmFrameRect.anchorMin = new Vector2(1f, 1f);
            mmFrameRect.anchorMax = new Vector2(1f, 1f);
            mmFrameRect.pivot = new Vector2(1f, 1f);
            mmFrameRect.anchoredPosition = new Vector2(-28f, -18f);
            mmFrameRect.sizeDelta = new Vector2(152f, 152f);
            Image mmBorder = minimapFrame.AddComponent<Image>();
            mmBorder.sprite = circleSprite;
            mmBorder.color = new Color(0.88f, 0.86f, 0.80f, 1f);
            AddOutline(minimapFrame, new Color(0.45f, 0.38f, 0.28f, 1f), new Vector2(2f, -2f));
            Button mmButton = minimapFrame.AddComponent<Button>();
            mmButton.targetGraphic = mmBorder;

            GameObject mmMaskObj = new GameObject("MinimapMask");
            mmMaskObj.transform.SetParent(minimapFrame.transform, false);
            RectTransform mmMaskRect = mmMaskObj.AddComponent<RectTransform>();
            mmMaskRect.anchorMin = Vector2.zero;
            mmMaskRect.anchorMax = Vector2.one;
            mmMaskRect.offsetMin = new Vector2(6f, 6f);
            mmMaskRect.offsetMax = new Vector2(-6f, -6f);
            Image mmMaskImg = mmMaskObj.AddComponent<Image>();
            mmMaskImg.sprite = circleSprite;
            mmMaskImg.raycastTarget = false;
            Mask mmMask = mmMaskObj.AddComponent<Mask>();
            mmMask.showMaskGraphic = false;

            GameObject mmRawObj = new GameObject("MinimapRaw");
            mmRawObj.transform.SetParent(mmMaskObj.transform, false);
            RectTransform mmRawRect = mmRawObj.AddComponent<RectTransform>();
            mmRawRect.anchorMin = Vector2.zero;
            mmRawRect.anchorMax = Vector2.one;
            mmRawRect.offsetMin = Vector2.zero;
            mmRawRect.offsetMax = Vector2.zero;
            RawImage mmRaw = mmRawObj.AddComponent<RawImage>();
            mmRaw.raycastTarget = false;

            GameObject mmArrowObj = new GameObject("MinimapArrow");
            mmArrowObj.transform.SetParent(minimapFrame.transform, false);
            RectTransform mmArrowRect = mmArrowObj.AddComponent<RectTransform>();
            mmArrowRect.anchoredPosition = Vector2.zero;
            mmArrowRect.sizeDelta = new Vector2(20f, 20f);
            Image mmArrowImg = mmArrowObj.AddComponent<Image>();
            mmArrowImg.sprite = EnsureArrowSprite("MinimapPlayerArrow", Color.white);
            mmArrowImg.color = new Color(0.95f, 0.25f, 0.25f, 1f);
            mmArrowImg.raycastTarget = false;

            GameObject mapPill = CreateSolidBox(minimapFrame.transform, "MapKeyHint", new Vector2(0f, -66f), new Vector2(82f, 22f), new Color(0.12f, 0.15f, 0.22f, 0.95f));
            AddOutline(mapPill, new Color(0.86f, 0.64f, 0.18f, 1f), new Vector2(1f, -1f));
            TextMeshProUGUI mapPillTxt = CreateText(mapPill.transform, "MapKeyTxt", "[M] MAPA", 11, Vector2.zero, new Vector2(78f, 20f), FontStyles.Bold, Color.white);
            mapPillTxt.raycastTarget = false;

            GameObject clockPanel = CreateSolidBox(hudRoot.transform, "ClockPanel", Vector2.zero, new Vector2(276f, 32f), new Color(0.08f, 0.10f, 0.14f, 0.72f));
            RectTransform clockPanelRect = clockPanel.GetComponent<RectTransform>();
            clockPanelRect.anchorMin = new Vector2(1f, 1f);
            clockPanelRect.anchorMax = new Vector2(1f, 1f);
            clockPanelRect.pivot = new Vector2(1f, 1f);
            clockPanelRect.anchoredPosition = new Vector2(-20f, -180f);
            AddOutline(clockPanel, new Color(1f, 1f, 1f, 0.18f), new Vector2(1f, -1f));
            TextMeshProUGUI clockTxt = CreateText(clockPanel.transform, "ClockText", "08:02 AM • Araw 1 • Maaliwalas", 14.5f, Vector2.zero, new Vector2(256f, 26f), FontStyles.Bold, Color.white);
            clockTxt.textWrappingMode = TextWrappingModes.NoWrap;

            GameObject questPanel = CreateSolidBox(hudRoot.transform, "CurrentQuestPanel", Vector2.zero, new Vector2(276f, 82f), new Color(0.08f, 0.10f, 0.14f, 0.72f));
            RectTransform qRect = questPanel.GetComponent<RectTransform>();
            qRect.anchorMin = new Vector2(1f, 1f);
            qRect.anchorMax = new Vector2(1f, 1f);
            qRect.pivot = new Vector2(1f, 1f);
            qRect.anchoredPosition = new Vector2(-20f, -220f);
            AddOutline(questPanel, new Color(1f, 1f, 1f, 0.18f), new Vector2(1f, -1f));
            TextMeshProUGUI qTitle = CreateText(questPanel.transform, "QuestTitle", "KASALUKUYANG MISYON", 12.5f, new Vector2(0f, 23f), new Vector2(248f, 20f), FontStyles.Bold, new Color(1f, 0.82f, 0.40f, 1f));
            qTitle.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI qBody = CreateText(questPanel.transform, "QuestBody", "Manghuli ng Gagamba (1/3)\n<color=#FFD166>XP: 0 / 100</color>", 14.5f, new Vector2(0f, -10f), new Vector2(248f, 44f), FontStyles.Bold, Color.white);
            qBody.alignment = TextAlignmentOptions.TopLeft;

            // Minimap Orthographic Camera on Player
            GameObject existingMmCam = GameObject.Find("Player/MinimapCamera");
            if (existingMmCam != null) Undo.DestroyObjectImmediate(existingMmCam);
            GameObject mmCamObj = new GameObject("MinimapCamera");
            mmCamObj.transform.SetParent(playerController.transform, false);
            mmCamObj.transform.localPosition = new Vector3(0f, 45f, 0f);
            mmCamObj.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Camera mmCam = mmCamObj.AddComponent<Camera>();
            mmCam.orthographic = true;
            mmCam.orthographicSize = 26f;
            mmCam.clearFlags = CameraClearFlags.SolidColor;
            mmCam.backgroundColor = new Color(0.32f, 0.48f, 0.24f, 1f);
            if (viewModelLayer >= 0) mmCam.cullingMask &= ~(1 << viewModelLayer);
            if (skyPropsLayer >= 0) mmCam.cullingMask &= ~(1 << skyPropsLayer);

            GameplayHudController hud = canvasObj.GetComponent<GameplayHudController>();
            if (hud == null) hud = canvasObj.AddComponent<GameplayHudController>();

            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("hudRoot").objectReferenceValue = hudRoot;
            hudSo.FindProperty("playerController").objectReferenceValue = playerController;
            hudSo.FindProperty("playerIconImage").objectReferenceValue = playerIcon;
            hudSo.FindProperty("heartIconImage").objectReferenceValue = heartIcon;
            hudSo.FindProperty("staminaIconImage").objectReferenceValue = stamIcon;
            hudSo.FindProperty("coinIconImage").objectReferenceValue = coinIcon;
            hudSo.FindProperty("compassIconImage").objectReferenceValue = null;
            hudSo.FindProperty("playerNameText").objectReferenceValue = nameText;
            hudSo.FindProperty("levelBadgeText").objectReferenceValue = lvlText;
            hudSo.FindProperty("baryaProfileText").objectReferenceValue = baryaText;
            hudSo.FindProperty("healthFillImage").objectReferenceValue = hpFill;
            hudSo.FindProperty("healthText").objectReferenceValue = hpText;
            hudSo.FindProperty("staminaFillImage").objectReferenceValue = stamFill;
            hudSo.FindProperty("staminaText").objectReferenceValue = stamText;
            hudSo.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            hudSo.FindProperty("compassDirectionText").objectReferenceValue = compassDir;
            hudSo.FindProperty("compassDegreesText").objectReferenceValue = compassDeg;
            hudSo.FindProperty("minimapCamera").objectReferenceValue = mmCam;
            hudSo.FindProperty("minimapRawImage").objectReferenceValue = mmRaw;
            hudSo.FindProperty("minimapArrowRect").objectReferenceValue = mmArrowRect;
            hudSo.FindProperty("clockText").objectReferenceValue = clockTxt;
            hudSo.FindProperty("questBodyText").objectReferenceValue = qBody;
            hudSo.ApplyModifiedProperties();

            return hud;
        }

        private static void SetupInteractiveMap(
            GameObject canvasObj,
            Transform playerTransform,
            Transform cameraRig,
            Camera playerCamera,
            PlayerController playerController,
            GameplayHudController gameplayHud,
            Bounds mapBounds,
            int viewModelLayer,
            int skyPropsLayer)
        {
            GameObject oldCam = GameObject.Find("FullMapCamera");
            if (oldCam != null) Undo.DestroyObjectImmediate(oldCam);

            GameObject camObj = new GameObject("FullMapCamera");
            Undo.RegisterCreatedObjectUndo(camObj, "Create FullMapCamera");
            camObj.transform.position = new Vector3(mapBounds.center.x, mapBounds.max.y + 85f, mapBounds.center.z);
            camObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Camera mapCam = camObj.AddComponent<Camera>();
            mapCam.orthographic = true;
            mapCam.orthographicSize = Mathf.Max(mapBounds.extents.x, mapBounds.extents.z, 28f) * 1.05f;
            mapCam.farClipPlane = mapBounds.size.y + 220f;
            mapCam.depth = 10f;
            mapCam.clearFlags = CameraClearFlags.SolidColor;
            mapCam.backgroundColor = new Color(0.24f, 0.40f, 0.18f, 1f);
            if (viewModelLayer >= 0) mapCam.cullingMask &= ~(1 << viewModelLayer);
            if (skyPropsLayer >= 0) mapCam.cullingMask &= ~(1 << skyPropsLayer);
            UniversalAdditionalCameraData mapCamData = EnsureComponent<UniversalAdditionalCameraData>(camObj);
            mapCamData.renderType = CameraRenderType.Base;
            mapCam.enabled = false;

            GameObject modal = new GameObject("InteractiveMapModal");
            modal.transform.SetParent(canvasObj.transform, false);
            RectTransform modalRect = modal.AddComponent<RectTransform>();
            modalRect.anchorMin = Vector2.zero;
            modalRect.anchorMax = Vector2.one;
            modalRect.offsetMin = Vector2.zero;
            modalRect.offsetMax = Vector2.zero;

            GameObject markersContainer = new GameObject("MarkersContainer");
            markersContainer.transform.SetParent(modal.transform, false);
            RectTransform markersRect = markersContainer.AddComponent<RectTransform>();
            markersRect.anchorMin = Vector2.zero;
            markersRect.anchorMax = Vector2.one;
            markersRect.offsetMin = Vector2.zero;
            markersRect.offsetMax = Vector2.zero;

            GameObject pMarkObj = new GameObject("MapPlayerMarker");
            pMarkObj.transform.SetParent(markersContainer.transform, false);
            RectTransform pMarkRect = pMarkObj.AddComponent<RectTransform>();
            pMarkRect.anchorMin = new Vector2(0.5f, 0.5f);
            pMarkRect.anchorMax = new Vector2(0.5f, 0.5f);
            pMarkRect.sizeDelta = new Vector2(22f, 22f);
            Image pMarkImg = pMarkObj.AddComponent<Image>();
            pMarkImg.sprite = EnsureArrowSprite("MinimapPlayerArrow", Color.white);
            pMarkImg.color = new Color(0.96f, 0.20f, 0.20f, 1f);
            pMarkImg.raycastTarget = false;

            Sprite dotSprite = EnsureCircleSprite("MapMarkerDot", Color.white);
            GameObject wpMarkObj = new GameObject("MapWaypointMarker");
            wpMarkObj.transform.SetParent(markersContainer.transform, false);
            RectTransform wpMarkRect = wpMarkObj.AddComponent<RectTransform>();
            wpMarkRect.anchorMin = new Vector2(0.5f, 0.5f);
            wpMarkRect.anchorMax = new Vector2(0.5f, 0.5f);
            wpMarkRect.sizeDelta = new Vector2(22f, 22f);
            Image wpMarkImg = wpMarkObj.AddComponent<Image>();
            wpMarkImg.sprite = dotSprite;
            wpMarkImg.color = new Color(0.10f, 0.90f, 0.96f, 1f);
            wpMarkImg.raycastTarget = false;
            AddOutline(wpMarkObj, new Color(0.06f, 0.08f, 0.12f, 1f), new Vector2(1.5f, -1.5f));
            wpMarkObj.SetActive(false);

            GameObject topBar = CreateSolidBox(modal.transform, "MapTopBar", Vector2.zero, new Vector2(640f, 56f), new Color(0.88f, 0.86f, 0.80f, 0.96f));
            RectTransform topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0.5f, 1f);
            topRect.anchorMax = new Vector2(0.5f, 1f);
            topRect.pivot = new Vector2(0.5f, 1f);
            topRect.anchoredPosition = new Vector2(0f, -18f);
            AddOutline(topBar, new Color(0.45f, 0.38f, 0.28f, 1f), new Vector2(1.5f, -1.5f));
            AddShadow(topBar);

            TextMeshProUGUI titleTxt = CreateText(topBar.transform, "MapTitle", "MAPA NG LUGAR", 24, new Vector2(-175f, 0f), new Vector2(250f, 36f), FontStyles.Bold, new Color(0.45f, 0.24f, 0.02f, 1f));
            titleTxt.alignment = TextAlignmentOptions.Left;

            Button zoomInBtn = CreateButton(topBar.transform, "ZoomInBtn", "+", new Vector2(46f, 0f), new Vector2(42f, 38f), new Color(0.20f, 0.44f, 0.72f, 1f));
            Button zoomOutBtn = CreateButton(topBar.transform, "ZoomOutBtn", "-", new Vector2(94f, 0f), new Vector2(42f, 38f), new Color(0.20f, 0.44f, 0.72f, 1f));
            Button resetBtn = CreateButton(topBar.transform, "ResetZoomBtn", "I-RESET", new Vector2(180f, 0f), new Vector2(114f, 38f), new Color(0.44f, 0.36f, 0.18f, 1f));
            resetBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 14;
            Button closeBtn = CreateButton(topBar.transform, "CloseMapBtn", "X", new Vector2(272f, 0f), new Vector2(44f, 38f), new Color(0.62f, 0.22f, 0.24f, 1f));

            GameObject bottomBar = CreateSolidBox(modal.transform, "MapBottomBar", Vector2.zero, new Vector2(820f, 76f), new Color(0.88f, 0.86f, 0.80f, 0.96f));
            RectTransform botRect = bottomBar.GetComponent<RectTransform>();
            botRect.anchorMin = new Vector2(0.5f, 0f);
            botRect.anchorMax = new Vector2(0.5f, 0f);
            botRect.pivot = new Vector2(0.5f, 0f);
            botRect.anchoredPosition = new Vector2(0f, 18f);
            AddOutline(bottomBar, new Color(0.45f, 0.38f, 0.28f, 1f), new Vector2(1.5f, -1.5f));
            AddShadow(bottomBar);

            TextMeshProUGUI infoTxt = CreateText(bottomBar.transform, "MapInfoText", "Pindutin kahit saan sa mapa upang magtakda ng gabay (Navigation).", 16, new Vector2(-106f, 15f), new Vector2(570f, 24f), FontStyles.Bold, new Color(0.08f, 0.10f, 0.14f, 1f));
            infoTxt.alignment = TextAlignmentOptions.Left;
            CreateText(bottomBar.transform, "MapLegend", "Palaso: Ikaw  •  Berde/Ginto: Gagamba  •  Asul: Tao  •  Kahel: Tindahan  •  Scroll: Zoom", 13, new Vector2(-106f, -15f), new Vector2(570f, 22f), FontStyles.Normal, new Color(0.24f, 0.28f, 0.36f, 1f)).alignment = TextAlignmentOptions.Left;

            Button clearWpBtn = CreateButton(bottomBar.transform, "ClearWaypointBtn", "BURAHIN ANG GABAY", new Vector2(292f, 0f), new Vector2(204f, 44f), new Color(0.52f, 0.34f, 0.14f, 1f));
            clearWpBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 13;

            modal.SetActive(false);

            InteractiveMapController mapCtrl = canvasObj.GetComponent<InteractiveMapController>();
            if (mapCtrl == null) mapCtrl = canvasObj.AddComponent<InteractiveMapController>();
            SerializedObject mapSo = new SerializedObject(mapCtrl);
            mapSo.FindProperty("playerTransform").objectReferenceValue = playerTransform;
            mapSo.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            mapSo.FindProperty("playerController").objectReferenceValue = playerController;
            mapSo.FindProperty("playerCamera").objectReferenceValue = playerCamera;
            mapSo.FindProperty("fullMapCamera").objectReferenceValue = mapCam;
            mapSo.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            mapSo.FindProperty("boundsMin").vector3Value = mapBounds.min;
            mapSo.FindProperty("boundsMax").vector3Value = mapBounds.max;
            mapSo.FindProperty("mapModal").objectReferenceValue = modal;
            mapSo.FindProperty("topBarRect").objectReferenceValue = topRect;
            mapSo.FindProperty("bottomBarRect").objectReferenceValue = botRect;
            mapSo.FindProperty("markersContainer").objectReferenceValue = markersRect;
            mapSo.FindProperty("playerMarkerRect").objectReferenceValue = pMarkRect;
            mapSo.FindProperty("waypointMarkerRect").objectReferenceValue = wpMarkRect;
            mapSo.FindProperty("mapInfoText").objectReferenceValue = infoTxt;
            mapSo.FindProperty("zoomInButton").objectReferenceValue = zoomInBtn;
            mapSo.FindProperty("zoomOutButton").objectReferenceValue = zoomOutBtn;
            mapSo.FindProperty("resetZoomButton").objectReferenceValue = resetBtn;
            mapSo.FindProperty("clearWaypointButton").objectReferenceValue = clearWpBtn;
            mapSo.FindProperty("closeButton").objectReferenceValue = closeBtn;
            mapSo.FindProperty("dotSprite").objectReferenceValue = dotSprite;
            mapSo.ApplyModifiedProperties();

            Transform minimapTr = canvasObj.transform.Find("GameplayHud/MinimapFrame");
            Button mmBtn = minimapTr != null ? minimapTr.GetComponent<Button>() : null;
            if (mmBtn != null)
            {
                UnityEditor.Events.UnityEventTools.AddPersistentListener(mmBtn.onClick, mapCtrl.OpenMap);
            }
        }

        private static Sprite EnsureCircleSprite(string name, Color col)
        {
            const string folder = "Assets/_Project/Sprites/Icons";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{name}.png";
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            float r = size * 0.48f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - size * 0.5f) * (x - size * 0.5f) + (y - size * 0.5f) * (y - size * 0.5f));
                    float a = Mathf.Clamp01(r + 0.5f - d);
                    px[y * size + x] = new Color(col.r, col.g, col.b, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            System.IO.File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Sprite EnsureArrowSprite(string name, Color col)
        {
            const string folder = "Assets/_Project/Sprites/Icons";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{name}.png";
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float t = (float)y / (size - 1);
                float halfW = (1f - t) * 20f;
                for (int x = 0; x < size; x++)
                {
                    bool inside = y >= 10 && y <= 56 && Mathf.Abs(x - 31.5f) <= halfW;
                    px[y * size + x] = inside ? col : Color.clear;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            System.IO.File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Image CreateIcon(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Sprite sprite = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private static Sprite EnsureIconSprite(string iconName, HudIconFactory.PixelPainter painter)
        {
            const string folder = "Assets/_Project/Sprites/Icons";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{iconName}.png";

            Texture2D tex = HudIconFactory.BuildIconTexture(painter, 64);
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static GameObject EnsureStickPrefab()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(StickPrefabPath);
            if (existing != null && existing.transform.Find("SmoothSilkNetV2") != null)
            {
                return existing;
            }

            System.IO.Directory.CreateDirectory("Assets/_Project/Materials");
            System.IO.Directory.CreateDirectory("Assets/_Project/Prefabs");
            System.IO.Directory.CreateDirectory("Assets/_Project/Meshes");

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");

            const string netShaderPath = "Assets/_Project/Shaders/CatchNetSilk.shader";
            Shader netSilkShader = Shader.Find("Project/URP/CatchNetSilk");
            if (netSilkShader == null && System.IO.File.Exists(netShaderPath))
            {
                AssetDatabase.ImportAsset(netShaderPath, ImportAssetOptions.Default);
                netSilkShader = Shader.Find("Project/URP/CatchNetSilk");
            }
            if (netSilkShader == null) netSilkShader = Shader.Find("Sprites/Default");

            Material bambooMat = CreateOrUpdateUrpMaterial(StickMatPath, urpLit, null, new Color(0.60f, 0.42f, 0.20f, 1f), false);
            bambooMat.SetFloat("_Smoothness", 0.48f);
            Material collarMat = CreateOrUpdateUrpMaterial("Assets/_Project/Materials/NetCollar_Mat.mat", urpLit, null, new Color(0.88f, 0.70f, 0.24f, 1f), false);
            collarMat.SetFloat("_Metallic", 0.78f);
            collarMat.SetFloat("_Smoothness", 0.82f);
            Material hoopMat = CreateOrUpdateUrpMaterial("Assets/_Project/Materials/NetHoop_Mat.mat", urpLit, null, new Color(0.84f, 0.89f, 0.95f, 1f), false);
            hoopMat.SetFloat("_Metallic", 0.72f);
            hoopMat.SetFloat("_Smoothness", 0.82f);

            const string netMeshMatPath = "Assets/_Project/Materials/NetSilk_Mat.mat";
            Material netMeshMat = AssetDatabase.LoadAssetAtPath<Material>(netMeshMatPath);
            if (netMeshMat == null)
            {
                netMeshMat = new Material(netSilkShader);
                AssetDatabase.CreateAsset(netMeshMat, netMeshMatPath);
            }
            else if (netMeshMat.shader != netSilkShader)
            {
                netMeshMat.shader = netSilkShader;
            }
            netMeshMat.color = new Color(0.93f, 0.97f, 1.0f, 0.88f);
            if (netMeshMat.HasProperty("_BaseColor")) netMeshMat.SetColor("_BaseColor", new Color(0.93f, 0.97f, 1.0f, 0.88f));
            if (netMeshMat.HasProperty("_RimColor")) netMeshMat.SetColor("_RimColor", new Color(0.42f, 0.94f, 0.78f, 1f));
            if (netMeshMat.HasProperty("_GlowStrength")) netMeshMat.SetFloat("_GlowStrength", 0.28f);
            if (netMeshMat.HasProperty("_MeshDensity")) netMeshMat.SetFloat("_MeshDensity", 18f);
            EditorUtility.SetDirty(netMeshMat);

            Mesh handleMesh = SaveOrUpdateNetMeshAsset("Assets/_Project/Meshes/CatchNet_Handle.asset", BuildSmoothBambooHandleMesh());
            Mesh hoopMesh = SaveOrUpdateNetMeshAsset("Assets/_Project/Meshes/CatchNet_Hoop.asset", BuildSmoothTorusHoopMesh(0.155f, 0.0085f, 32, 12));
            Mesh bagMesh = SaveOrUpdateNetMeshAsset("Assets/_Project/Meshes/CatchNet_Bag.asset", BuildSmoothSilkBagMesh(0.151f, 0.28f, 32, 14));

            GameObject root = new GameObject("LambatPanghuli");
            GameObject marker = new GameObject("SmoothSilkNetV2");
            marker.transform.SetParent(root.transform, false);

            GameObject handle = new GameObject("NetHandle");
            handle.transform.SetParent(root.transform, false);
            handle.AddComponent<MeshFilter>().sharedMesh = handleMesh;
            handle.AddComponent<MeshRenderer>().sharedMaterial = bambooMat;

            GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            collar.name = "NetCollar";
            Object.DestroyImmediate(collar.GetComponent<Collider>());
            collar.transform.SetParent(root.transform, false);
            collar.transform.localPosition = new Vector3(0f, 0.555f, 0.006f);
            collar.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            collar.transform.localScale = new Vector3(0.036f, 0.022f, 0.036f);
            collar.GetComponent<MeshRenderer>().sharedMaterial = collarMat;

            GameObject hoopPivot = new GameObject("NetHoop");
            hoopPivot.transform.SetParent(root.transform, false);
            hoopPivot.transform.localPosition = new Vector3(0f, 0.705f, 0.032f);
            hoopPivot.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);
            hoopPivot.AddComponent<MeshFilter>().sharedMesh = hoopMesh;
            hoopPivot.AddComponent<MeshRenderer>().sharedMaterial = hoopMat;

            GameObject bagObj = new GameObject("NetBag");
            bagObj.transform.SetParent(hoopPivot.transform, false);
            bagObj.AddComponent<MeshFilter>().sharedMesh = bagMesh;
            bagObj.AddComponent<MeshRenderer>().sharedMaterial = netMeshMat;

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, StickPrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            return saved;
        }

        private static Mesh SaveOrUpdateNetMeshAsset(string path, Mesh generated)
        {
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                existing.SetVertices(generated.vertices);
                existing.SetNormals(generated.normals);
                existing.SetUVs(0, generated.uv);
                existing.SetTriangles(generated.triangles, 0);
                existing.RecalculateBounds();
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(generated);
                return existing;
            }
            AssetDatabase.CreateAsset(generated, path);
            return generated;
        }

        private static Mesh BuildSmoothBambooHandleMesh()
        {
            const int radial = 16;
            const int rings = 18;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int r = 0; r <= rings; r++)
            {
                float t = r / (float)rings;
                float y = t * 0.56f;
                float zForward = t * t * 0.008f;

                // Subtle ergonomic swell at base grip & graceful taper + bamboo node ridges
                float baseR = Mathf.Lerp(0.017f, 0.013f, t);
                if (t < 0.22f) baseR += Mathf.Sin((t / 0.22f) * Mathf.PI) * 0.0045f;
                float nodeA = Mathf.Exp(-Mathf.Pow((t - 0.36f) / 0.025f, 2f)) * 0.0028f;
                float nodeB = Mathf.Exp(-Mathf.Pow((t - 0.68f) / 0.025f, 2f)) * 0.0024f;
                float rad = baseR + nodeA + nodeB;

                for (int s = 0; s <= radial; s++)
                {
                    float a = (s / (float)radial) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rad, y, zForward + Mathf.Sin(a) * rad));
                    uvs.Add(new Vector2(s / (float)radial, t));
                }
            }

            int stride = radial + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < radial; s++)
                {
                    int i0 = r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i2); tris.Add(i1);
                    tris.Add(i1); tris.Add(i2); tris.Add(i3);
                }
            }

            Mesh m = new Mesh { name = "CatchNet_Handle" };
            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildSmoothTorusHoopMesh(float majorR, float minorR, int majorSegs, int minorSegs)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int i = 0; i <= majorSegs; i++)
            {
                float u = i / (float)majorSegs;
                float theta = u * Mathf.PI * 2f;
                Vector3 center = new Vector3(Mathf.Sin(theta) * majorR, -Mathf.Cos(theta) * majorR, 0f);
                Vector3 radialOut = new Vector3(Mathf.Sin(theta), -Mathf.Cos(theta), 0f);
                Vector3 sideZ = Vector3.forward;

                for (int j = 0; j <= minorSegs; j++)
                {
                    float v = j / (float)minorSegs;
                    float phi = v * Mathf.PI * 2f;
                    Vector3 offset = radialOut * (Mathf.Cos(phi) * minorR) + sideZ * (Mathf.Sin(phi) * minorR);
                    verts.Add(center + offset);
                    uvs.Add(new Vector2(u, v));
                }
            }

            int stride = minorSegs + 1;
            for (int i = 0; i < majorSegs; i++)
            {
                for (int j = 0; j < minorSegs; j++)
                {
                    int a = i * stride + j;
                    int b = (i + 1) * stride + j;
                    int c = (i + 1) * stride + (j + 1);
                    int d = i * stride + (j + 1);
                    tris.Add(a); tris.Add(b); tris.Add(d);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            }

            Mesh m = new Mesh { name = "CatchNet_Hoop" };
            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh BuildSmoothSilkBagMesh(float rimRadius, float depth, int radialSegs, int depthRings)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int d = 0; d <= depthRings; d++)
            {
                float v = d / (float)depthRings;
                // Smooth tapered pocket curving gently backward & down to a rounded silk tip
                float profileRadius = rimRadius * Mathf.Pow(Mathf.Cos(v * Mathf.PI * 0.485f), 0.78f);
                if (d == depthRings) profileRadius = 0.008f;
                float z = -depth * Mathf.Sin(v * Mathf.PI * 0.5f);
                float sagY = -0.042f * (v * v);

                for (int r = 0; r <= radialSegs; r++)
                {
                    float u = r / (float)radialSegs;
                    float a = u * Mathf.PI * 2f;
                    float x = Mathf.Sin(a) * profileRadius;
                    float y = -Mathf.Cos(a) * profileRadius + sagY;
                    verts.Add(new Vector3(x, y, z));
                    uvs.Add(new Vector2(u, v));
                }
            }

            int stride = radialSegs + 1;
            for (int d = 0; d < depthRings; d++)
            {
                for (int r = 0; r < radialSegs; r++)
                {
                    int i0 = d * stride + r;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i1); tris.Add(i2);
                    tris.Add(i1); tris.Add(i3); tris.Add(i2);
                }
            }

            Mesh m = new Mesh { name = "CatchNet_Bag" };
            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static TMP_InputField CreateInputField(Transform parent, string name, string placeholder, string defaultText, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.76f, 0.73f, 0.66f, 1f);

            GameObject textArea = new GameObject("Text Area");
            textArea.transform.SetParent(go.transform, false);
            RectTransform areaRect = textArea.AddComponent<RectTransform>();
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(12f, 4f);
            areaRect.offsetMax = new Vector2(-12f, -4f);
            textArea.AddComponent<RectMask2D>();

            TextMeshProUGUI placeholderTmp = CreateText(textArea.transform, "Placeholder", placeholder, 18, Vector2.zero, size, FontStyles.Italic, new Color(0.32f, 0.34f, 0.38f, 0.8f));
            placeholderTmp.alignment = TextAlignmentOptions.Left;
            RectTransform phRect = placeholderTmp.rectTransform;
            phRect.anchorMin = Vector2.zero;
            phRect.anchorMax = Vector2.one;
            phRect.offsetMin = Vector2.zero;
            phRect.offsetMax = Vector2.zero;

            TextMeshProUGUI textTmp = CreateText(textArea.transform, "Text", defaultText, 18, Vector2.zero, size, FontStyles.Bold, new Color(0.08f, 0.10f, 0.14f, 1f));
            textTmp.alignment = TextAlignmentOptions.Left;
            RectTransform tRect = textTmp.rectTransform;
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;

            TMP_InputField input = go.AddComponent<TMP_InputField>();
            input.textViewport = areaRect;
            input.textComponent = textTmp;
            input.placeholder = placeholderTmp;
            input.text = defaultText;
            input.characterLimit = 20;
            return input;
        }

        private static void AssignObjectArray<T>(SerializedProperty prop, T[] items) where T : Object
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static (RenderTexture, Transform, Camera) CreateCharacterPreview(Transform stageRoot, GameObject prefab, int index)
        {
            GameObject slot = new GameObject($"PreviewSlot_{index}");
            slot.transform.SetParent(stageRoot, false);
            slot.transform.localPosition = new Vector3(index * 6f, 0f, 0f);

            GameObject model = PrefabUtility.InstantiatePrefab(prefab, slot.transform) as GameObject;
            if (model != null)
            {
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.AddComponent<CharacterPreviewPoser>();
            }

            GameObject camObj = new GameObject($"PreviewCamera_{index}");
            camObj.transform.SetParent(slot.transform, false);
            camObj.transform.localPosition = new Vector3(0f, 0.82f, 2.28f);
            camObj.transform.LookAt(slot.transform.position + new Vector3(0f, 0.74f, 0f));

            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.18f, 0.21f, 0.27f, 1f);
            cam.fieldOfView = 38f;

            RenderTexture rt = new RenderTexture(320, 400, 16, RenderTextureFormat.ARGB32);
            rt.name = $"CharPreviewRT_{index}";
            cam.targetTexture = rt;

            return (rt, model != null ? model.transform : null, cam);
        }

        private static (Button, RawImage, Outline) CreateCharacterCard(
            Transform parent,
            string name,
            string label,
            string roleTag,
            string description,
            Color badgeColor,
            RenderTexture previewTexture,
            Vector2 anchoredPos)
        {
            GameObject cardObj = new GameObject(name);
            cardObj.transform.SetParent(parent, false);
            RectTransform cardRect = cardObj.AddComponent<RectTransform>();
            cardRect.anchoredPosition = anchoredPos;
            cardRect.sizeDelta = new Vector2(238f, 372f);

            Image cardBg = cardObj.AddComponent<Image>();
            cardBg.color = new Color(0.08f, 0.11f, 0.17f, 0.96f);

            Outline outline = AddOutline(cardObj, new Color(0.28f, 0.36f, 0.48f, 0.78f), new Vector2(1.8f, -1.8f));
            AddShadow(cardObj);

            Button btn = cardObj.AddComponent<Button>();
            btn.targetGraphic = cardBg;

            CreateSolidBox(cardObj.transform, "TopAccentBar", new Vector2(0f, 183f), new Vector2(238f, 6f), badgeColor);

            GameObject previewFrame = CreateSolidBox(cardObj.transform, "PreviewFrame", new Vector2(0f, 52f), new Vector2(212f, 232f), new Color(0.05f, 0.07f, 0.11f, 1f));
            AddOutline(previewFrame, new Color(badgeColor.r, badgeColor.g, badgeColor.b, 0.45f), new Vector2(1f, -1f));

            GameObject glowObj = new GameObject("AuraGlow");
            glowObj.transform.SetParent(cardObj.transform, false);
            RectTransform glowRect = glowObj.AddComponent<RectTransform>();
            glowRect.anchoredPosition = new Vector2(0f, 52f);
            glowRect.sizeDelta = new Vector2(204f, 204f);
            Image glowImg = glowObj.AddComponent<Image>();
            glowImg.sprite = HudIconFactory.GetGlowRingSprite();
            glowImg.color = new Color(badgeColor.r, badgeColor.g, badgeColor.b, 0.28f);
            glowImg.raycastTarget = false;

            GameObject rawImgObj = new GameObject("PreviewImage");
            rawImgObj.transform.SetParent(previewFrame.transform, false);
            RectTransform rawRect = rawImgObj.AddComponent<RectTransform>();
            rawRect.anchorMin = Vector2.zero;
            rawRect.anchorMax = Vector2.one;
            rawRect.offsetMin = new Vector2(4f, 4f);
            rawRect.offsetMax = new Vector2(-4f, -4f);

            RawImage rawImg = rawImgObj.AddComponent<RawImage>();
            rawImg.texture = previewTexture;

            CreateText(cardObj.transform, "CardLabel", label, 22, new Vector2(0f, -84f), new Vector2(216f, 30f), FontStyles.Bold, Color.white);
            GameObject rolePill = CreateSolidBox(cardObj.transform, "GenderPill", new Vector2(0f, -112f), new Vector2(138f, 22f), new Color(badgeColor.r, badgeColor.g, badgeColor.b, 0.92f));
            CreateText(rolePill.transform, "CardGender", roleTag, 12.5f, Vector2.zero, new Vector2(130f, 18f), FontStyles.Bold, Color.white);
            CreateText(cardObj.transform, "CardDesc", description, 13f, new Vector2(0f, -150f), new Vector2(214f, 42f), FontStyles.Normal, new Color(0.76f, 0.84f, 0.95f, 1f));
            return (btn, rawImg, outline);
        }

        private static void PrepareSmoothKidMaterials(
            out List<Material> boyBodyMats,
            out List<Material> girlBodyMats,
            out List<Material> kidHairMats,
            out Material baseSkinMat)
        {
            boyBodyMats = new List<Material>();
            girlBodyMats = new List<Material>();
            kidHairMats = new List<Material>();

            const string folder = "Assets/_Project/Materials/NPCs";
            const string texFolder = "Assets/_Project/Textures/ModernKids";
            System.IO.Directory.CreateDirectory(folder);
            System.IO.Directory.CreateDirectory(texFolder);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");

            Material srcMerc = AssetDatabase.LoadAssetAtPath<Material>("Assets/Standout7/LOWPO_Mercenary/Materials/M_Lowpo.mat");
            Texture mercTex = null;
            if (srcMerc != null)
            {
                mercTex = srcMerc.GetTexture("_BaseMap");
                if (mercTex == null) mercTex = srcMerc.GetTexture("_MainTex");
            }
            baseSkinMat = CreateOrUpdateUrpMaterial($"{folder}/SmoothKidSkin.mat", urpLit, mercTex, Color.white, false);

            Color[] boyShirts =
            {
                new Color(0.18f, 0.48f, 0.92f),
                new Color(0.16f, 0.70f, 0.48f),
                new Color(0.94f, 0.34f, 0.24f),
                new Color(0.96f, 0.74f, 0.18f),
                new Color(0.18f, 0.72f, 0.84f),
                new Color(0.38f, 0.42f, 0.90f)
            };
            Color[] boyPants =
            {
                new Color(0.14f, 0.22f, 0.36f),
                new Color(0.18f, 0.20f, 0.24f),
                new Color(0.16f, 0.25f, 0.42f),
                new Color(0.24f, 0.24f, 0.28f),
                new Color(0.15f, 0.23f, 0.38f),
                new Color(0.20f, 0.22f, 0.26f)
            };
            for (int i = 0; i < boyShirts.Length; i++)
            {
                Texture2D modTex = BuildModernStreetTexture($"{texFolder}/ModernKidBoy_{i}.png", boyShirts[i], boyPants[i]);
                boyBodyMats.Add(CreateOrUpdateUrpMaterial($"{folder}/ModernKidBoy_{i}.mat", urpLit, modTex != null ? modTex : mercTex, Color.white, false));
            }

            Color[] girlShirts =
            {
                new Color(0.98f, 0.46f, 0.70f),
                new Color(0.68f, 0.44f, 0.94f),
                new Color(0.28f, 0.76f, 0.96f),
                new Color(0.98f, 0.54f, 0.42f),
                new Color(0.26f, 0.82f, 0.64f),
                new Color(0.96f, 0.72f, 0.86f)
            };
            Color[] girlPants =
            {
                new Color(0.20f, 0.30f, 0.48f),
                new Color(0.18f, 0.24f, 0.40f),
                new Color(0.24f, 0.26f, 0.34f),
                new Color(0.22f, 0.32f, 0.50f),
                new Color(0.20f, 0.26f, 0.38f),
                new Color(0.22f, 0.28f, 0.44f)
            };
            for (int i = 0; i < girlShirts.Length; i++)
            {
                Texture2D modTex = BuildModernStreetTexture($"{texFolder}/ModernKidGirl_{i}.png", girlShirts[i], girlPants[i]);
                girlBodyMats.Add(CreateOrUpdateUrpMaterial($"{folder}/ModernKidGirl_{i}.mat", urpLit, modTex != null ? modTex : mercTex, Color.white, false));
            }

            Color[] hairTints =
            {
                new Color(0.16f, 0.12f, 0.10f),
                new Color(0.30f, 0.19f, 0.11f),
                new Color(0.46f, 0.30f, 0.15f),
                new Color(0.20f, 0.20f, 0.24f),
                new Color(0.40f, 0.16f, 0.12f),
                new Color(0.14f, 0.14f, 0.18f)
            };
            for (int i = 0; i < hairTints.Length; i++)
            {
                kidHairMats.Add(CreateOrUpdateUrpMaterial($"{folder}/SmoothKidHair_{i}.mat", urpLit, null, hairTints[i], false));
            }

            AssetDatabase.SaveAssets();
        }

        private static Texture2D BuildModernStreetTexture(string assetPath, Color shirtColor, Color denimColor)
        {
            if (System.IO.File.Exists(assetPath))
            {
                Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (existing != null) return existing;
            }

            const string srcPath = "Assets/Standout7/LOWPO_Mercenary/Texture/T_Lowpo.png";
            if (!System.IO.File.Exists(srcPath)) return null;

            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            byte[] raw = System.IO.File.ReadAllBytes(srcPath);
            if (!tex.LoadImage(raw))
            {
                Object.DestroyImmediate(tex);
                return null;
            }

            Color[] px = tex.GetPixels();
            for (int i = 0; i < px.Length; i++)
            {
                Color c = px[i];
                // Preserve natural warm skin & crisp monochrome white/black swatches
                bool isSkin = c.r > 0.68f && c.g > 0.44f && c.g < 0.85f && c.b > 0.26f && c.b < 0.72f && (c.r - c.b) > 0.12f;
                float lum = (c.r + c.g + c.b) / 3f;
                float maxC = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                float minC = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                float sat = maxC - minC;

                if (isSkin)
                {
                    px[i] = c;
                }
                else if (sat < 0.10f)
                {
                    // Clean modern neutral whites/charcoals
                    px[i] = lum > 0.7f ? new Color(0.96f, 0.97f, 0.99f, 1f) : Color.Lerp(denimColor * 0.75f, new Color(0.16f, 0.18f, 0.22f, 1f), 0.5f);
                }
                else if (lum < 0.36f)
                {
                    // Replace dark medieval browns & leathers with crisp modern denim / joggers
                    float shade = Mathf.Lerp(0.72f, 1.15f, lum / 0.36f);
                    px[i] = new Color(Mathf.Clamp01(denimColor.r * shade), Mathf.Clamp01(denimColor.g * shade), Mathf.Clamp01(denimColor.b * shade), 1f);
                }
                else
                {
                    // Replace mid/bright medieval cloth swatches with clean modern street outfit tones
                    Color tinted = Color.Lerp(shirtColor, c, 0.26f);
                    px[i] = new Color(Mathf.Clamp01(tinted.r), Mathf.Clamp01(tinted.g), Mathf.Clamp01(tinted.b), 1f);
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.Default);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                imp.filterMode = FilterMode.Point;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Material CreateKidAccessoryMaterial(string path, Shader urpLit, Color col)
        {
            return CreateOrUpdateUrpMaterial(path, urpLit, null, col, false);
        }

        private static (GameObject carlo, GameObject mika, GameObject toto, GameObject lira) EnsurePlayableKidPrefabs(
            GameObject swordsmanPrefab,
            GameObject archerPrefab,
            List<Material> boyBodyMats,
            List<Material> girlBodyMats,
            List<Material> hairMats,
            Material baseSkinMat)
        {
            const string folder = "Assets/_Project/Prefabs/Characters";
            System.IO.Directory.CreateDirectory(folder);

            GameObject BuildOne(string prefabName, GameObject basePrefab, bool isGirl, bool useHoodie, int variantIdx)
            {
                string assetPath = $"{folder}/{prefabName}.prefab";
                GameObject temp = Object.Instantiate(basePrefab != null ? basePrefab : swordsmanPrefab);
                temp.name = prefabName;
                temp.transform.position = Vector3.zero;
                temp.transform.rotation = Quaternion.identity;

                ApplySmoothKidStyle(temp, isGirl, useHoodie, variantIdx, boyBodyMats, girlBodyMats, hairMats, baseSkinMat, true);

                SkinnedMeshRenderer[] smrs = temp.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                for (int i = 0; i < smrs.Length; i++)
                {
                    if (smrs[i] != null && smrs[i].gameObject.name == "Body")
                    {
                        smrs[i].updateWhenOffscreen = true;
                    }
                }

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, assetPath);
                Object.DestroyImmediate(temp);
                return saved;
            }

            GameObject carlo = BuildOne("Kid_Carlo", swordsmanPrefab, false, false, 0);
            GameObject mika = BuildOne("Kid_Mika", swordsmanPrefab, true, false, 0);
            GameObject toto = BuildOne("Kid_Toto", swordsmanPrefab, false, false, 2);
            GameObject lira = BuildOne("Kid_Lira", swordsmanPrefab, true, false, 1);
            AssetDatabase.SaveAssets();
            return (carlo, mika, toto, lira);
        }

        private static void ApplySmoothKidStyle(
            GameObject charObj,
            bool isGirl,
            bool useHoodie,
            int variantIdx,
            List<Material> boyBodyMats,
            List<Material> girlBodyMats,
            List<Material> hairMats,
            Material baseSkinMat,
            bool destroyStrippedMeshes)
        {
            float baseScale = isGirl
                ? (0.69f + (variantIdx % 4) * 0.018f)
                : (0.72f + (variantIdx % 4) * 0.018f);
            charObj.transform.localScale = isGirl
                ? new Vector3(baseScale * 0.90f, baseScale, baseScale * 0.92f)
                : Vector3.one * baseScale;

            if (isGirl)
            {
                Transform oldMarker = charObj.transform.Find("GirlStyleV2");
                if (oldMarker == null)
                {
                    GameObject girlMarker = new GameObject("GirlStyleV2");
                    girlMarker.transform.SetParent(charObj.transform, false);
                }
            }

            Animator anim = charObj.GetComponentInChildren<Animator>();
            Transform headBone = anim != null ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
            Transform hipsBone = anim != null ? anim.GetBoneTransform(HumanBodyBones.Hips) : null;
            Transform spineBone = null;
            if (anim != null)
            {
                spineBone = anim.GetBoneTransform(HumanBodyBones.Chest);
                if (spineBone == null) spineBone = anim.GetBoneTransform(HumanBodyBones.Spine);
            }
            Transform leftFoot = anim != null ? anim.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
            Transform rightFoot = anim != null ? anim.GetBoneTransform(HumanBodyBones.RightFoot) : null;

            if (headBone != null)
            {
                headBone.localScale = Vector3.one * (isGirl ? 1.12f : 1.14f);
            }

            List<Material> outfitPool = isGirl ? girlBodyMats : boyBodyMats;
            Material outfitMat = outfitPool.Count > 0 ? outfitPool[variantIdx % outfitPool.Count] : baseSkinMat;
            Material hairMat = hairMats.Count > 0 ? hairMats[variantIdx % hairMats.Count] : null;

            Renderer[] renderers = charObj.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null) continue;
                string n = r.gameObject.name;

                bool isMedievalAccessory = n.IndexOf("Shoulder Guard", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Strap", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Beard", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Cap", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Hood", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Scarf", System.StringComparison.OrdinalIgnoreCase) >= 0;

                if (isMedievalAccessory)
                {
                    if (destroyStrippedMeshes) Object.DestroyImmediate(r.gameObject);
                    else r.gameObject.SetActive(false);
                    continue;
                }

                if (n == "Body")
                {
                    r.gameObject.SetActive(true);
                    if (outfitMat != null) r.sharedMaterial = outfitMat;
                }
                else if (n == "Head")
                {
                    r.gameObject.SetActive(true);
                    if (baseSkinMat != null) r.sharedMaterial = baseSkinMat;
                }
                else if (n == "Hair" || n == "Eyebrow")
                {
                    if (isGirl)
                    {
                        // Strip blocky male hair & thick male eyebrows on girls so sculpted feminine hair/brows render cleanly
                        if (destroyStrippedMeshes) Object.DestroyImmediate(r.gameObject);
                        else r.gameObject.SetActive(false);
                    }
                    else
                    {
                        r.gameObject.SetActive(true);
                        if (hairMat != null) r.sharedMaterial = hairMat;
                    }
                }
            }

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");
            if (isGirl)
            {
                AttachSmoothGirlAccessories(charObj, headBone, hipsBone, variantIdx, baseScale, false, hairMat, urpLit);
            }
            else if (variantIdx % 2 == 0)
            {
                AttachSmoothBoyCap(charObj, headBone, variantIdx, urpLit);
            }

            AttachModernStreetExtras(charObj, isGirl, variantIdx, baseScale, headBone, spineBone, leftFoot, rightFoot, urpLit);
        }

        private static void AttachModernStreetExtras(
            GameObject charObj,
            bool isGirl,
            int variantIdx,
            float baseScale,
            Transform headBone,
            Transform spineBone,
            Transform leftFoot,
            Transform rightFoot,
            Shader urpLit)
        {
            Color[] accentColors =
            {
                new Color(0.16f, 0.52f, 0.94f),
                new Color(0.94f, 0.28f, 0.34f),
                new Color(0.18f, 0.78f, 0.54f),
                new Color(0.96f, 0.70f, 0.16f),
                new Color(0.68f, 0.38f, 0.94f),
                new Color(0.18f, 0.78f, 0.88f)
            };
            int cIdx = variantIdx % accentColors.Length;
            Material shoeUpperMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/ModernShoe_{cIdx}.mat", urpLit, accentColors[cIdx]);
            Material shoeSoleMat = CreateKidAccessoryMaterial("Assets/_Project/Materials/NPCs/ModernSole.mat", urpLit, new Color(0.95f, 0.96f, 0.98f));
            Material bagMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/ModernBag_{cIdx}.mat", urpLit, Color.Lerp(accentColors[cIdx], new Color(0.14f, 0.16f, 0.22f), 0.32f));
            Material shadeMat = CreateKidAccessoryMaterial("Assets/_Project/Materials/NPCs/ModernShades.mat", urpLit, new Color(0.08f, 0.09f, 0.12f));
            Material phoneMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/ModernHeadphone_{cIdx}.mat", urpLit, accentColors[(cIdx + 2) % accentColors.Length]);

            // Crisp white-soled modern sneakers on feet
            Transform[] feet = { leftFoot, rightFoot };
            for (int f = 0; f < feet.Length; f++)
            {
                Transform foot = feet[f];
                if (foot == null) continue;
                Transform oldShoe = foot.Find("ModernSneaker");
                if (oldShoe != null) Object.DestroyImmediate(oldShoe.gameObject);

                GameObject shoeRoot = new GameObject("ModernSneaker");
                shoeRoot.transform.SetParent(foot, false);
                shoeRoot.transform.position = foot.position;
                shoeRoot.transform.rotation = charObj.transform.rotation;
                float normScale = baseScale / Mathf.Max(0.001f, foot.lossyScale.y);
                shoeRoot.transform.localScale = Vector3.one * normScale;

                CreateAccessoryPart(PrimitiveType.Cube, "Sole", shoeRoot.transform,
                    new Vector3(0f, -0.045f, 0.035f), new Vector3(0.11f, 0.035f, 0.24f), Quaternion.identity, shoeSoleMat);
                CreateAccessoryPart(PrimitiveType.Cube, "Upper", shoeRoot.transform,
                    new Vector3(0f, -0.015f, 0.03f), new Vector3(0.10f, 0.055f, 0.21f), Quaternion.identity, shoeUpperMat);
            }

            // Stylish school / street backpack on back (skip on girls so flowing hair & pleated skirt silhouette stay clean)
            if (spineBone != null && !isGirl && variantIdx % 3 != 2)
            {
                Transform oldBag = spineBone.Find("ModernBackpack");
                if (oldBag != null) Object.DestroyImmediate(oldBag.gameObject);

                GameObject bagRoot = new GameObject("ModernBackpack");
                bagRoot.transform.SetParent(spineBone, false);
                bagRoot.transform.position = spineBone.position;
                bagRoot.transform.rotation = charObj.transform.rotation;
                float normScale = baseScale / Mathf.Max(0.001f, spineBone.lossyScale.y);
                bagRoot.transform.localScale = Vector3.one * normScale;

                CreateAccessoryPart(PrimitiveType.Cube, "PackBody", bagRoot.transform,
                    new Vector3(0f, 0.04f, -0.17f), new Vector3(0.24f, 0.30f, 0.13f), Quaternion.identity, bagMat);
                CreateAccessoryPart(PrimitiveType.Cube, "PackPocket", bagRoot.transform,
                    new Vector3(0f, -0.02f, -0.23f), new Vector3(0.18f, 0.14f, 0.05f), Quaternion.identity, shoeUpperMat);
                CreateAccessoryPart(PrimitiveType.Cube, "PackZip", bagRoot.transform,
                    new Vector3(0f, 0.055f, -0.245f), new Vector3(0.16f, 0.018f, 0.02f), Quaternion.identity, shoeSoleMat);
            }

            // Modern Headphones or Sunglasses (without colliding with boys' cap)
            Transform headAcc = BuildAlignedHeadAccessoryRoot(charObj, headBone, "ModernHeadGear");
            if (headAcc != null)
            {
                bool addShades = (variantIdx % 3 == 1);
                bool addHeadphones = (!isGirl && variantIdx % 2 == 1) || (isGirl && variantIdx % 4 == 3);

                if (addShades)
                {
                    CreateAccessoryPart(PrimitiveType.Cube, "ShadesFrame", headAcc,
                        new Vector3(0f, 0.02f, 0.44f), new Vector3(0.56f, 0.045f, 0.06f), Quaternion.identity, shadeMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "LensL", headAcc,
                        new Vector3(-0.15f, -0.01f, 0.45f), new Vector3(0.20f, 0.12f, 0.04f), Quaternion.identity, shadeMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "LensR", headAcc,
                        new Vector3(0.15f, -0.01f, 0.45f), new Vector3(0.20f, 0.12f, 0.04f), Quaternion.identity, shadeMat);
                }
                if (addHeadphones)
                {
                    CreateAccessoryPart(PrimitiveType.Cylinder, "PhoneBand", headAcc,
                        new Vector3(0f, 0.38f, 0f), new Vector3(0.86f, 0.04f, 0.12f), Quaternion.identity, shadeMat);
                    CreateAccessoryPart(PrimitiveType.Cylinder, "EarCupL", headAcc,
                        new Vector3(-0.44f, 0.02f, 0f), new Vector3(0.14f, 0.08f, 0.22f), Quaternion.Euler(0f, 0f, 90f), phoneMat);
                    CreateAccessoryPart(PrimitiveType.Cylinder, "EarCupR", headAcc,
                        new Vector3(0.44f, 0.02f, 0f), new Vector3(0.14f, 0.08f, 0.22f), Quaternion.Euler(0f, 0f, 90f), phoneMat);
                }
            }
        }

        private static GameObject CreateAccessoryPart(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Quaternion localRot, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = localScale;
            if (mat != null) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static Transform BuildAlignedHeadAccessoryRoot(GameObject charObj, Transform headBone, string rootName)
        {
            if (headBone == null) return null;
            Transform old = headBone.Find(rootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Renderer headRend = null;
            Renderer[] allRends = charObj.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < allRends.Length; i++)
            {
                if (allRends[i] != null && allRends[i].gameObject.name == "Head")
                {
                    headRend = allRends[i];
                    break;
                }
            }

            Vector3 worldCenter;
            float worldHeadHeight;
            if (headRend != null && headRend.bounds.size.y > 0.05f)
            {
                Bounds hb = headRend.bounds;
                worldCenter = hb.center;
                worldHeadHeight = Mathf.Clamp(hb.size.y, 0.24f, 0.65f);
            }
            else
            {
                float rootScaleY = Mathf.Max(0.25f, charObj.transform.lossyScale.y);
                worldCenter = headBone.position + charObj.transform.up * (0.14f * rootScaleY);
                worldHeadHeight = 0.28f * rootScaleY;
            }

            GameObject root = new GameObject(rootName);
            root.transform.position = worldCenter;
            root.transform.rotation = charObj.transform.rotation;
            float normScale = worldHeadHeight / Mathf.Max(0.001f, headBone.lossyScale.y);
            root.transform.SetParent(headBone, true);
            root.transform.localScale = Vector3.one * normScale;
            return root.transform;
        }

        private static GameObject CreateCustomMeshAccessory(string name, Transform parent, Mesh mesh, Vector3 localPos, Vector3 localScale, Quaternion localRot, Material mat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = localScale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            if (mat != null) mr.sharedMaterial = mat;
            return go;
        }

        private static void AttachSmoothGirlAccessories(
            GameObject charObj,
            Transform headBone,
            Transform hipsBone,
            int variantIdx,
            float baseScale,
            bool useHoodie,
            Material hairMat,
            Shader urpLit)
        {
            Color[] ribbonPalette =
            {
                new Color(0.98f, 0.34f, 0.62f),
                new Color(0.96f, 0.66f, 0.20f),
                new Color(0.72f, 0.42f, 0.96f),
                new Color(0.28f, 0.78f, 0.96f)
            };
            Color[] skirtPalette =
            {
                new Color(0.94f, 0.34f, 0.58f),
                new Color(0.88f, 0.48f, 0.20f),
                new Color(0.68f, 0.40f, 0.88f),
                new Color(0.22f, 0.72f, 0.58f)
            };
            int accIdx = variantIdx % ribbonPalette.Length;
            Material ribbonMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/KidRibbon_{accIdx}.mat", urpLit, ribbonPalette[accIdx]);
            Material skirtMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/KidSkirt_{accIdx}.mat", urpLit, skirtPalette[accIdx]);
            Material trimMat = CreateKidAccessoryMaterial("Assets/_Project/Materials/NPCs/KidSkirtTrim.mat", urpLit, new Color(0.96f, 0.97f, 1.0f));
            Material blushMat = CreateKidAccessoryMaterial("Assets/_Project/Materials/NPCs/GirlBlush.mat", urpLit, new Color(0.96f, 0.50f, 0.58f));
            Material lashMat = CreateKidAccessoryMaterial("Assets/_Project/Materials/NPCs/GirlLash.mat", urpLit, new Color(0.10f, 0.08f, 0.10f));

            Mesh hairDomeMesh = EnsureGirlHairDomeMesh();
            Mesh longBackMesh = EnsureGirlLongBackHairMesh();
            Mesh pigtailMesh = EnsureGirlPigtailMesh();
            Mesh skirtMesh = EnsureGirlSkirtMesh();

            Transform headAcc = BuildAlignedHeadAccessoryRoot(charObj, headBone, "KidHeadAccessories");
            if (headAcc != null)
            {
                // Sculpted hair cap + forehead bangs + side cheek locks
                CreateCustomMeshAccessory("GirlHairDome", headAcc, hairDomeMesh, Vector3.zero, Vector3.one, Quaternion.identity, hairMat);

                // Soft sweeping bangs across forehead (avoiding eyes)
                CreateAccessoryPart(PrimitiveType.Sphere, "BangCenter", headAcc,
                    new Vector3(0.02f, 0.34f, 0.40f), new Vector3(0.46f, 0.22f, 0.24f), Quaternion.Euler(14f, 0f, -10f), hairMat);
                CreateAccessoryPart(PrimitiveType.Sphere, "BangSideL", headAcc,
                    new Vector3(-0.28f, 0.28f, 0.36f), new Vector3(0.32f, 0.24f, 0.24f), Quaternion.Euler(10f, 0f, 16f), hairMat);
                CreateAccessoryPart(PrimitiveType.Sphere, "BangSideR", headAcc,
                    new Vector3(0.28f, 0.28f, 0.36f), new Vector3(0.32f, 0.24f, 0.24f), Quaternion.Euler(10f, 0f, -16f), hairMat);

                // Face-framing side locks beside cheeks
                for (int side = -1; side <= 1; side += 2)
                {
                    CreateAccessoryPart(PrimitiveType.Capsule, $"SideLock_{side}", headAcc,
                        new Vector3(side * 0.44f, -0.06f, 0.16f), new Vector3(0.14f, 0.30f, 0.18f), Quaternion.Euler(6f, 0f, -side * 8f), hairMat);
                }

                // Delicate feminine arched eyebrows, eyelash flicks & soft rosy cheeks
                for (int side = -1; side <= 1; side += 2)
                {
                    CreateAccessoryPart(PrimitiveType.Cube, $"ThinBrow_{side}", headAcc,
                        new Vector3(side * 0.16f, 0.16f, 0.46f), new Vector3(0.13f, 0.024f, 0.04f), Quaternion.Euler(0f, side * -8f, side * -9f), hairMat);
                    CreateAccessoryPart(PrimitiveType.Cube, $"EyelashWing_{side}", headAcc,
                        new Vector3(side * 0.24f, 0.06f, 0.465f), new Vector3(0.065f, 0.020f, 0.03f), Quaternion.Euler(0f, side * -12f, side * 22f), lashMat);
                    CreateAccessoryPart(PrimitiveType.Sphere, $"CheekBlush_{side}", headAcc,
                        new Vector3(side * 0.23f, -0.11f, 0.435f), new Vector3(0.11f, 0.065f, 0.05f), Quaternion.identity, blushMat);
                }

                int hairStyle = variantIdx % 3;
                if (hairStyle == 0)
                {
                    // Cute Twin Pigtails + Bright Ribbon Bows (Mika & girl NPCs)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        CreateCustomMeshAccessory($"Pigtail_{side}", headAcc, pigtailMesh,
                            new Vector3(side * 0.50f, 0.24f, -0.08f), Vector3.one * 0.92f, Quaternion.Euler(10f, 0f, -side * 24f), hairMat);
                        CreateAccessoryPart(PrimitiveType.Cube, $"BowWingA_{side}", headAcc,
                            new Vector3(side * 0.48f, 0.30f, -0.06f), new Vector3(0.18f, 0.09f, 0.07f), Quaternion.Euler(10f, side * 15f, -side * 26f), ribbonMat);
                        CreateAccessoryPart(PrimitiveType.Sphere, $"BowKnot_{side}", headAcc,
                            new Vector3(side * 0.47f, 0.29f, -0.05f), new Vector3(0.11f, 0.11f, 0.11f), Quaternion.identity, trimMat);
                    }
                }
                else if (hairStyle == 1)
                {
                    // Sleek Long Flowing Back Hair + Cute Headband Bow (Lira & girl NPCs)
                    CreateCustomMeshAccessory("LongBackHair", headAcc, longBackMesh,
                        new Vector3(0f, 0.22f, -0.10f), Vector3.one, Quaternion.identity, hairMat);
                    CreateAccessoryPart(PrimitiveType.Cylinder, "Headband", headAcc,
                        new Vector3(0f, 0.35f, 0.04f), new Vector3(0.96f, 0.042f, 0.96f), Quaternion.Euler(14f, 0f, 0f), ribbonMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "SideBowL", headAcc,
                        new Vector3(0.36f, 0.45f, 0.10f), new Vector3(0.18f, 0.095f, 0.07f), Quaternion.Euler(8f, 0f, -26f), ribbonMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "SideBowR", headAcc,
                        new Vector3(0.46f, 0.41f, 0.08f), new Vector3(0.16f, 0.09f, 0.07f), Quaternion.Euler(8f, 0f, -52f), ribbonMat);
                    CreateAccessoryPart(PrimitiveType.Sphere, "SideBowKnot", headAcc,
                        new Vector3(0.40f, 0.43f, 0.11f), new Vector3(0.10f, 0.10f, 0.10f), Quaternion.identity, trimMat);
                }
                else
                {
                    // High Sweeping Ponytail + Butterfly Bow
                    CreateCustomMeshAccessory("HighPonytail", headAcc, pigtailMesh,
                        new Vector3(0f, 0.28f, -0.48f), Vector3.one * 1.05f, Quaternion.Euler(-20f, 0f, 0f), hairMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "PonytailBowL", headAcc,
                        new Vector3(-0.10f, 0.32f, -0.46f), new Vector3(0.18f, 0.10f, 0.07f), Quaternion.Euler(0f, 0f, 20f), ribbonMat);
                    CreateAccessoryPart(PrimitiveType.Cube, "PonytailBowR", headAcc,
                        new Vector3(0.10f, 0.32f, -0.46f), new Vector3(0.18f, 0.10f, 0.07f), Quaternion.Euler(0f, 0f, -20f), ribbonMat);
                    CreateAccessoryPart(PrimitiveType.Sphere, "PonytailBowKnot", headAcc,
                        new Vector3(0f, 0.32f, -0.47f), new Vector3(0.11f, 0.11f, 0.11f), Quaternion.identity, trimMat);
                }
            }

            if (hipsBone != null)
            {
                Transform oldHip = hipsBone.Find("KidHipAccessories");
                if (oldHip != null) Object.DestroyImmediate(oldHip.gameObject);

                GameObject hipRoot = new GameObject("KidHipAccessories");
                hipRoot.transform.position = hipsBone.position;
                hipRoot.transform.rotation = charObj.transform.rotation;
                float normScale = baseScale / Mathf.Max(0.001f, hipsBone.lossyScale.y);
                hipRoot.transform.SetParent(hipsBone, true);
                hipRoot.transform.localScale = Vector3.one * normScale;

                CreateCustomMeshAccessory("KidSkirt", hipRoot.transform, skirtMesh,
                    new Vector3(0f, 0.02f, 0f), Vector3.one, Quaternion.identity, skirtMat);
                CreateAccessoryPart(PrimitiveType.Cylinder, "SkirtWaistBand", hipRoot.transform,
                    new Vector3(0f, 0.045f, 0f), new Vector3(0.305f, 0.022f, 0.285f), Quaternion.identity, trimMat);
            }
        }

        private static Mesh EnsureGirlSkirtMesh()
        {
            const string meshPath = "Assets/_Project/Meshes/Girl_PleatedSkirt.asset";
            const int rings = 6;
            const int segs = 28;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = segs + 1;

            for (int r = 0; r < rings; r++)
            {
                float v = r / (float)(rings - 1);
                float y = Mathf.Lerp(0.045f, -0.245f, v);
                float baseRx = Mathf.Lerp(0.148f, 0.265f, Mathf.Pow(v, 0.85f));
                float baseRz = Mathf.Lerp(0.138f, 0.252f, Mathf.Pow(v, 0.85f));
                float pleatAmp = 0.016f * v;

                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    float pleat = Mathf.Sin(a * 10f) * pleatAmp;
                    verts.Add(new Vector3(Mathf.Cos(a) * (baseRx + pleat), y, Mathf.Sin(a) * (baseRz + pleat)));
                }
            }

            // Outer skirt surface (normals outward)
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

            // Inner lining so looking slightly under hem never shows backface culling
            int innerOffset = verts.Count;
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s <= segs; s++)
                {
                    Vector3 ov = verts[r * stride + s];
                    verts.Add(new Vector3(ov.x * 0.94f, ov.y, ov.z * 0.94f));
                }
            }
            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int i0 = innerOffset + r * stride + s;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i2); tris.Add(i1);
                    tris.Add(i1); tris.Add(i2); tris.Add(i3);
                }
            }

            Mesh m = new Mesh { name = "Girl_PleatedSkirt" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return SaveOrUpdateNetMeshAsset(meshPath, m);
        }

        private static Mesh EnsureGirlHairDomeMesh()
        {
            const string meshPath = "Assets/_Project/Meshes/Girl_HairDome.asset";
            const int stacks = 8;
            const int slices = 22;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = slices + 1;

            for (int st = 0; st <= stacks; st++)
            {
                float v = st / (float)stacks; // 0 = crown top, 1 = lower nape
                float phi = v * Mathf.PI * 0.68f;
                float sinPhi = Mathf.Sin(phi);
                float cosPhi = Mathf.Cos(phi);

                for (int sl = 0; sl <= slices; sl++)
                {
                    float u = sl / (float)slices;
                    float theta = u * Mathf.PI * 2f;
                    float cx = Mathf.Sin(theta);
                    float cz = Mathf.Cos(theta);

                    float rx = 0.56f;
                    float ry = 0.54f;
                    float rz = 0.56f;

                    float x = cx * sinPhi * rx;
                    float y = cosPhi * ry + 0.04f;
                    float z = cz * sinPhi * rz - 0.03f;

                    // Lift front face opening slightly so eyes & nose are uncovered
                    if (cz > 0.25f && phi > 0.72f)
                    {
                        y = Mathf.Max(y, 0.20f + (cz - 0.25f) * 0.18f);
                    }

                    verts.Add(new Vector3(x, y, z));
                }
            }

            for (int st = 0; st < stacks; st++)
            {
                for (int sl = 0; sl < slices; sl++)
                {
                    int i0 = st * stride + sl;
                    int i1 = i0 + 1;
                    int i2 = i0 + stride;
                    int i3 = i2 + 1;
                    tris.Add(i0); tris.Add(i2); tris.Add(i1);
                    tris.Add(i1); tris.Add(i2); tris.Add(i3);
                }
            }

            Mesh m = new Mesh { name = "Girl_HairDome" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return SaveOrUpdateNetMeshAsset(meshPath, m);
        }

        private static Mesh EnsureGirlLongBackHairMesh()
        {
            const string meshPath = "Assets/_Project/Meshes/Girl_LongBackHair.asset";
            const int rings = 8;
            const int segs = 12;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = segs + 1;

            for (int r = 0; r < rings; r++)
            {
                float v = r / (float)(rings - 1);
                float y = Mathf.Lerp(0.16f, -0.88f, v);
                float halfW = Mathf.Lerp(0.48f, 0.58f, Mathf.Sin(v * Mathf.PI * 0.65f));
                float thick = Mathf.Lerp(0.16f, 0.05f, v);
                float backZ = -0.34f - Mathf.Sin(v * Mathf.PI) * 0.14f - v * 0.06f;

                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    float x = Mathf.Cos(a) * halfW;
                    float z = backZ + Mathf.Sin(a) * thick;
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

            int tipCenter = verts.Count;
            verts.Add(new Vector3(0f, -0.92f, -0.44f));
            int lastRing = (rings - 1) * stride;
            for (int s = 0; s < segs; s++)
            {
                tris.Add(tipCenter);
                tris.Add(lastRing + s + 1);
                tris.Add(lastRing + s);
            }

            Mesh m = new Mesh { name = "Girl_LongBackHair" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return SaveOrUpdateNetMeshAsset(meshPath, m);
        }

        private static Mesh EnsureGirlPigtailMesh()
        {
            const string meshPath = "Assets/_Project/Meshes/Girl_Pigtail.asset";
            const int rings = 9;
            const int segs = 12;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            int stride = segs + 1;

            for (int r = 0; r < rings; r++)
            {
                float v = r / (float)(rings - 1);
                float y = -v * 0.84f;
                float zOff = -Mathf.Sin(v * Mathf.PI) * 0.14f - v * 0.06f;
                float rad = Mathf.Lerp(0.11f, 0.19f, Mathf.Sin(Mathf.Min(1f, v * 1.45f) * Mathf.PI * 0.5f)) * (1f - v * 0.62f);
                rad = Mathf.Max(0.025f, rad);

                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rad, y, zOff + Mathf.Sin(a) * rad));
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

            int tipCenter = verts.Count;
            verts.Add(new Vector3(0f, -0.88f, -0.08f));
            int lastRing = (rings - 1) * stride;
            for (int s = 0; s < segs; s++)
            {
                tris.Add(tipCenter);
                tris.Add(lastRing + s + 1);
                tris.Add(lastRing + s);
            }

            Mesh m = new Mesh { name = "Girl_Pigtail" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return SaveOrUpdateNetMeshAsset(meshPath, m);
        }

        private static void AttachSmoothBoyCap(GameObject charObj, Transform headBone, int variantIdx, Shader urpLit)
        {
            Color[] capPalette =
            {
                new Color(0.16f, 0.42f, 0.84f),
                new Color(0.84f, 0.22f, 0.22f),
                new Color(0.16f, 0.62f, 0.36f),
                new Color(0.92f, 0.56f, 0.14f)
            };
            int capIdx = (variantIdx / 2) % capPalette.Length;
            Material capMat = CreateKidAccessoryMaterial($"Assets/_Project/Materials/NPCs/KidCap_{capIdx}.mat", urpLit, capPalette[capIdx]);

            Transform headAcc = BuildAlignedHeadAccessoryRoot(charObj, headBone, "KidHeadAccessories");
            if (headAcc == null) return;

            CreateAccessoryPart(PrimitiveType.Sphere, "KidCapCrown", headAcc,
                new Vector3(0f, 0.40f, -0.02f), new Vector3(0.88f, 0.42f, 0.90f), Quaternion.identity, capMat);
            CreateAccessoryPart(PrimitiveType.Cube, "KidCapVisor", headAcc,
                new Vector3(0f, 0.28f, 0.48f), new Vector3(0.70f, 0.05f, 0.36f), Quaternion.Euler(8f, 0f, 0f), capMat);
        }

        private static Material CreateOrUpdateUrpMaterial(string path, Shader urpLit, Texture tex, Color baseColor, bool transparent)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != urpLit)
            {
                mat.shader = urpLit;
            }

            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.mainTexture = tex;
            }
            mat.SetColor("_BaseColor", baseColor);
            mat.color = baseColor;
            mat.SetFloat("_Smoothness", 0.22f);
            mat.SetFloat("_Metallic", 0f);

            if (transparent)
            {
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_AlphaClip", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }
            else
            {
                mat.SetOverrideTag("RenderType", "Opaque");
                mat.SetFloat("_Surface", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject CreateSolidBox(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static Outline AddOutline(GameObject go, Color color, Vector2 distance)
        {
            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
            return outline;
        }

        private static void AddShadow(GameObject go)
        {
            Shadow shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(0f, -6f);
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image img = panel.AddComponent<Image>();
            img.color = color;
            return panel;
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string text,
            float fontSize,
            Vector2 anchoredPos,
            Vector2 size,
            FontStyles style = FontStyles.Normal,
            Color? color = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color ?? Color.white;
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            AddShadow(go);

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = colors;

            TextMeshProUGUI tmp = CreateText(go.transform, "Label", label, 20, Vector2.zero, size, FontStyles.Bold, Color.white);
            RectTransform labelRect = tmp.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            return btn;
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            Undo.RecordObject(root, "Set ViewModel Layer");
            root.layer = layer;
            foreach (Transform child in root.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }

        private static void ConfigureViewModelRenderers(GameObject root)
        {
            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer smr in renderers)
            {
                if (smr == null) continue;
                Undo.RecordObject(smr, "Configure ViewModel Renderer");
                smr.updateWhenOffscreen = true;
                if (smr.gameObject.name != "Body")
                {
                    smr.enabled = false;
                }
            }

            MeshRenderer[] meshRenderers = root.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer mr in meshRenderers)
            {
                if (mr == null) continue;
                bool isRealisticHand = false;
                for (Transform cur = mr.transform; cur != null; cur = cur.parent)
                {
                    if (cur.name == "RealisticHandsRoot") { isRealisticHand = true; break; }
                }
                if (isRealisticHand) continue;
                Undo.RecordObject(mr, "Hide ViewModel Accessories");
                mr.enabled = false;
            }
        }

        private static void AssignPlayerControllerReferences(PlayerController controller, Transform cameraRig, FirstPersonViewModel viewModel)
        {
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            so.FindProperty("viewModel").objectReferenceValue = viewModel;
            so.ApplyModifiedProperties();
        }

        private static GameObject FindOrCreateChild(Transform parent, string childName)
        {
            Transform found = parent.Find(childName);
            if (found != null)
            {
                Undo.RecordObject(found, "Update " + childName);
                return found.gameObject;
            }

            GameObject child = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(child, "Create " + childName);
            child.transform.SetParent(parent, false);
            return child;
        }

        private static void SetupWorldEnvironment(Bounds mapBounds, int skyPropsLayer)
        {
            GameObject oldEnv = GameObject.Find("WorldEnvironment");
            if (oldEnv != null) Undo.DestroyObjectImmediate(oldEnv);

            GameObject envRoot = new GameObject("WorldEnvironment");
            Undo.RegisterCreatedObjectUndo(envRoot, "Create WorldEnvironment");

            GameObject marker = new GameObject("EnvAtmosphereV1");
            marker.transform.SetParent(envRoot.transform, false);

            System.IO.Directory.CreateDirectory("Assets/_Project/Materials");
            System.IO.Directory.CreateDirectory("Assets/_Project/Meshes");

            const string skyShaderPath = "Assets/_Project/Shaders/LowPolyDayNightSky.shader";
            Shader skyShader = Shader.Find("Project/URP/LowPolyDayNightSky");
            if (skyShader == null && System.IO.File.Exists(skyShaderPath))
            {
                AssetDatabase.ImportAsset(skyShaderPath, ImportAssetOptions.Default);
                skyShader = Shader.Find("Project/URP/LowPolyDayNightSky");
            }
            skyShader = skyShader ?? Shader.Find("Skybox/Procedural");
            const string skyMatPath = "Assets/_Project/Materials/Env_DayNightSky.mat";
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyMatPath);
            if (skyMat == null)
            {
                skyMat = new Material(skyShader);
                AssetDatabase.CreateAsset(skyMat, skyMatPath);
            }
            else if (skyShader != null && skyMat.shader != skyShader)
            {
                skyMat.shader = skyShader;
            }
            EditorUtility.SetDirty(skyMat);
            RenderSettings.skybox = skyMat;

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");
            Material cloudMat = EnsureEnvMaterial("Assets/_Project/Materials/Env_Cloud.mat", urpLit, new Color(0.98f, 0.99f, 1.0f, 1f), 0.05f);
            Material birdBodyMat = EnsureEnvMaterial("Assets/_Project/Materials/Env_BirdBody.mat", urpLit, new Color(0.24f, 0.22f, 0.20f, 1f), 0.15f);
            Material birdWingMat = EnsureEnvMaterial("Assets/_Project/Materials/Env_BirdWing.mat", urpLit, new Color(0.38f, 0.35f, 0.32f, 1f), 0.15f);
            Material birdBeakMat = EnsureEnvMaterial("Assets/_Project/Materials/Env_BirdBeak.mat", urpLit, new Color(0.96f, 0.68f, 0.14f, 1f), 0.25f);

            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader == null) unlitShader = Shader.Find("Sprites/Default");
            Material lightningMat = EnsureEnvMaterial("Assets/_Project/Materials/Env_Lightning.mat", unlitShader, new Color(0.84f, 0.95f, 1.0f, 1f), 0f);
            AssetDatabase.SaveAssets();

            Vector3 center = mapBounds.size.sqrMagnitude > 1f ? mapBounds.center : Vector3.zero;
            float baseSkyY = mapBounds.size.sqrMagnitude > 1f ? mapBounds.max.y : 10f;
            float driftExtent = Mathf.Max(140f, Mathf.Max(mapBounds.extents.x, mapBounds.extents.z) + 55f);

            // Drifting Low-Poly Clouds
            Mesh cloudMesh = EnsureLowPolyCloudMesh();
            GameObject cloudsRoot = new GameObject("SkyClouds");
            cloudsRoot.transform.SetParent(envRoot.transform, false);
            if (skyPropsLayer >= 0) cloudsRoot.layer = skyPropsLayer;

            Random.State prevState = Random.state;
            Random.InitState(77123);

            const int cloudCount = 22;
            for (int i = 0; i < cloudCount; i++)
            {
                GameObject cloudGo = new GameObject($"LowPolyCloud_{i}");
                cloudGo.transform.SetParent(cloudsRoot.transform, false);
                if (skyPropsLayer >= 0) cloudGo.layer = skyPropsLayer;

                float x = center.x + Random.Range(-driftExtent * 0.9f, driftExtent * 0.9f);
                float z = center.z + Random.Range(-driftExtent * 0.9f, driftExtent * 0.9f);
                float y = baseSkyY + Random.Range(26f, 48f);
                cloudGo.transform.position = new Vector3(x, y, z);
                cloudGo.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                float sXZ = Random.Range(5.5f, 11.5f);
                float sY = Random.Range(2.4f, 4.2f);
                cloudGo.transform.localScale = new Vector3(sXZ, sY, sXZ * Random.Range(0.75f, 1.15f));

                MeshFilter mf = cloudGo.AddComponent<MeshFilter>();
                mf.sharedMesh = cloudMesh;
                MeshRenderer mr = cloudGo.AddComponent<MeshRenderer>();
                mr.sharedMaterial = cloudMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }

            // Animated Soaring Low-Poly Bird Flocks
            GameObject birdsRoot = new GameObject("SkyBirds");
            birdsRoot.transform.SetParent(envRoot.transform, false);
            if (skyPropsLayer >= 0) birdsRoot.layer = skyPropsLayer;

            Vector3[] flockCenters =
            {
                center + new Vector3(0f, 0f, 0f),
                center + new Vector3(38f, 0f, -26f),
                center + new Vector3(-36f, 0f, 30f)
            };

            const int totalBirds = 18;
            GameObject[] birdRoots = new GameObject[totalBirds];
            Transform[] birdLeftWings = new Transform[totalBirds];
            Transform[] birdRightWings = new Transform[totalBirds];
            Vector3[] birdOrbits = new Vector3[totalBirds];
            float[] birdRadX = new float[totalBirds];
            float[] birdRadZ = new float[totalBirds];
            float[] birdAlt = new float[totalBirds];
            float[] birdWave = new float[totalBirds];
            float[] birdSpeed = new float[totalBirds];
            float[] birdAng = new float[totalBirds];
            float[] birdFlapPhase = new float[totalBirds];
            float[] birdFlapSpeed = new float[totalBirds];

            for (int i = 0; i < totalBirds; i++)
            {
                int flockIdx = i / 6;
                int memberIdx = i % 6;
                Vector3 fc = flockCenters[flockIdx] + new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f));

                (GameObject bRoot, Transform lWing, Transform rWing) = CreateBirdVisual(
                    $"SkyBird_{i}",
                    birdsRoot.transform,
                    skyPropsLayer,
                    birdBodyMat,
                    birdWingMat,
                    birdBeakMat);

                birdRoots[i] = bRoot;
                birdLeftWings[i] = lWing;
                birdRightWings[i] = rWing;
                birdOrbits[i] = fc;
                birdRadX[i] = 28f + flockIdx * 9f + Random.Range(-4f, 5f);
                birdRadZ[i] = 24f + flockIdx * 7f + Random.Range(-4f, 5f);
                birdAlt[i] = baseSkyY + 12f + flockIdx * 4.5f + Random.Range(-1.5f, 2.5f);
                birdWave[i] = Random.Range(1.2f, 2.8f);
                float baseAngSpd = (flockIdx % 2 == 0 ? 1f : -1f) * (0.22f + flockIdx * 0.03f);
                birdSpeed[i] = baseAngSpd + Random.Range(-0.02f, 0.02f);
                birdAng[i] = (memberIdx * 0.34f) + flockIdx * 2.1f;
                birdFlapPhase[i] = Random.Range(0f, Mathf.PI * 2f);
                birdFlapSpeed[i] = Random.Range(9.5f, 13.0f);

                bRoot.transform.position = new Vector3(
                    fc.x + Mathf.Cos(birdAng[i]) * birdRadX[i],
                    birdAlt[i],
                    fc.z + Mathf.Sin(birdAng[i] * 2f) * (birdRadZ[i] * 0.55f));
            }

            Random.state = prevState;

            SkyBirdFlock flockComp = birdsRoot.AddComponent<SkyBirdFlock>();
            SerializedObject flockSo = new SerializedObject(flockComp);
            SerializedProperty birdsProp = flockSo.FindProperty("birds");
            birdsProp.arraySize = totalBirds;
            for (int i = 0; i < totalBirds; i++)
            {
                SerializedProperty elem = birdsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("root").objectReferenceValue = birdRoots[i].transform;
                elem.FindPropertyRelative("leftWing").objectReferenceValue = birdLeftWings[i];
                elem.FindPropertyRelative("rightWing").objectReferenceValue = birdRightWings[i];
                elem.FindPropertyRelative("orbitCenter").vector3Value = birdOrbits[i];
                elem.FindPropertyRelative("radiusX").floatValue = birdRadX[i];
                elem.FindPropertyRelative("radiusZ").floatValue = birdRadZ[i];
                elem.FindPropertyRelative("baseAltitude").floatValue = birdAlt[i];
                elem.FindPropertyRelative("verticalWave").floatValue = birdWave[i];
                elem.FindPropertyRelative("angularSpeed").floatValue = birdSpeed[i];
                elem.FindPropertyRelative("angle").floatValue = birdAng[i];
                elem.FindPropertyRelative("flapPhase").floatValue = birdFlapPhase[i];
                elem.FindPropertyRelative("flapSpeed").floatValue = birdFlapSpeed[i];
            }
            flockSo.ApplyModifiedProperties();

            // Distant Sky Lightning Bolt Renderer
            GameObject boltObj = new GameObject("LightningBolt");
            boltObj.transform.SetParent(envRoot.transform, false);
            if (skyPropsLayer >= 0) boltObj.layer = skyPropsLayer;
            LineRenderer lr = boltObj.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.startWidth = 0.78f;
            lr.endWidth = 0.22f;
            lr.sharedMaterial = lightningMat;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.enabled = false;

            // Find or create Directional Light
            Light dirLight = null;
            GameObject dirObj = GameObject.Find("Directional Light");
            if (dirObj != null) dirLight = dirObj.GetComponent<Light>();
            if (dirLight == null)
            {
                foreach (Light l in Object.FindObjectsByType<Light>())
                {
                    if (l != null && l.type == LightType.Directional)
                    {
                        dirLight = l;
                        break;
                    }
                }
            }
            if (dirLight == null)
            {
                GameObject lObj = new GameObject("Directional Light");
                Undo.RegisterCreatedObjectUndo(lObj, "Create Directional Light");
                dirLight = lObj.AddComponent<Light>();
                dirLight.type = LightType.Directional;
                dirLight.shadows = LightShadows.Soft;
            }

            EnvironmentAtmosphereController atmo = envRoot.AddComponent<EnvironmentAtmosphereController>();
            SerializedObject atmoSo = new SerializedObject(atmo);
            atmoSo.FindProperty("sunLight").objectReferenceValue = dirLight;
            atmoSo.FindProperty("skyboxMaterial").objectReferenceValue = skyMat;
            atmoSo.FindProperty("cloudMaterial").objectReferenceValue = cloudMat;
            atmoSo.FindProperty("cloudsRoot").objectReferenceValue = cloudsRoot.transform;
            atmoSo.FindProperty("birdFlock").objectReferenceValue = flockComp;
            atmoSo.FindProperty("lightningBolt").objectReferenceValue = lr;
            atmoSo.FindProperty("timeOfDayHours").floatValue = 8.25f;
            atmoSo.FindProperty("dayNumber").intValue = 1;
            atmoSo.FindProperty("minutesPerRealSecond").floatValue = 4.5f;
            atmoSo.FindProperty("driftBoundsCenter").vector3Value = new Vector3(center.x, 0f, center.z);
            atmoSo.FindProperty("driftExtent").floatValue = driftExtent;
            atmoSo.FindProperty("cloudDriftSpeed").floatValue = 2.4f;
            atmoSo.ApplyModifiedProperties();

            Debug.Log($"FirstPersonPlayerSetup: Created WorldEnvironment with skybox, {cloudCount} drifting clouds, {totalBirds} soaring birds, and Day/Night cycle (press [O] to cycle time).");
        }

        private static Material EnsureEnvMaterial(string path, Shader shader, Color color, float smoothness)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (shader != null && mat.shader != shader)
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            mat.color = color;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static (GameObject, Transform, Transform) CreateBirdVisual(
            string name,
            Transform parent,
            int layer,
            Material bodyMat,
            Material wingMat,
            Material beakMat)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            if (layer >= 0) root.layer = layer;
            root.transform.localScale = Vector3.one * 1.15f;

            CreateVisualCube("Body", root.transform, Vector3.zero, Vector3.zero, new Vector3(0.24f, 0.20f, 0.68f), bodyMat, layer);
            CreateVisualCube("Head", root.transform, new Vector3(0f, 0.06f, 0.36f), Vector3.zero, new Vector3(0.16f, 0.16f, 0.20f), bodyMat, layer);
            CreateVisualCube("Beak", root.transform, new Vector3(0f, 0.04f, 0.50f), Vector3.zero, new Vector3(0.07f, 0.05f, 0.16f), beakMat, layer);
            CreateVisualCube("Tail", root.transform, new Vector3(0f, 0.04f, -0.44f), new Vector3(12f, 0f, 0f), new Vector3(0.28f, 0.04f, 0.28f), wingMat, layer);

            GameObject leftPivot = new GameObject("LeftWingPivot");
            leftPivot.transform.SetParent(root.transform, false);
            if (layer >= 0) leftPivot.layer = layer;
            leftPivot.transform.localPosition = new Vector3(-0.10f, 0.05f, 0.06f);
            CreateVisualCube("LeftWingMesh", leftPivot.transform, new Vector3(-0.36f, 0f, -0.02f), new Vector3(0f, 8f, 0f), new Vector3(0.72f, 0.045f, 0.32f), wingMat, layer);

            GameObject rightPivot = new GameObject("RightWingPivot");
            rightPivot.transform.SetParent(root.transform, false);
            if (layer >= 0) rightPivot.layer = layer;
            rightPivot.transform.localPosition = new Vector3(0.10f, 0.05f, 0.06f);
            CreateVisualCube("RightWingMesh", rightPivot.transform, new Vector3(0.36f, 0f, -0.02f), new Vector3(0f, -8f, 0f), new Vector3(0.72f, 0.045f, 0.32f), wingMat, layer);

            return (root, leftPivot.transform, rightPivot.transform);
        }

        private static GameObject CreateVisualCube(string name, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat, int layer)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.transform.localScale = localScale;
            if (layer >= 0) go.layer = layer;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                if (mat != null) mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
            return go;
        }

        private static Mesh EnsureLowPolyCloudMesh()
        {
            const string meshPath = "Assets/_Project/Meshes/LowPolyCloud.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (existing != null) return existing;

            // Stylized multi-puff faceted low-poly cloud cluster
            float phi = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] baseVerts =
            {
                new Vector3(-1, phi, 0).normalized, new Vector3(1, phi, 0).normalized,
                new Vector3(-1, -phi, 0).normalized, new Vector3(1, -phi, 0).normalized,
                new Vector3(0, -1, phi).normalized, new Vector3(0, 1, phi).normalized,
                new Vector3(0, -1, -phi).normalized, new Vector3(0, 1, -phi).normalized,
                new Vector3(phi, 0, -1).normalized, new Vector3(phi, 0, 1).normalized,
                new Vector3(-phi, 0, -1).normalized, new Vector3(-phi, 0, 1).normalized
            };
            int[] baseTris =
            {
                0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
                1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
                4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
            };

            Vector3[] puffOffsets =
            {
                new Vector3(0f, 0.14f, 0f),
                new Vector3(-0.62f, -0.05f, 0.12f),
                new Vector3(0.64f, -0.04f, -0.10f),
                new Vector3(-0.26f, 0.04f, -0.45f),
                new Vector3(0.28f, 0.06f, 0.44f)
            };
            Vector3[] puffScales =
            {
                new Vector3(0.74f, 0.62f, 0.68f),
                new Vector3(0.56f, 0.45f, 0.52f),
                new Vector3(0.58f, 0.46f, 0.54f),
                new Vector3(0.48f, 0.40f, 0.46f),
                new Vector3(0.50f, 0.42f, 0.48f)
            };

            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int p = 0; p < puffOffsets.Length; p++)
            {
                Vector3 off = puffOffsets[p];
                Vector3 scl = puffScales[p];
                for (int t = 0; t < baseTris.Length; t += 3)
                {
                    int idx = verts.Count;
                    verts.Add(off + Vector3.Scale(baseVerts[baseTris[t]], scl));
                    verts.Add(off + Vector3.Scale(baseVerts[baseTris[t + 1]], scl));
                    verts.Add(off + Vector3.Scale(baseVerts[baseTris[t + 2]], scl));
                    tris.Add(idx);
                    tris.Add(idx + 1);
                    tris.Add(idx + 2);
                }
            }

            Mesh mesh = new Mesh { name = "LowPolyCloud" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, meshPath);
            return mesh;
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T comp = target.GetComponent<T>();
            if (comp == null)
            {
                comp = Undo.AddComponent<T>(target);
            }
            return comp;
        }
    }
}
