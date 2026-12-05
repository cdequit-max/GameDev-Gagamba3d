using Project.Environment;
using Project.Gagamba;
using Project.Inventory;
using Project.NPC;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project.EditorTools
{
    [InitializeOnLoad]
    public static class GagambaSetup
    {
        static GagambaSetup()
        {
            EditorApplication.delayCall += AutoSetupIfMissing;
        }

        private static void AutoSetupIfMissing()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;

            GameObject canvas = GameObject.Find("MainMenuCanvas");
            Transform catchModal = canvas != null ? canvas.transform.Find("CatchModal") : null;
            Transform bpPosporoBtn = canvas != null ? canvas.transform.Find("BackpackPanel/OpenPosporoButton") : null;
            Transform divider = canvas != null ? canvas.transform.Find("BackpackHudBar/PosporoHudDivider") : null;
            Transform posporoModal = canvas != null ? canvas.transform.Find("PosporoModal") : null;
            Transform pFighterCard = canvas != null ? canvas.transform.Find("DuelHudPanel/PlayerFighterCard") : null;
            Transform duelHudRef = canvas != null ? canvas.transform.Find("DuelHudPanel") : null;
            bool missingDuelHudV2 = duelHudRef == null || duelHudRef.Find("DuelHudV2") == null;
            NpcOverheadBubble anyBubble = Object.FindAnyObjectByType<NpcOverheadBubble>();
            SteadyHandCatchUI catchUi = canvas != null ? canvas.GetComponent<SteadyHandCatchUI>() : null;
            bool missingStickRef = catchUi != null && new SerializedObject(catchUi).FindProperty("backpackManager").objectReferenceValue == null;
            bool missingHabitatScan = GameObject.Find("WildSpiders/HabitatScanned") == null;
            bool missingResistanceBar = catchModal != null && catchModal.Find("ResistanceBar_Bg") == null && catchModal.Find("TameHeader/ResistanceBar_Bg") == null;
            Transform tameHdr = catchModal != null ? catchModal.Find("TameHeader") : null;
            bool oldTameHeader = tameHdr == null || tameHdr.GetComponent<RectTransform>().sizeDelta.x < 520f;
            Image catchBg = catchModal != null ? catchModal.GetComponent<Image>() : null;
            bool catchHasOpaqueBox = catchBg != null && catchBg.color.a > 0.05f;
            Transform indPanelCheck = canvas != null ? canvas.transform.Find("SpiderIndicatorPanel") : null;
            Image indBgCheck = indPanelCheck != null ? indPanelCheck.GetComponent<Image>() : null;
            bool oldIndicatorStyle = indPanelCheck == null
                || indPanelCheck.GetComponent<HorizontalLayoutGroup>() == null
                || (indBgCheck != null && indBgCheck.enabled && indBgCheck.color.a > 0.05f);
            Transform modalTitle = posporoModal != null ? posporoModal.Find("Title") : null;
            bool smallModalText = modalTitle == null || modalTitle.GetComponent<TextMeshProUGUI>().fontSize < 29f;
            bool missingCoolCards = posporoModal == null || posporoModal.Find("CoolCardsV3") == null;
            Transform barRef = canvas != null ? canvas.transform.Find("BackpackHudBar") : null;
            Transform lbKeyTr = barRef != null ? barRef.Find("LeaderboardKeyHint") : null;
            TextMeshProUGUI lbKeyTmp = lbKeyTr != null ? lbKeyTr.GetComponent<TextMeshProUGUI>() : null;
            bool barNeedsResize = barRef != null && (barRef.GetComponent<RectTransform>().sizeDelta.x > 240f || barRef.Find("Icon_Leaderboard") == null || lbKeyTmp == null || lbKeyTmp.text != "[R]");
            bool missingLeaderboard = canvas == null
                || canvas.transform.Find("LeaderboardModal") == null
                || canvas.GetComponent<LeaderboardManager>() == null;
            Transform toastCheck = canvas != null ? canvas.transform.Find("GagambaToastPanel") : null;
            Image toastBgCheck = toastCheck != null ? toastCheck.GetComponent<Image>() : null;
            bool missingToastPanel = toastCheck == null || toastBgCheck == null || toastBgCheck.color.r > 0.3f;
            int stageCount = 0;
            foreach (GameObject r in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (r != null && r.name == "TingtingDuelStage") stageCount++;
            }
            bool missingKings = GameObject.Find("WildSpiders/WildSpider_KidlatHari_16") == null;
            bool missingGroundFix = GameObject.Find("WildSpiders/GroundFixV2") == null;
            bool missingRealSpiders = GameObject.Find("WildSpiders/RealSpidersV1") == null;
            GameObject sysObj = GameObject.Find("GagambaSystem");
            bool missingRegistry = sysObj == null || sysObj.GetComponent<SpiderVisualRegistry>() == null;
            Transform scrollView = posporoModal != null ? posporoModal.Find("CardsScrollView") : null;
            Transform card0 = scrollView != null ? scrollView.Find("Viewport/Content/SpiderCard_0") : null;
            Transform duelBtnCheck = canvas != null ? canvas.transform.Find("DialoguePanel/DuelChallengeButton") : null;
            bool oldDuelBtn = duelBtnCheck == null || duelBtnCheck.GetComponent<RectTransform>().sizeDelta.x < 480f || duelBtnCheck.GetComponent<RectTransform>().anchoredPosition.y > -88f;
            bool missingCardIcon = scrollView == null || card0 == null || card0.Find("SpiderPortrait") == null || card0.Find("AuraGlow") == null || card0.Find("StatTile_HP") == null || card0.GetComponent<RectTransform>().anchorMin.y < 0.9f || oldDuelBtn;
            bool missingShop = canvas == null
                || GameObject.Find("GagambaShopStall") == null
                || canvas.transform.Find("GagambaShopModal") == null
                || canvas.transform.Find("ShopPromptPanel") == null
                || canvas.GetComponent<GagambaShopManager>() == null
                || (posporoModal != null && posporoModal.Find("HamogBtn") != null);
            bool needsRebuild = GameObject.Find("GagambaSystem") == null
                || canvas.GetComponent<PosporoManager>() == null
                || canvas.GetComponent<SteadyHandCatchUI>() == null
                || canvas.GetComponent<TingtingDuelManager>() == null
                || stageCount > 1
                || missingKings
                || missingGroundFix
                || missingRealSpiders
                || missingRegistry
                || missingCardIcon
                || missingShop
                || catchModal == null
                || bpPosporoBtn == null
                || divider == null
                || posporoModal == null
                || posporoModal.GetComponent<RectTransform>().sizeDelta.x > 920f
                || pFighterCard == null
                || pFighterCard.GetComponent<RectTransform>().anchorMin.y < 0.9f
                || pFighterCard.GetComponent<RectTransform>().sizeDelta.x < 380f
                || anyBubble == null
                || missingStickRef
                || missingHabitatScan
                || missingResistanceBar
                || catchHasOpaqueBox
                || oldTameHeader
                || oldIndicatorStyle
                || smallModalText
                || missingCoolCards
                || barNeedsResize
                || missingLeaderboard
                || missingToastPanel
                || missingDuelHudV2;

            if (GameObject.Find("Player") != null
                && canvas != null
                && GameObject.Find("NPCs") != null
                && needsRebuild)
            {
                SetupGagambaMode();
            }
        }

        [MenuItem("Tools/Gagamba/Remove Gagamba Mode")]
        public static void RemoveGagambaMode()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            DestroyIfExists("GagambaSystem");
            DestroyIfExists("WildSpiders");
            DestroyIfExists("TingtingDuelStage");
            DestroyIfExists("GagambaShopStall");

            GameObject canvas = GameObject.Find("MainMenuCanvas");
            if (canvas != null)
            {
                string[] uiNames =
                {
                    "PosporoHudBar", "PosporoModal", "GagambaShopModal", "LeaderboardModal", "ShopPromptPanel", "TamePromptPanel", "CatchModal",
                    "DuelHudPanel", "DuelResultModal", "GagambaToast", "GagambaToastPanel", "SpiderIndicatorPanel"
                };
                foreach (string uiName in uiNames)
                {
                    Transform t = canvas.transform.Find(uiName);
                    if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
                }

                Transform duelBtn = canvas.transform.Find("DialoguePanel/DuelChallengeButton");
                if (duelBtn != null) Undo.DestroyObjectImmediate(duelBtn.gameObject);

                Transform bpPosporoBtn = canvas.transform.Find("BackpackPanel/OpenPosporoButton");
                if (bpPosporoBtn != null) Undo.DestroyObjectImmediate(bpPosporoBtn.gameObject);

                Transform bar = canvas.transform.Find("BackpackHudBar");
                if (bar != null)
                {
                    string[] barExtras = { "PosporoHudDivider", "LeaderboardHudDivider", "Icon_PosporoSpider", "Icon_Leaderboard", "PosporoCountText", "PosporoDetailText", "BagKeyHint", "PosporoKeyHint", "LeaderboardKeyHint" };
                    foreach (string extra in barExtras)
                    {
                        Transform t = bar.Find(extra);
                        if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
                    }
                    Transform cTxt = bar.Find("HudCountText");
                    if (cTxt != null) cTxt.gameObject.SetActive(true);
                    Transform eTxt = bar.Find("HudEquippedText");
                    if (eTxt != null) eTxt.gameObject.SetActive(true);
                }

                ResizeBackpackHudBar(canvas, 360f);

                RemoveComponentIfExists<PosporoManager>(canvas);
                RemoveComponentIfExists<GagambaShopManager>(canvas);
                RemoveComponentIfExists<LeaderboardManager>(canvas);
                RemoveComponentIfExists<SteadyHandCatchUI>(canvas);
                RemoveComponentIfExists<TingtingDuelManager>(canvas);
            }

            NpcGagambaChallenger[] challengers = Object.FindObjectsByType<NpcGagambaChallenger>();
            foreach (NpcGagambaChallenger c in challengers)
            {
                if (c != null) Undo.DestroyObjectImmediate(c);
            }

            NpcOverheadBubble[] bubbles = Object.FindObjectsByType<NpcOverheadBubble>();
            foreach (NpcOverheadBubble b in bubbles)
            {
                if (b != null) Undo.DestroyObjectImmediate(b);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Gagamba Mode removed cleanly.");
        }

        [MenuItem("Tools/Gagamba/Setup Gagamba Mode")]
        public static void SetupGagambaMode()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("GagambaSetup: Exit Play Mode before running setup.");
                return;
            }
            GameObject player = GameObject.Find("Player");
            GameObject canvasObj = GameObject.Find("MainMenuCanvas");
            GameObject npcsRoot = GameObject.Find("NPCs");
            if (player == null || canvasObj == null || npcsRoot == null)
            {
                Debug.LogWarning("GagambaSetup: Run 'Tools/Setup First Person Player' first.");
                return;
            }

            RemoveGagambaMode();

            GameObject sysMarker = new GameObject("GagambaSystem");
            Undo.RegisterCreatedObjectUndo(sysMarker, "Create GagambaSystem");
            SetupSpiderVisualRegistry(sysMarker);

            PlayerController playerController = player.GetComponent<PlayerController>();
            Camera playerCamera = player.GetComponentInChildren<Camera>();
            GameplayHudController gameplayHud = canvasObj.GetComponent<GameplayHudController>();
            BackpackManager backpackManager = canvasObj.GetComponent<BackpackManager>();
            NpcInteractionManager npcMgr = canvasObj.GetComponent<NpcInteractionManager>();

            SaveIconAsset("Icon_Player", HudIconFactory.CreatePlayer);
            SaveIconAsset("Icon_Heart", HudIconFactory.CreateHeart);
            SaveIconAsset("Icon_Compass", HudIconFactory.CreateCompass);
            SaveIconAsset("Icon_Backpack", HudIconFactory.CreateBackpack);

            SpawnGagambaShopStall(player);
            SpawnWildSpiders(player);
            (GameObject stageRoot, Camera duelCam, Transform pAnchor, Transform rAnchor) = CreateDuelStage();

            PosporoManager posporoMgr = CreatePosporoUI(canvasObj, playerController, backpackManager);
            CreateShopUI(canvasObj, player.transform, playerController, posporoMgr, backpackManager);
            LeaderboardManager lbMgr = CreateLeaderboardUI(canvasObj, playerController, posporoMgr, backpackManager, gameplayHud);
            SetupIconOnlyHudBar(canvasObj, backpackManager, posporoMgr, lbMgr);
            SteadyHandCatchUI catchUI = CreateCatchUI(canvasObj, player.transform, playerController, gameplayHud, backpackManager, posporoMgr);
            TingtingDuelManager duelMgr = CreateDuelUI(canvasObj, playerController, playerCamera, gameplayHud, posporoMgr, stageRoot, duelCam, pAnchor, rAnchor);

            ConfigureNpcChallengers(npcsRoot, canvasObj, npcMgr, duelMgr, posporoMgr);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Gagamba Fight 3D Mode setup complete! Use Tools/Gagamba/Remove Gagamba Mode anytime to revert.");
        }

        private static void SpawnWildSpiders(GameObject player)
        {
            GameObject root = new GameObject("WildSpiders");
            Undo.RegisterCreatedObjectUndo(root, "Create WildSpiders");
            GameObject marker = new GameObject("HabitatScanned");
            marker.transform.SetParent(root.transform, false);
            GameObject groundFix = new GameObject("GroundFixV2");
            groundFix.transform.SetParent(root.transform, false);
            GameObject realSpiders = new GameObject("RealSpidersV1");
            realSpiders.transform.SetParent(root.transform, false);

            var trees = new System.Collections.Generic.List<Bounds>();
            var grass = new System.Collections.Generic.List<Bounds>();
            var houses = new System.Collections.Generic.List<Bounds>();
            var rocks = new System.Collections.Generic.List<Bounds>();

            GameObject mapObj = GameObject.Find("Map");
            MeshRenderer[] renderers = mapObj != null ? mapObj.GetComponentsInChildren<MeshRenderer>() : Object.FindObjectsByType<MeshRenderer>();
            foreach (MeshRenderer mr in renderers)
            {
                if (mr == null || mr.transform.IsChildOf(player.transform)) continue;
                string n = mr.gameObject.name;
                if (IsRoadOrWaterName(n)) continue;

                if (ContainsAny(n, "Tree", "Pine", "Oak", "Bush", "Plant", "Foliage", "Trunk", "Leaves", "Crown")) trees.Add(mr.bounds);
                else if (ContainsAny(n, "Grass", "Lawn", "Meadow", "Field", "Ground", "Terrain", "Hill", "Green")) grass.Add(mr.bounds);
                else if (ContainsAny(n, "House", "Home", "Shop", "Cabin", "Barn", "Building", "Fence")) houses.Add(mr.bounds);
                else if (ContainsAny(n, "Rock", "Stone", "Cliff", "Boulder")) rocks.Add(mr.bounds);
            }

            Vector3 basePos = player.transform.position;
            var spots = new (SpiderSpeciesId sp, int lvl)[]
            {
                (SpiderSpeciesId.Bahay, 1),
                (SpiderSpeciesId.Bahay, 1),
                (SpiderSpeciesId.Bahay, 2),
                (SpiderSpeciesId.Talbos, 2),
                (SpiderSpeciesId.Talbos, 2),
                (SpiderSpeciesId.Talbos, 3),
                (SpiderSpeciesId.Gumamela, 2),
                (SpiderSpeciesId.Gumamela, 3),
                (SpiderSpeciesId.Gumamela, 3),
                (SpiderSpeciesId.Kuryente, 3),
                (SpiderSpeciesId.Kuryente, 4),
                (SpiderSpeciesId.Bato, 3),
                (SpiderSpeciesId.Bato, 4),
                (SpiderSpeciesId.Hari, 4),
                (SpiderSpeciesId.Hari, 5),
                (SpiderSpeciesId.KidlatHari, 6),
                (SpiderSpeciesId.LakanBato, 7)
            };

            int treeIdx = 0, grassIdx = 0, houseIdx = 0, rockIdx = 0;
            for (int i = 0; i < spots.Length; i++)
            {
                var s = spots[i];
                Vector3 spawnPos = basePos;
                bool placed = false;

                Bounds? primary = null;
                if (s.sp == SpiderSpeciesId.Bahay && houses.Count > 0) primary = houses[(houseIdx++ * 3) % houses.Count];
                else if ((s.sp == SpiderSpeciesId.Bato || s.sp == SpiderSpeciesId.LakanBato) && rocks.Count > 0) primary = rocks[(rockIdx++ * 3) % rocks.Count];
                else if ((s.sp == SpiderSpeciesId.Talbos || s.sp == SpiderSpeciesId.Gumamela || s.sp == SpiderSpeciesId.Hari || s.sp == SpiderSpeciesId.KidlatHari) && trees.Count > 0) primary = trees[(treeIdx++ * 5 + i * 2) % trees.Count];
                else if (trees.Count > 0) primary = trees[(treeIdx++ * 5 + i * 2) % trees.Count];
                else if (grass.Count > 0) primary = grass[(grassIdx++ * 3) % grass.Count];

                if (primary.HasValue)
                {
                    placed = TryFindNonRoadSpotAroundBounds(player, primary.Value, out spawnPos);
                }

                if (!placed && trees.Count > 0)
                {
                    for (int t = 0; t < trees.Count && !placed; t++)
                    {
                        Bounds tb = trees[(treeIdx + t * 3) % trees.Count];
                        placed = TryFindNonRoadSpotAroundBounds(player, tb, out spawnPos);
                    }
                }

                if (!placed && grass.Count > 0)
                {
                    for (int g = 0; g < grass.Count && !placed; g++)
                    {
                        Bounds gb = grass[(grassIdx + g) % grass.Count];
                        Vector3 probe = new Vector3(gb.center.x + Random.Range(-3f, 3f), gb.max.y + 15f, gb.center.z + Random.Range(-3f, 3f));
                        if (TryRaycastNonRoadGround(player, probe, out Vector3 hit))
                        {
                            spawnPos = hit + Vector3.up * 0.25f;
                            placed = true;
                        }
                    }
                }

                if (!placed)
                {
                    for (int attempt = 0; attempt < 24; attempt++)
                    {
                        float angle = attempt * 15f * Mathf.Deg2Rad;
                        float dist = 10f + (attempt % 4) * 7f;
                        Vector3 probe = new Vector3(basePos.x + Mathf.Cos(angle) * dist, basePos.y + 30f, basePos.z + Mathf.Sin(angle) * dist);
                        if (TryRaycastNonRoadGround(player, probe, out Vector3 hit))
                        {
                            spawnPos = hit + Vector3.up * 0.25f;
                            placed = true;
                            break;
                        }
                    }
                }

                GameObject go = new GameObject($"WildSpider_{s.sp}_{i + 1}");
                go.transform.SetParent(root.transform, false);
                go.transform.position = spawnPos;

                WildSpiderSpot spot = go.AddComponent<WildSpiderSpot>();
                spot.Configure(s.sp, s.lvl);
            }
        }

        private static bool TryFindNonRoadSpotAroundBounds(GameObject player, Bounds b, out Vector3 result)
        {
            float edgeDist = Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) + 0.65f, 1.2f, 4.5f);
            for (int step = 0; step < 8; step++)
            {
                float angle = step * 45f * Mathf.Deg2Rad;
                Vector3 probe = new Vector3(
                    b.center.x + Mathf.Cos(angle) * edgeDist,
                    b.max.y + 12f,
                    b.center.z + Mathf.Sin(angle) * edgeDist);

                if (TryRaycastNonRoadGround(player, probe, out Vector3 hit))
                {
                    result = hit + Vector3.up * 0.30f;
                    return true;
                }
            }

            result = Vector3.zero;
            return false;
        }

        private static bool IsRoadOrWaterName(string n)
        {
            return ContainsAny(n, "Road", "Street", "Asphalt", "Lane", "Crosswalk", "Highway", "Pavement", "Sidewalk", "Car", "Vehicle", "Water", "Lake", "River", "Bridge");
        }

        private static bool TryRaycastNonRoadGround(GameObject player, Vector3 origin, out Vector3 hitPoint)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 120f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.transform.IsChildOf(player.transform)) continue;
                if (hit.collider.transform.root.name == "CharacterPreviewStage") continue;

                string n = hit.collider.gameObject.name;
                string parentName = hit.collider.transform.parent != null ? hit.collider.transform.parent.name : string.Empty;
                if (IsRoadOrWaterName(n) || IsRoadOrWaterName(parentName))
                {
                    hitPoint = Vector3.zero;
                    return false;
                }

                // Skip tree canopies, bushes, houses, and props so we always hit the actual ground underneath
                if (ContainsAny(n, "Tree", "Pine", "Oak", "Bush", "Plant", "Foliage", "Trunk", "Leaves", "Crown", "House", "Home", "Shop", "Cabin", "Barn", "Building", "Fence", "Light", "Lamp", "Traffic", "Pole", "GagambaShop", "ShopStall", "Shopkeeper"))
                {
                    continue;
                }

                if (hit.normal.y > 0.6f)
                {
                    hitPoint = hit.point;
                    return true;
                }
            }

            hitPoint = Vector3.zero;
            return false;
        }

        private static bool ContainsAny(string text, params string[] terms)
        {
            for (int i = 0; i < terms.Length; i++)
            {
                if (text.IndexOf(terms[i], System.StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        private static bool TryRaycastGround(GameObject player, Vector3 origin, out Vector3 hitPoint)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 120f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.transform.IsChildOf(player.transform)) continue;
                if (hit.collider.transform.root.name == "CharacterPreviewStage") continue;

                string n = hit.collider.gameObject.name;
                if (n.IndexOf("Water", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Lake", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hitPoint = Vector3.zero;
                    return false;
                }

                if (hit.normal.y > 0.6f)
                {
                    hitPoint = hit.point;
                    return true;
                }
            }

            hitPoint = Vector3.zero;
            return false;
        }

        private static (GameObject, Camera, Transform, Transform) CreateDuelStage()
        {
            GameObject stage = new GameObject("TingtingDuelStage");
            Undo.RegisterCreatedObjectUndo(stage, "Create TingtingDuelStage");
            stage.transform.position = new Vector3(0f, -120f, 0f);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");

            GameObject banig = GameObject.CreatePrimitive(PrimitiveType.Cube);
            banig.name = "BanigMat";
            Object.DestroyImmediate(banig.GetComponent<Collider>());
            banig.transform.SetParent(stage.transform, false);
            banig.transform.localPosition = new Vector3(0f, 0f, 0f);
            banig.transform.localScale = new Vector3(10.5f, 0.25f, 7.5f);
            Material banigMat = new Material(lit) { color = new Color(0.76f, 0.56f, 0.26f) };
            banigMat.mainTexture = CreateBanigTexture();
            banig.GetComponent<MeshRenderer>().sharedMaterial = banigMat;

            GameObject stick = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stick.name = "TingtingStick";
            Object.DestroyImmediate(stick.GetComponent<Collider>());
            stick.transform.SetParent(stage.transform, false);
            stick.transform.localPosition = new Vector3(0f, 1.45f, 0f);
            stick.transform.localScale = new Vector3(7.6f, 0.14f, 0.14f);
            stick.GetComponent<MeshRenderer>().sharedMaterial = new Material(lit) { color = new Color(0.55f, 0.30f, 0.10f) };

            Material dangerMat = new Material(lit) { color = new Color(0.88f, 0.20f, 0.22f) };
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mark.name = side < 0 ? "DangerEnd_L" : "DangerEnd_R";
                Object.DestroyImmediate(mark.GetComponent<Collider>());
                mark.transform.SetParent(stage.transform, false);
                mark.transform.localPosition = new Vector3(side * 3.45f, 1.45f, 0f);
                mark.transform.localScale = new Vector3(0.22f, 0.20f, 0.20f);
                mark.GetComponent<MeshRenderer>().sharedMaterial = dangerMat;
            }

            GameObject pAnchor = new GameObject("PlayerSpiderAnchor");
            pAnchor.transform.SetParent(stage.transform, false);
            pAnchor.transform.localPosition = new Vector3(0f, 1.54f, 0f);

            GameObject rAnchor = new GameObject("RivalSpiderAnchor");
            rAnchor.transform.SetParent(stage.transform, false);
            rAnchor.transform.localPosition = new Vector3(0f, 1.54f, 0f);

            GameObject lightObj = new GameObject("DuelLight");
            lightObj.transform.SetParent(stage.transform, false);
            lightObj.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.65f;

            GameObject rimObj = new GameObject("DuelRimLight");
            rimObj.transform.SetParent(stage.transform, false);
            rimObj.transform.localPosition = new Vector3(0f, 3.6f, 2.4f);
            Light rim = rimObj.AddComponent<Light>();
            rim.type = LightType.Point;
            rim.color = new Color(0.55f, 0.78f, 1.0f);
            rim.range = 14f;
            rim.intensity = 3.2f;

            GameObject camObj = new GameObject("DuelCamera");
            camObj.transform.SetParent(stage.transform, false);
            camObj.transform.localPosition = new Vector3(0f, 2.7f, -4.6f);
            camObj.transform.LookAt(stage.transform.position + new Vector3(0f, 1.35f, 0f));
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.13f, 0.22f, 1f);
            cam.fieldOfView = 45f;
            cam.enabled = false;

            stage.SetActive(false);
            return (stage, cam, pAnchor.transform, rAnchor.transform);
        }

        private static PosporoManager CreatePosporoUI(GameObject canvasObj, PlayerController playerController, BackpackManager backpackManager)
        {
            GameObject hudBar = CreateBox(canvasObj.transform, "PosporoHudBar", new Vector2(24f, 24f), new Vector2(10f, 10f), Color.clear);
            hudBar.SetActive(false);

            TextMeshProUGUI hudActive = CreateText(hudBar.transform, "HudActiveSpider", "", 14, Vector2.zero, new Vector2(10f, 10f), FontStyles.Normal, Color.white);
            TextMeshProUGUI hudBarya = CreateText(hudBar.transform, "HudBarya", "", 14, Vector2.zero, new Vector2(10f, 10f), FontStyles.Normal, Color.white);

            GameObject modal = CreateBox(canvasObj.transform, "PosporoModal", new Vector2(0f, -22f), new Vector2(880f, 740f), new Color(0.06f, 0.09f, 0.15f, 0.98f));
            AddOutline(modal, new Color(0.96f, 0.76f, 0.24f, 0.88f), 2f);
            GameObject coolMarker = new GameObject("CoolCardsV3");
            coolMarker.transform.SetParent(modal.transform, false);
            CreateBox(modal.transform, "TopAccentBar", new Vector2(0f, 367f), new Vector2(880f, 6f), new Color(0.96f, 0.74f, 0.20f, 1f));

            TextMeshProUGUI titleTxt = CreateText(modal.transform, "Title", "KAHON NG POSPORO", 30, new Vector2(-130f, 330f), new Vector2(560f, 36f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));
            titleTxt.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI modalBarya = CreateText(modal.transform, "ModalBarya", "Barya: 25  •  Posporo: 2/6  •  Lambat Antas 1", 17, new Vector2(-130f, 298f), new Vector2(560f, 24f), FontStyles.Bold, new Color(0.45f, 0.94f, 0.72f, 1f));
            modalBarya.alignment = TextAlignmentOptions.Left;
            Button openBagBtn = CreateButton(modal.transform, "OpenBagBtn", "BAG [B]", new Vector2(288f, 316f), new Vector2(142f, 42f), new Color(0.20f, 0.38f, 0.66f, 1f));
            openBagBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 15.5f;
            Button closeBtn = CreateButton(modal.transform, "CloseBtn", "X", new Vector2(392f, 316f), new Vector2(42f, 42f), new Color(0.68f, 0.20f, 0.24f, 1f));

            CreateBox(modal.transform, "HeaderDivider", new Vector2(0f, 274f), new Vector2(828f, 2f), new Color(1f, 1f, 1f, 0.16f));

            GameObject scrollObj = CreateBox(modal.transform, "CardsScrollView", new Vector2(0f, -42f), new Vector2(828f, 604f), new Color(0.04f, 0.06f, 0.10f, 0.92f));
            AddOutline(scrollObj, new Color(0.28f, 0.36f, 0.50f, 0.72f), 1.4f);
            ScrollRect scrollRect = scrollObj.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 42f;

            GameObject viewportObj = new GameObject("Viewport");
            viewportObj.transform.SetParent(scrollObj.transform, false);
            RectTransform viewportRect = viewportObj.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = new Vector2(-18f, 0f);
            viewportObj.AddComponent<RectMask2D>();
            Image vpImg = viewportObj.AddComponent<Image>();
            vpImg.color = Color.clear;

            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(viewportObj.transform, false);
            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0f, 1348f);

            GameObject sbObj = CreateBox(scrollObj.transform, "Scrollbar", Vector2.zero, new Vector2(12f, 0f), new Color(0.72f, 0.69f, 0.62f, 0.92f));
            RectTransform sbRect = sbObj.GetComponent<RectTransform>();
            sbRect.anchorMin = new Vector2(1f, 0f);
            sbRect.anchorMax = new Vector2(1f, 1f);
            sbRect.pivot = new Vector2(1f, 0.5f);
            sbRect.offsetMin = new Vector2(-14f, 6f);
            sbRect.offsetMax = new Vector2(-2f, -6f);
            Scrollbar scrollbar = sbObj.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            GameObject slideArea = new GameObject("SlidingArea");
            slideArea.transform.SetParent(sbObj.transform, false);
            RectTransform slideRect = slideArea.AddComponent<RectTransform>();
            slideRect.anchorMin = Vector2.zero;
            slideRect.anchorMax = Vector2.one;
            slideRect.offsetMin = Vector2.zero;
            slideRect.offsetMax = Vector2.zero;

            GameObject handleObj = CreateBox(slideArea.transform, "Handle", Vector2.zero, Vector2.zero, new Color(0.42f, 0.35f, 0.26f, 0.95f));
            RectTransform handleRect = handleObj.GetComponent<RectTransform>();
            handleRect.anchorMin = Vector2.zero;
            handleRect.anchorMax = Vector2.one;
            handleRect.offsetMin = Vector2.zero;
            handleRect.offsetMax = Vector2.zero;
            scrollbar.targetGraphic = handleObj.GetComponent<Image>();
            scrollbar.handleRect = handleRect;

            scrollRect.viewport = viewportRect;
            scrollRect.content = contentRect;
            scrollRect.verticalScrollbar = scrollbar;
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            const int maxSlots = 8;
            Sprite orbitRingSprite = SaveRingSpriteAsset("PosporoCardRing", Color.white, 0.44f, 0.485f);
            Sprite spiderDefaultSprite = SaveIconAsset("Icon_Spider", HudIconFactory.CreateSpider);
            GameObject[] cards = new GameObject[maxSlots];
            Image[] cardIcons = new Image[maxSlots];
            TextMeshProUGUI[] titles = new TextMeshProUGUI[maxSlots];
            TextMeshProUGUI[] infos = new TextMeshProUGUI[maxSlots];
            TextMeshProUGUI[] stats = new TextMeshProUGUI[maxSlots];
            Button[] equipBtns = new Button[maxSlots];
            TextMeshProUGUI[] equipTxts = new TextMeshProUGUI[maxSlots];
            Button[] releaseBtns = new Button[maxSlots];

            for (int i = 0; i < maxSlots; i++)
            {
                int col = i % 2;
                int row = i / 2;
                Vector2 pos = new Vector2(-199f + col * 398f, -172f - row * 334f);

                GameObject card = CreateBox(contentObj.transform, $"SpiderCard_{i}", pos, new Vector2(386f, 320f), new Color(0.07f, 0.10f, 0.17f, 1f));
                RectTransform cardRect = card.GetComponent<RectTransform>();
                cardRect.anchorMin = new Vector2(0.5f, 1f);
                cardRect.anchorMax = new Vector2(0.5f, 1f);
                cardRect.pivot = new Vector2(0.5f, 0.5f);
                cardRect.anchoredPosition = pos;
                AddOutline(card, new Color(0.32f, 0.42f, 0.60f, 0.85f), 1.6f);

                // Clipped holographic sheen sweep overlay
                GameObject sheenMask = new GameObject("SheenMask");
                sheenMask.transform.SetParent(card.transform, false);
                RectTransform sheenMaskRect = sheenMask.AddComponent<RectTransform>();
                sheenMaskRect.anchorMin = Vector2.zero;
                sheenMaskRect.anchorMax = Vector2.one;
                sheenMaskRect.offsetMin = Vector2.zero;
                sheenMaskRect.offsetMax = Vector2.zero;
                sheenMask.AddComponent<RectMask2D>();
                GameObject cardSheen = CreateBox(sheenMask.transform, "CardSheen", new Vector2(-280f, 0f), new Vector2(56f, 460f), new Color(1f, 0.96f, 0.82f, 0f));
                cardSheen.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0f, 0f, -22f);
                cardSheen.GetComponent<Image>().raycastTarget = false;

                GameObject topAccent = CreateBox(card.transform, "TopAccentBar", new Vector2(0f, 157.5f), new Vector2(386f, 5f), new Color(0.28f, 0.88f, 0.62f, 1f));
                topAccent.GetComponent<Image>().raycastTarget = false;

                GameObject hdrStrip = CreateBox(card.transform, "HeaderStrip", new Vector2(0f, 136f), new Vector2(362f, 28f), new Color(0.10f, 0.14f, 0.22f, 1f));
                hdrStrip.GetComponent<Image>().raycastTarget = false;

                GameObject rarityDot = CreateBox(card.transform, "RarityDot", new Vector2(-164f, 136f), new Vector2(10f, 10f), new Color(0.35f, 0.88f, 0.62f, 1f));
                rarityDot.GetComponent<Image>().raycastTarget = false;

                TextMeshProUGUI infoTxt = CreateText(card.transform, "Info", "KARANIWAN", 13.5f, new Vector2(-54f, 136f), new Vector2(200f, 24f), FontStyles.Bold, new Color(0.98f, 0.98f, 0.96f, 1f));
                infoTxt.alignment = TextAlignmentOptions.Left;
                infoTxt.textWrappingMode = TextWrappingModes.NoWrap;
                infoTxt.raycastTarget = false;

                GameObject powerBadge = CreateBox(card.transform, "PowerBadge", new Vector2(126f, 136f), new Vector2(96f, 22f), new Color(0.05f, 0.08f, 0.14f, 0.96f));
                powerBadge.GetComponent<Image>().raycastTarget = false;
                AddOutline(powerBadge, new Color(0.95f, 0.78f, 0.28f, 0.72f), 1.1f);
                TextMeshProUGUI pwrTxt = CreateText(powerBadge.transform, "PowerText", "PWR 100", 12f, Vector2.zero, new Vector2(90f, 18f), FontStyles.Bold, new Color(1f, 0.86f, 0.36f, 1f));
                pwrTxt.raycastTarget = false;

                GameObject showcase = CreateBox(card.transform, "ShowcaseFrame", new Vector2(0f, 56f), new Vector2(362f, 122f), new Color(0.04f, 0.06f, 0.10f, 1f));
                showcase.GetComponent<Image>().raycastTarget = false;
                AddOutline(showcase, new Color(0.26f, 0.34f, 0.48f, 0.72f), 1f);

                GameObject auraObj = new GameObject("AuraGlow");
                auraObj.transform.SetParent(card.transform, false);
                RectTransform auraRect = auraObj.AddComponent<RectTransform>();
                auraRect.anchoredPosition = new Vector2(0f, 66f);
                auraRect.sizeDelta = new Vector2(156f, 156f);
                Image auraImg = auraObj.AddComponent<Image>();
                auraImg.sprite = HudIconFactory.GetGlowRingSprite();
                auraImg.color = new Color(0.3f, 0.85f, 0.5f, 0.48f);
                auraImg.raycastTarget = false;

                GameObject orbitObj = new GameObject("OrbitRing");
                orbitObj.transform.SetParent(card.transform, false);
                RectTransform orbitRect = orbitObj.AddComponent<RectTransform>();
                orbitRect.anchoredPosition = new Vector2(0f, 66f);
                orbitRect.sizeDelta = new Vector2(116f, 116f);
                Image orbitImg = orbitObj.AddComponent<Image>();
                orbitImg.sprite = orbitRingSprite;
                orbitImg.color = new Color(0.40f, 0.90f, 0.65f, 0.38f);
                orbitImg.raycastTarget = false;

                GameObject portraitObj = new GameObject("SpiderPortrait");
                portraitObj.transform.SetParent(card.transform, false);
                RectTransform pRect = portraitObj.AddComponent<RectTransform>();
                pRect.anchoredPosition = new Vector2(0f, 66f);
                pRect.sizeDelta = new Vector2(94f, 94f);
                Image pImg = portraitObj.AddComponent<Image>();
                pImg.sprite = spiderDefaultSprite;
                pImg.preserveAspect = true;
                pImg.raycastTarget = false;

                GameObject activePill = CreateBox(card.transform, "ActivePill", new Vector2(-126f, 98f), new Vector2(92f, 22f), new Color(0.10f, 0.56f, 0.34f, 0.98f));
                activePill.GetComponent<Image>().raycastTarget = false;
                AddOutline(activePill, new Color(0.55f, 1.0f, 0.78f, 0.85f), 1.1f);
                TextMeshProUGUI actPillTxt = CreateText(activePill.transform, "ActiveText", "GAMIT", 11.5f, Vector2.zero, new Vector2(84f, 18f), FontStyles.Bold, Color.white);
                actPillTxt.raycastTarget = false;
                activePill.SetActive(false);

                GameObject lvlBadge = CreateBox(card.transform, "LevelBadge", new Vector2(144f, 98f), new Vector2(58f, 22f), new Color(0.16f, 0.44f, 0.28f, 0.96f));
                lvlBadge.GetComponent<Image>().raycastTarget = false;
                AddOutline(lvlBadge, new Color(0.92f, 0.80f, 0.34f, 0.78f));
                TextMeshProUGUI lvlTxt = CreateText(lvlBadge.transform, "LevelText", "A1", 13f, Vector2.zero, new Vector2(52f, 18f), FontStyles.Bold, Color.white);
                lvlTxt.alignment = TextAlignmentOptions.Center;
                lvlTxt.raycastTarget = false;

                GameObject xpBg = CreateBox(card.transform, "XpBar_Bg", new Vector2(0f, 6f), new Vector2(338f, 16f), new Color(0.06f, 0.08f, 0.11f, 0.96f));
                xpBg.GetComponent<Image>().raycastTarget = false;
                GameObject xpFill = new GameObject("XpFill");
                xpFill.transform.SetParent(xpBg.transform, false);
                RectTransform xpFillRect = xpFill.AddComponent<RectTransform>();
                xpFillRect.anchorMin = Vector2.zero;
                xpFillRect.anchorMax = new Vector2(0.0f, 1f);
                xpFillRect.offsetMin = Vector2.zero;
                xpFillRect.offsetMax = Vector2.zero;
                Image xpFillImg = xpFill.AddComponent<Image>();
                xpFillImg.color = new Color(0.22f, 0.78f, 0.46f, 1f);
                xpFillImg.raycastTarget = false;
                TextMeshProUGUI xpLabel = CreateText(card.transform, "XpLabel", "XP 0 / 100", 11.5f, new Vector2(0f, 6f), new Vector2(328f, 16f), FontStyles.Bold, new Color(0.98f, 0.98f, 0.98f, 1f));
                xpLabel.alignment = TextAlignmentOptions.Center;
                xpLabel.raycastTarget = false;

                TextMeshProUGUI t = CreateText(card.transform, "Title", "Gagambang Bahay", 20f, new Vector2(0f, -20f), new Vector2(356f, 28f), FontStyles.Bold, Color.white);
                t.alignment = TextAlignmentOptions.Center;
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMin = 14f;
                t.fontSizeMax = 20f;
                t.raycastTarget = false;

                CreateStatTile(card.transform, "StatTile_HP", new Vector2(-93f, -54f), new Color(0.92f, 0.28f, 0.34f, 1f), "BUHAY", "85/85");
                CreateStatTile(card.transform, "StatTile_ATK", new Vector2(93f, -54f), new Color(0.96f, 0.56f, 0.14f, 1f), "ATAKE", "15");
                CreateStatTile(card.transform, "StatTile_SPD", new Vector2(-93f, -92f), new Color(0.26f, 0.66f, 0.96f, 1f), "BILIS", "1.0");
                CreateStatTile(card.transform, "StatTile_GRIP", new Vector2(93f, -92f), new Color(0.18f, 0.78f, 0.58f, 1f), "KAPIT", "85/85");

                TextMeshProUGUI st = CreateText(card.transform, "Stats", "", 14.5f, new Vector2(0f, -68f), new Vector2(344f, 58f), FontStyles.Bold, new Color(0.72f, 0.78f, 0.88f, 1f));
                st.alignment = TextAlignmentOptions.Center;
                st.enableAutoSizing = true;
                st.fontSizeMin = 12f;
                st.fontSizeMax = 14.5f;
                st.raycastTarget = false;

                Button eq = CreateButton(card.transform, "EquipBtn", "GAMITIN", new Vector2(-62f, -134f), new Vector2(238f, 34f), new Color(0.16f, 0.56f, 0.36f, 1f));
                AddOutline(eq.gameObject, new Color(0.45f, 0.96f, 0.68f, 0.45f), 1.1f);
                TextMeshProUGUI eqTxt = eq.GetComponentInChildren<TextMeshProUGUI>();
                eqTxt.fontSize = 15f;
                eqTxt.textWrappingMode = TextWrappingModes.NoWrap;

                Button rel = CreateButton(card.transform, "ReleaseBtn", "PAKAWALAN", new Vector2(122f, -134f), new Vector2(118f, 34f), new Color(0.56f, 0.19f, 0.22f, 1f));
                AddOutline(rel.gameObject, new Color(0.96f, 0.42f, 0.42f, 0.45f), 1.1f);
                TextMeshProUGUI relTxt = rel.GetComponentInChildren<TextMeshProUGUI>();
                relTxt.fontSize = 13f;
                relTxt.textWrappingMode = TextWrappingModes.NoWrap;

                card.AddComponent<PosporoCardAnimator>();

                cards[i] = card;
                cardIcons[i] = pImg;
                titles[i] = t;
                infos[i] = infoTxt;
                stats[i] = st;
                equipBtns[i] = eq;
                equipTxts[i] = eqTxt;
                releaseBtns[i] = rel;
            }

            modal.SetActive(false);

            GameObject toastPanel = CreateBox(canvasObj.transform, "GagambaToastPanel", Vector2.zero, new Vector2(720f, 40f), new Color(0.08f, 0.10f, 0.14f, 0.82f));
            RectTransform toastRect = toastPanel.GetComponent<RectTransform>();
            toastRect.anchorMin = new Vector2(0.5f, 1f);
            toastRect.anchorMax = new Vector2(0.5f, 1f);
            toastRect.pivot = new Vector2(0.5f, 1f);
            toastRect.anchoredPosition = new Vector2(0f, -92f);
            AddOutline(toastPanel, new Color(0.43f, 0.91f, 0.72f, 0.65f), 1f);

            TextMeshProUGUI toast = CreateText(toastPanel.transform, "GagambaToast", "", 16, Vector2.zero, new Vector2(680f, 32f), FontStyles.Bold, Color.white);
            toast.textWrappingMode = TextWrappingModes.NoWrap;
            toast.enableAutoSizing = true;
            toast.fontSizeMin = 13.5f;
            toast.fontSizeMax = 16.5f;
            toastPanel.SetActive(false);

            PosporoManager pm = canvasObj.AddComponent<PosporoManager>();
            SerializedObject so = new SerializedObject(pm);
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("backpackManager").objectReferenceValue = backpackManager;
            so.FindProperty("posporoHudBar").objectReferenceValue = hudBar;
            so.FindProperty("hudActiveText").objectReferenceValue = hudActive;
            so.FindProperty("hudBaryaText").objectReferenceValue = hudBarya;
            so.FindProperty("posporoModal").objectReferenceValue = modal;
            so.FindProperty("modalBaryaText").objectReferenceValue = modalBarya;
            so.FindProperty("toastText").objectReferenceValue = toast;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;

            AssignArray(so.FindProperty("slotCards"), cards);
            AssignArray(so.FindProperty("slotIcons"), cardIcons);
            AssignArray(so.FindProperty("slotTitleTexts"), titles);
            AssignArray(so.FindProperty("slotInfoTexts"), infos);
            AssignArray(so.FindProperty("slotStatsTexts"), stats);
            AssignArray(so.FindProperty("slotEquipButtons"), equipBtns);
            AssignArray(so.FindProperty("slotEquipTexts"), equipTxts);
            AssignArray(so.FindProperty("slotReleaseButtons"), releaseBtns);
            so.ApplyModifiedProperties();

            if (backpackManager != null)
            {
                UnityEditor.Events.UnityEventTools.AddPersistentListener(openBagBtn.onClick, backpackManager.OpenBackpack);
            }

            Transform backpackPanel = canvasObj.transform.Find("BackpackPanel");
            if (backpackPanel != null)
            {
                Button openPosporoBtn = CreateButton(backpackPanel, "OpenPosporoButton", "KAHON NG POSPORO [P]", new Vector2(240f, 240f), new Vector2(230f, 40f), new Color(0.52f, 0.36f, 0.14f, 1f));
                openPosporoBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 14;
                UnityEditor.Events.UnityEventTools.AddPersistentListener(openPosporoBtn.onClick, pm.OpenPosporo);
            }

            return pm;
        }

        private static LeaderboardManager CreateLeaderboardUI(
            GameObject canvasObj,
            PlayerController playerController,
            PosporoManager posporoMgr,
            BackpackManager backpackManager,
            GameplayHudController gameplayHud)
        {
            GameObject modal = CreateBox(canvasObj.transform, "LeaderboardModal", new Vector2(0f, -14f), new Vector2(900f, 680f), new Color(0.05f, 0.08f, 0.14f, 0.98f));
            AddOutline(modal, new Color(0.96f, 0.76f, 0.24f, 0.90f), 2f);
            CreateBox(modal.transform, "TopAccentBar", new Vector2(0f, 337f), new Vector2(900f, 6f), new Color(0.96f, 0.74f, 0.20f, 1f));

            GameObject trophyObj = new GameObject("HeaderTrophyIcon");
            trophyObj.transform.SetParent(modal.transform, false);
            RectTransform tRect = trophyObj.AddComponent<RectTransform>();
            tRect.anchoredPosition = new Vector2(-406f, 294f);
            tRect.sizeDelta = new Vector2(44f, 44f);
            Image tImg = trophyObj.AddComponent<Image>();
            tImg.sprite = SaveIconAsset("Icon_Trophy", HudIconFactory.CreateTrophy);
            tImg.preserveAspect = true;
            tImg.raycastTarget = false;

            TextMeshProUGUI titleTxt = CreateText(modal.transform, "LeaderboardTitle", "TALAAN NG MGA KAMPEON", 28f, new Vector2(-112f, 304f), new Vector2(520f, 36f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));
            titleTxt.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI summaryTxt = CreateText(modal.transform, "SummaryRankText", "Ranggo Mo: #12 sa 12  •  Puntos: 0", 16f, new Vector2(-112f, 276f), new Vector2(520f, 24f), FontStyles.Bold, new Color(0.45f, 0.94f, 0.72f, 1f));
            summaryTxt.alignment = TextAlignmentOptions.Left;

            GameObject bestPill = CreateBox(modal.transform, "BestScorePill", new Vector2(272f, 294f), new Vector2(210f, 42f), new Color(0.09f, 0.13f, 0.22f, 1f));
            AddOutline(bestPill, new Color(0.96f, 0.76f, 0.24f, 0.75f), 1.3f);
            TextMeshProUGUI bestTxt = CreateText(bestPill.transform, "PersonalBestText", "PINAKAMATAAS: 0", 14f, Vector2.zero, new Vector2(198f, 30f), FontStyles.Bold, new Color(1f, 0.86f, 0.38f, 1f));

            Button closeBtn = CreateButton(modal.transform, "CloseBtn", "X", new Vector2(408f, 294f), new Vector2(42f, 42f), new Color(0.68f, 0.20f, 0.24f, 1f));

            // Sort Tabs
            Button tabScore = CreateButton(modal.transform, "TabScoreBtn", "KABUUAN", new Vector2(-286f, 232f), new Vector2(174f, 36f), new Color(0.90f, 0.66f, 0.14f, 1f));
            Button tabCaught = CreateButton(modal.transform, "TabCaughtBtn", "MGA HULI", new Vector2(-102f, 232f), new Vector2(174f, 36f), new Color(0.14f, 0.19f, 0.28f, 1f));
            Button tabWins = CreateButton(modal.transform, "TabWinsBtn", "PANALO", new Vector2(82f, 232f), new Vector2(174f, 36f), new Color(0.14f, 0.19f, 0.28f, 1f));
            tabScore.GetComponentInChildren<TextMeshProUGUI>().fontSize = 14f;
            tabCaught.GetComponentInChildren<TextMeshProUGUI>().fontSize = 14f;
            tabWins.GetComponentInChildren<TextMeshProUGUI>().fontSize = 14f;

            // Column Header Strip
            GameObject colHdr = CreateBox(modal.transform, "ColumnHeaderBar", new Vector2(0f, 194f), new Vector2(844f, 28f), new Color(0.03f, 0.05f, 0.09f, 0.96f));
            CreateText(colHdr.transform, "ColRank", "RANGGO", 12.5f, new Vector2(-372f, 0f), new Vector2(76f, 22f), FontStyles.Bold, new Color(0.70f, 0.78f, 0.90f, 1f));
            TextMeshProUGUI colName = CreateText(colHdr.transform, "ColName", "MANGANGASO", 12.5f, new Vector2(-178f, 0f), new Vector2(270f, 22f), FontStyles.Bold, new Color(0.70f, 0.78f, 0.90f, 1f));
            colName.alignment = TextAlignmentOptions.Left;
            CreateText(colHdr.transform, "ColCaught", "HULI", 12.5f, new Vector2(56f, 0f), new Vector2(84f, 22f), FontStyles.Bold, new Color(0.70f, 0.78f, 0.90f, 1f));
            CreateText(colHdr.transform, "ColWins", "PANALO", 12.5f, new Vector2(150f, 0f), new Vector2(84f, 22f), FontStyles.Bold, new Color(0.70f, 0.78f, 0.90f, 1f));
            CreateText(colHdr.transform, "ColLvl", "ANTAS", 12.5f, new Vector2(244f, 0f), new Vector2(84f, 22f), FontStyles.Bold, new Color(0.70f, 0.78f, 0.90f, 1f));
            CreateText(colHdr.transform, "ColScore", "PUNTOS", 12.5f, new Vector2(354f, 0f), new Vector2(120f, 22f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));

            const int maxRows = 10;
            GameObject[] rows = new GameObject[maxRows];
            Image[] badgeBgs = new Image[maxRows];
            TextMeshProUGUI[] rankTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] nameTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] roleTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] caughtTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] winTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] lvlTxts = new TextMeshProUGUI[maxRows];
            TextMeshProUGUI[] scoreTxts = new TextMeshProUGUI[maxRows];

            for (int i = 0; i < maxRows; i++)
            {
                float yPos = 152f - i * 46f;
                GameObject row = CreateBox(modal.transform, $"LeaderboardRow_{i}", new Vector2(0f, yPos), new Vector2(844f, 42f), new Color(0.08f, 0.11f, 0.18f, 0.96f));
                AddOutline(row, new Color(0.24f, 0.32f, 0.45f, 0.72f), 1.2f);

                GameObject badge = CreateBox(row.transform, "RankBadge", new Vector2(-372f, 0f), new Vector2(54f, 28f), new Color(0.16f, 0.22f, 0.34f, 1f));
                TextMeshProUGUI rkTxt = CreateText(badge.transform, "RankText", $"#{i + 1}", 14.5f, Vector2.zero, new Vector2(48f, 24f), FontStyles.Bold, Color.white);

                TextMeshProUGUI nmTxt = CreateText(row.transform, "HunterName", "Mangangaso", 15.5f, new Vector2(-178f, 8f), new Vector2(276f, 22f), FontStyles.Bold, Color.white);
                nmTxt.alignment = TextAlignmentOptions.Left;
                nmTxt.textWrappingMode = TextWrappingModes.NoWrap;

                TextMeshProUGUI rlTxt = CreateText(row.transform, "HunterRole", "Kalaro sa Baryo", 12f, new Vector2(-178f, -10f), new Vector2(276f, 16f), FontStyles.Normal, new Color(0.68f, 0.76f, 0.88f, 1f));
                rlTxt.alignment = TextAlignmentOptions.Left;
                rlTxt.textWrappingMode = TextWrappingModes.NoWrap;

                TextMeshProUGUI cTxt = CreateText(row.transform, "CaughtValue", "0", 15f, new Vector2(56f, 0f), new Vector2(80f, 26f), FontStyles.Bold, new Color(0.48f, 0.94f, 0.72f, 1f));
                TextMeshProUGUI wTxt = CreateText(row.transform, "WinsValue", "0", 15f, new Vector2(150f, 0f), new Vector2(80f, 26f), FontStyles.Bold, new Color(0.56f, 0.84f, 1f, 1f));
                TextMeshProUGUI lTxt = CreateText(row.transform, "LevelValue", "A1", 15f, new Vector2(244f, 0f), new Vector2(80f, 26f), FontStyles.Bold, Color.white);
                TextMeshProUGUI sTxt = CreateText(row.transform, "ScoreValue", "0", 16f, new Vector2(354f, 0f), new Vector2(120f, 26f), FontStyles.Bold, new Color(1f, 0.84f, 0.34f, 1f));

                rows[i] = row;
                badgeBgs[i] = badge.GetComponent<Image>();
                rankTxts[i] = rkTxt;
                nameTxts[i] = nmTxt;
                roleTxts[i] = rlTxt;
                caughtTxts[i] = cTxt;
                winTxts[i] = wTxt;
                lvlTxts[i] = lTxt;
                scoreTxts[i] = sTxt;
            }

            CreateText(modal.transform, "LeaderboardHint", "[R] Buksan / Isara ang Leaderboard   •   [ESC] Isara", 13.5f, new Vector2(0f, -304f), new Vector2(680f, 24f), FontStyles.Normal, new Color(0.73f, 0.78f, 0.86f, 1f));
            modal.SetActive(false);

            LeaderboardManager mgr = canvasObj.AddComponent<LeaderboardManager>();
            SerializedObject so = new SerializedObject(mgr);
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("posporoManager").objectReferenceValue = posporoMgr;
            so.FindProperty("backpackManager").objectReferenceValue = backpackManager;
            so.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            so.FindProperty("leaderboardModal").objectReferenceValue = modal;
            so.FindProperty("summaryRankText").objectReferenceValue = summaryTxt;
            so.FindProperty("personalBestText").objectReferenceValue = bestTxt;
            so.FindProperty("tabScoreButton").objectReferenceValue = tabScore;
            so.FindProperty("tabCaughtButton").objectReferenceValue = tabCaught;
            so.FindProperty("tabWinsButton").objectReferenceValue = tabWins;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            AssignArray(so.FindProperty("rowCards"), rows);
            AssignArray(so.FindProperty("rowRankBadgeBgs"), badgeBgs);
            AssignArray(so.FindProperty("rowRankTexts"), rankTxts);
            AssignArray(so.FindProperty("rowNameTexts"), nameTxts);
            AssignArray(so.FindProperty("rowRoleTexts"), roleTxts);
            AssignArray(so.FindProperty("rowCaughtTexts"), caughtTxts);
            AssignArray(so.FindProperty("rowWinsTexts"), winTxts);
            AssignArray(so.FindProperty("rowLevelTexts"), lvlTxts);
            AssignArray(so.FindProperty("rowScoreTexts"), scoreTxts);
            so.ApplyModifiedProperties();

            return mgr;
        }

        private static void SetupIconOnlyHudBar(GameObject canvasObj, BackpackManager backpackManager, PosporoManager posporoMgr, LeaderboardManager leaderboardMgr)
        {
            Transform bar = canvasObj.transform.Find("BackpackHudBar");
            if (bar == null) return;

            const float width = 224f;
            const float height = 74f;
            RectTransform barRect = bar.GetComponent<RectTransform>();
            if (barRect != null)
            {
                barRect.sizeDelta = new Vector2(width, height);
                barRect.anchoredPosition = new Vector2(-20f, 18f);
            }
            Image barImg = bar.GetComponent<Image>();
            if (barImg != null) barImg.color = new Color(0.08f, 0.10f, 0.14f, 0.72f);
            Outline barOutline = bar.GetComponent<Outline>();
            if (barOutline != null)
            {
                barOutline.effectColor = new Color(1f, 1f, 1f, 0.18f);
                barOutline.effectDistance = new Vector2(1f, -1f);
            }

            Transform countTxt = bar.Find("HudCountText");
            if (countTxt != null) countTxt.gameObject.SetActive(false);

            Transform eqTxt = bar.Find("HudEquippedText");
            if (eqTxt != null) eqTxt.gameObject.SetActive(false);

            Transform icon = bar.Find("Icon_Backpack");
            if (icon != null)
            {
                RectTransform r = icon.GetComponent<RectTransform>();
                r.anchoredPosition = new Vector2(-72f, 9f);
                r.sizeDelta = new Vector2(36f, 36f);
                Image img = icon.GetComponent<Image>();
                if (img != null) img.raycastTarget = true;
                Button bagBtn = icon.gameObject.GetComponent<Button>();
                if (bagBtn == null) bagBtn = icon.gameObject.AddComponent<Button>();
                bagBtn.targetGraphic = img;
                if (backpackManager != null)
                {
                    UnityEditor.Events.UnityEventTools.AddPersistentListener(bagBtn.onClick, backpackManager.OpenBackpack);
                }
            }
            CreateText(bar, "BagKeyHint", "[B]", 13, new Vector2(-72f, -21f), new Vector2(44f, 18f), FontStyles.Bold, new Color(0.90f, 0.93f, 0.98f, 0.95f));

            CreateBox(bar, "PosporoHudDivider", new Vector2(-36f, 0f), new Vector2(1f, 46f), new Color(1f, 1f, 1f, 0.18f));

            GameObject spiderIconObj = new GameObject("Icon_PosporoSpider");
            spiderIconObj.transform.SetParent(bar, false);
            RectTransform spIconRect = spiderIconObj.AddComponent<RectTransform>();
            spIconRect.anchoredPosition = new Vector2(0f, 9f);
            spIconRect.sizeDelta = new Vector2(36f, 36f);
            Image spImg = spiderIconObj.AddComponent<Image>();
            spImg.sprite = SaveIconAsset("Icon_Spider", HudIconFactory.CreateSpider);
            spImg.preserveAspect = true;
            spImg.raycastTarget = true;
            Button spBtn = spiderIconObj.AddComponent<Button>();
            spBtn.targetGraphic = spImg;
            if (posporoMgr != null)
            {
                UnityEditor.Events.UnityEventTools.AddPersistentListener(spBtn.onClick, posporoMgr.OpenPosporo);
            }
            CreateText(bar, "PosporoKeyHint", "[P]", 13, new Vector2(0f, -21f), new Vector2(44f, 18f), FontStyles.Bold, new Color(0.90f, 0.93f, 0.98f, 0.95f));

            CreateBox(bar, "LeaderboardHudDivider", new Vector2(36f, 0f), new Vector2(1f, 46f), new Color(1f, 1f, 1f, 0.18f));

            GameObject lbIconObj = new GameObject("Icon_Leaderboard");
            lbIconObj.transform.SetParent(bar, false);
            RectTransform lbIconRect = lbIconObj.AddComponent<RectTransform>();
            lbIconRect.anchoredPosition = new Vector2(72f, 9f);
            lbIconRect.sizeDelta = new Vector2(36f, 36f);
            Image lbImg = lbIconObj.AddComponent<Image>();
            lbImg.sprite = SaveIconAsset("Icon_Trophy", HudIconFactory.CreateTrophy);
            lbImg.preserveAspect = true;
            lbImg.raycastTarget = true;
            Button lbBtn = lbIconObj.AddComponent<Button>();
            lbBtn.targetGraphic = lbImg;
            if (leaderboardMgr != null)
            {
                UnityEditor.Events.UnityEventTools.AddPersistentListener(lbBtn.onClick, leaderboardMgr.OpenLeaderboard);
            }
            CreateText(bar, "LeaderboardKeyHint", "[R]", 13, new Vector2(72f, -21f), new Vector2(44f, 18f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 0.98f));
        }

        private static Sprite SaveIconAsset(string iconName, HudIconFactory.PixelPainter painter)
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

        private static void ResizeBackpackHudBar(GameObject canvasObj, float width)
        {
            Transform bar = canvasObj.transform.Find("BackpackHudBar");
            if (bar == null) return;

            RectTransform barRect = bar.GetComponent<RectTransform>();
            if (barRect != null) barRect.sizeDelta = new Vector2(width, 82f);

            Transform icon = bar.Find("Icon_Backpack");
            if (icon != null) icon.GetComponent<RectTransform>().anchoredPosition = new Vector2(-(width * 0.5f) + 38f, 0f);

            float textWidth = width - 96f;
            float textX = 32f;
            Transform countTxt = bar.Find("HudCountText");
            if (countTxt != null)
            {
                RectTransform r = countTxt.GetComponent<RectTransform>();
                r.anchoredPosition = new Vector2(textX, 16f);
                r.sizeDelta = new Vector2(textWidth, 30f);
                TextMeshProUGUI tmp = countTxt.GetComponent<TextMeshProUGUI>();
                if (tmp != null) tmp.fontSize = width > 400f ? 16 : 19;
            }

            Transform eqTxt = bar.Find("HudEquippedText");
            if (eqTxt != null)
            {
                RectTransform r = eqTxt.GetComponent<RectTransform>();
                r.anchoredPosition = new Vector2(textX, -16f);
                r.sizeDelta = new Vector2(textWidth, 26f);
                TextMeshProUGUI tmp = eqTxt.GetComponent<TextMeshProUGUI>();
                if (tmp != null) tmp.fontSize = width > 400f ? 13 : 15;
            }
        }

        private static SteadyHandCatchUI CreateCatchUI(GameObject canvasObj, Transform playerTransform, PlayerController playerController, GameplayHudController gameplayHud, BackpackManager backpackManager, PosporoManager posporoMgr)
        {
            GameObject indicator = new GameObject("SpiderIndicatorPanel");
            indicator.transform.SetParent(canvasObj.transform, false);
            RectTransform indRect = indicator.AddComponent<RectTransform>();
            indRect.anchorMin = new Vector2(0.5f, 1f);
            indRect.anchorMax = new Vector2(0.5f, 1f);
            indRect.pivot = new Vector2(0.5f, 1f);
            indRect.anchoredPosition = new Vector2(0f, -48f);
            indRect.sizeDelta = new Vector2(520f, 30f);

            HorizontalLayoutGroup indHlg = indicator.AddComponent<HorizontalLayoutGroup>();
            indHlg.childAlignment = TextAnchor.MiddleCenter;
            indHlg.spacing = 10f;
            indHlg.childControlWidth = false;
            indHlg.childControlHeight = false;
            indHlg.childForceExpandWidth = false;
            indHlg.childForceExpandHeight = false;

            GameObject arrowObj = new GameObject("SpiderArrow");
            arrowObj.transform.SetParent(indicator.transform, false);
            RectTransform arrowRect = arrowObj.AddComponent<RectTransform>();
            arrowRect.sizeDelta = new Vector2(22f, 22f);
            LayoutElement arrowLe = arrowObj.AddComponent<LayoutElement>();
            arrowLe.preferredWidth = 22f;
            arrowLe.preferredHeight = 22f;
            arrowLe.minWidth = 22f;
            arrowLe.minHeight = 22f;
            Image arrowImg = arrowObj.AddComponent<Image>();
            arrowImg.sprite = SaveArrowSpriteAsset("SpiderArrow", Color.white);
            arrowImg.raycastTarget = false;
            Shadow arrowSh = arrowObj.AddComponent<Shadow>();
            arrowSh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            arrowSh.effectDistance = new Vector2(1.2f, -1.2f);

            TextMeshProUGUI indText = CreateText(indicator.transform, "SpiderDistText", "Searching...", 17f, Vector2.zero, new Vector2(360f, 28f), FontStyles.Bold, Color.white);
            indText.textWrappingMode = TextWrappingModes.NoWrap;
            indText.alignment = TextAlignmentOptions.Left;
            ContentSizeFitter indCsf = indText.gameObject.AddComponent<ContentSizeFitter>();
            indCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            indCsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            Shadow indTextSh = indText.gameObject.GetComponent<Shadow>();
            if (indTextSh == null) indTextSh = indText.gameObject.AddComponent<Shadow>();
            indTextSh.effectColor = new Color(0f, 0f, 0f, 0.88f);
            indTextSh.effectDistance = new Vector2(1.2f, -1.2f);
            indicator.SetActive(false);

            GameObject prompt = CreateBox(canvasObj.transform, "TamePromptPanel", new Vector2(0f, -155f), new Vector2(520f, 48f), new Color(0.08f, 0.10f, 0.14f, 0.82f));
            AddOutline(prompt, new Color(0.43f, 0.91f, 0.72f, 0.75f), 1f);
            TextMeshProUGUI promptTxt = CreateText(prompt.transform, "PromptTxt", "[T] Labanan at Hulihin ang Gagamba", 17.5f, Vector2.zero, new Vector2(500f, 38f), FontStyles.Bold, Color.white);
            prompt.SetActive(false);

            GameObject modal = new GameObject("CatchModal");
            modal.transform.SetParent(canvasObj.transform, false);
            RectTransform modalRect = modal.AddComponent<RectTransform>();
            modalRect.anchorMin = Vector2.zero;
            modalRect.anchorMax = Vector2.one;
            modalRect.offsetMin = Vector2.zero;
            modalRect.offsetMax = Vector2.zero;
            Image modalClear = modal.AddComponent<Image>();
            modalClear.color = Color.clear;
            modalClear.raycastTarget = false;

            GameObject flashObj = new GameObject("DamageFlashOverlay");
            flashObj.transform.SetParent(modal.transform, false);
            RectTransform flashRect = flashObj.AddComponent<RectTransform>();
            flashRect.anchorMin = Vector2.zero;
            flashRect.anchorMax = Vector2.one;
            flashRect.offsetMin = Vector2.zero;
            flashRect.offsetMax = Vector2.zero;
            Image flashImg = flashObj.AddComponent<Image>();
            flashImg.color = new Color(0.85f, 0.08f, 0.12f, 0f);
            flashImg.raycastTarget = false;

            GameObject header = CreateBox(modal.transform, "TameHeader", Vector2.zero, new Vector2(560f, 128f), new Color(0.06f, 0.09f, 0.15f, 0.96f));
            RectTransform hdrRect = header.GetComponent<RectTransform>();
            hdrRect.anchorMin = new Vector2(0.5f, 1f);
            hdrRect.anchorMax = new Vector2(0.5f, 1f);
            hdrRect.pivot = new Vector2(0.5f, 1f);
            hdrRect.anchoredPosition = new Vector2(0f, -20f);
            AddOutline(header, new Color(0.32f, 0.88f, 0.62f, 0.88f), 1.6f);
            CreateBox(header.transform, "TopAccentBar", new Vector2(0f, 62f), new Vector2(560f, 4f), new Color(0.32f, 0.88f, 0.62f, 1f));

            TextMeshProUGUI title = CreateText(header.transform, "CatchTitle", "Gagambang Bahay", 18, new Vector2(0f, 42f), new Vector2(526f, 26f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.enableAutoSizing = true;
            title.fontSizeMin = 13f;
            title.fontSizeMax = 18f;

            Image resBar = CreateBar(header.transform, "ResistanceBar", new Vector2(0f, 15f), new Vector2(494f, 18f), new Color(0.84f, 0.24f, 0.28f, 1f));
            TextMeshProUGUI resPctTxt = CreateText(resBar.transform.parent, "ResistancePercentText", "LAKAS NG GAGAMBA: 100%", 11, Vector2.zero, new Vector2(484f, 18f), FontStyles.Bold, Color.white);

            Image miniHpBar = CreateBar(header.transform, "PlayerMiniHpBar", new Vector2(0f, -9f), new Vector2(494f, 16f), new Color(0.14f, 0.72f, 0.42f, 1f));
            TextMeshProUGUI miniHpTxt = CreateText(miniHpBar.transform.parent, "PlayerMiniHpText", "BUHAY MO: 100 / 100", 11, Vector2.zero, new Vector2(484f, 16f), FontStyles.Bold, Color.white);

            TextMeshProUGUI tameStatus = CreateText(header.transform, "TameStatusText", "Pindutin o [SPACE] upang siluin ng Lambat!", 15, new Vector2(0f, -38f), new Vector2(526f, 24f), FontStyles.Bold, new Color(0.88f, 0.94f, 1f, 1f));
            tameStatus.textWrappingMode = TextWrappingModes.NoWrap;
            tameStatus.enableAutoSizing = true;
            tameStatus.fontSizeMin = 12f;
            tameStatus.fontSizeMax = 15f;

            GameObject sweetRing = new GameObject("SweetRing");
            sweetRing.transform.SetParent(modal.transform, false);
            RectTransform sweetRect = sweetRing.AddComponent<RectTransform>();
            sweetRect.anchoredPosition = Vector2.zero;
            sweetRect.sizeDelta = new Vector2(124f, 124f);
            Image sweetImg = sweetRing.AddComponent<Image>();
            sweetImg.sprite = SaveRingSpriteAsset("SweetRing", new Color(0.22f, 0.86f, 0.45f, 0.92f), 0.36f, 0.48f);
            sweetImg.raycastTarget = false;

            GameObject shrinkRing = new GameObject("ShrinkingRing");
            shrinkRing.transform.SetParent(modal.transform, false);
            RectTransform shrinkRect = shrinkRing.AddComponent<RectTransform>();
            shrinkRect.anchoredPosition = Vector2.zero;
            shrinkRect.sizeDelta = new Vector2(124f, 124f);
            Image shrinkImg = shrinkRing.AddComponent<Image>();
            shrinkImg.sprite = SaveRingSpriteAsset("ShrinkingRing", Color.white, 0.42f, 0.48f);
            shrinkImg.raycastTarget = false;

            TextMeshProUGUI popupTxt = CreateText(modal.transform, "TamePopupText", "", 26f, new Vector2(0f, 118f), new Vector2(460f, 44f), FontStyles.Bold, new Color(1f, 0.90f, 0.30f, 1f));
            popupTxt.textWrappingMode = TextWrappingModes.NoWrap;
            Shadow popupSh = popupTxt.gameObject.AddComponent<Shadow>();
            popupSh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            popupSh.effectDistance = new Vector2(2f, -2f);
            popupTxt.gameObject.SetActive(false);

            GameObject hintPill = CreateBox(modal.transform, "TameHintPill", Vector2.zero, new Vector2(500f, 40f), new Color(0.06f, 0.09f, 0.15f, 0.94f));
            RectTransform hintRect = hintPill.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.5f, 0f);
            hintRect.anchorMax = new Vector2(0.5f, 0f);
            hintRect.pivot = new Vector2(0.5f, 0f);
            hintRect.anchoredPosition = new Vector2(0f, 28f);
            AddOutline(hintPill, new Color(0.96f, 0.76f, 0.24f, 0.85f), 1.4f);
            CreateText(hintPill.transform, "HintTxt", "[SPACE / Click] Siluin ng Lambat   •   [ESC] Kanselahin", 14, Vector2.zero, new Vector2(480f, 28f), FontStyles.Bold, Color.white);

            Button snapBtn = CreateButton(modal.transform, "SnapBtn", "", new Vector2(0f, -9999f), Vector2.zero, Color.clear);
            Button cancelBtn = CreateButton(modal.transform, "CancelBtn", "", new Vector2(0f, -9999f), Vector2.zero, Color.clear);
            modal.SetActive(false);

            SteadyHandCatchUI ui = canvasObj.AddComponent<SteadyHandCatchUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("playerTransform").objectReferenceValue = playerTransform;
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            so.FindProperty("backpackManager").objectReferenceValue = backpackManager;
            so.FindProperty("posporoManager").objectReferenceValue = posporoMgr;
            so.FindProperty("spiderIndicatorPanel").objectReferenceValue = indicator;
            so.FindProperty("spiderArrowRect").objectReferenceValue = arrowRect;
            so.FindProperty("spiderIndicatorText").objectReferenceValue = indText;
            so.FindProperty("tamePromptPanel").objectReferenceValue = prompt;
            so.FindProperty("tamePromptText").objectReferenceValue = promptTxt;
            so.FindProperty("catchModal").objectReferenceValue = modal;
            so.FindProperty("catchTitleText").objectReferenceValue = title;
            so.FindProperty("tameStatusText").objectReferenceValue = tameStatus;
            so.FindProperty("resistanceFillImage").objectReferenceValue = resBar;
            so.FindProperty("resistancePercentText").objectReferenceValue = resPctTxt;
            so.FindProperty("playerMiniHpFill").objectReferenceValue = miniHpBar;
            so.FindProperty("playerMiniHpText").objectReferenceValue = miniHpTxt;
            so.FindProperty("damageFlashOverlay").objectReferenceValue = flashImg;
            so.FindProperty("sweetRingImage").objectReferenceValue = sweetImg;
            so.FindProperty("shrinkingRingRect").objectReferenceValue = shrinkRect;
            so.FindProperty("snapButton").objectReferenceValue = snapBtn;
            so.FindProperty("cancelButton").objectReferenceValue = cancelBtn;
            so.ApplyModifiedProperties();

            return ui;
        }

        private static TingtingDuelManager CreateDuelUI(
            GameObject canvasObj,
            PlayerController playerController,
            Camera playerCamera,
            GameplayHudController gameplayHud,
            PosporoManager posporoMgr,
            GameObject stageRoot,
            Camera duelCam,
            Transform pAnchor,
            Transform rAnchor)
        {
            Sprite circleSprite = SaveCircleSpriteAsset("DuelCircleBase", Color.white);
            Sprite ringSprite = SaveRingSpriteAsset("DuelOrbRing", Color.white, 0.43f, 0.495f);
            Sprite glowSprite = HudIconFactory.GetGlowRingSprite();

            GameObject duelHud = new GameObject("DuelHudPanel");
            duelHud.transform.SetParent(canvasObj.transform, false);
            RectTransform hudRect = duelHud.AddComponent<RectTransform>();
            hudRect.anchorMin = Vector2.zero;
            hudRect.anchorMax = Vector2.one;
            hudRect.offsetMin = Vector2.zero;
            hudRect.offsetMax = Vector2.zero;

            GameObject duelMarker = new GameObject("DuelHudV2");
            duelMarker.transform.SetParent(duelHud.transform, false);

            // Player Fighter Card (Top-Left Dark Obsidian)
            GameObject pCard = CreateBox(duelHud.transform, "PlayerFighterCard", Vector2.zero, new Vector2(420f, 112f), new Color(0.05f, 0.08f, 0.14f, 0.94f));
            RectTransform pRect = pCard.GetComponent<RectTransform>();
            pRect.anchorMin = new Vector2(0f, 1f);
            pRect.anchorMax = new Vector2(0f, 1f);
            pRect.pivot = new Vector2(0f, 1f);
            pRect.anchoredPosition = new Vector2(24f, -18f);
            AddOutline(pCard, new Color(0.24f, 0.90f, 0.56f, 0.90f), 1.8f);
            CreateBox(pCard.transform, "TopAccentBar", new Vector2(0f, 54f), new Vector2(420f, 4f), new Color(0.24f, 0.90f, 0.56f, 1f)).GetComponent<Image>().raycastTarget = false;
            TextMeshProUGUI pName = CreateText(pCard.transform, "Name", "Iyong Gagamba", 17f, new Vector2(0f, 33f), new Vector2(388f, 26f), FontStyles.Bold, new Color(0.58f, 1.0f, 0.80f, 1f));
            pName.textWrappingMode = TextWrappingModes.NoWrap;
            pName.enableAutoSizing = true;
            pName.fontSizeMin = 12f;
            pName.fontSizeMax = 17f;
            (Image pHp, Image pHpTrail, TextMeshProUGUI pHpTxt) = CreateDuelBar(pCard.transform, "HpBar", new Vector2(0f, 3f), new Vector2(380f, 22f), new Color(0.18f, 0.82f, 0.46f, 1f), true, "BUHAY 100 / 100", 12f);
            (Image pGrip, Image _, TextMeshProUGUI pGripTxt) = CreateDuelBar(pCard.transform, "GripBar", new Vector2(0f, -25f), new Vector2(380f, 14f), new Color(0.24f, 0.68f, 0.98f, 1f), false, "KAPIT 100 / 100", 10.5f);

            // Rival Fighter Card (Top-Right Dark Obsidian)
            GameObject rCard = CreateBox(duelHud.transform, "RivalFighterCard", Vector2.zero, new Vector2(420f, 112f), new Color(0.05f, 0.08f, 0.14f, 0.94f));
            RectTransform rRect = rCard.GetComponent<RectTransform>();
            rRect.anchorMin = new Vector2(1f, 1f);
            rRect.anchorMax = new Vector2(1f, 1f);
            rRect.pivot = new Vector2(1f, 1f);
            rRect.anchoredPosition = new Vector2(-24f, -18f);
            AddOutline(rCard, new Color(0.95f, 0.30f, 0.36f, 0.90f), 1.8f);
            CreateBox(rCard.transform, "TopAccentBar", new Vector2(0f, 54f), new Vector2(420f, 4f), new Color(0.95f, 0.30f, 0.36f, 1f)).GetComponent<Image>().raycastTarget = false;
            TextMeshProUGUI rName = CreateText(rCard.transform, "Name", "Kalabang Gagamba", 17f, new Vector2(0f, 33f), new Vector2(388f, 26f), FontStyles.Bold, new Color(1.0f, 0.68f, 0.72f, 1f));
            rName.textWrappingMode = TextWrappingModes.NoWrap;
            rName.enableAutoSizing = true;
            rName.fontSizeMin = 12f;
            rName.fontSizeMax = 17f;
            (Image rHp, Image rHpTrail, TextMeshProUGUI rHpTxt) = CreateDuelBar(rCard.transform, "HpBar", new Vector2(0f, 3f), new Vector2(380f, 22f), new Color(0.92f, 0.26f, 0.32f, 1f), true, "BUHAY 100 / 100", 12f);
            (Image rGrip, Image __, TextMeshProUGUI rGripTxt) = CreateDuelBar(rCard.transform, "GripBar", new Vector2(0f, -25f), new Vector2(380f, 14f), new Color(0.24f, 0.68f, 0.98f, 1f), false, "KAPIT 100 / 100", 10.5f);

            // Top-Center Circular VS Badge
            GameObject vsBadge = new GameObject("VsBadge");
            vsBadge.transform.SetParent(duelHud.transform, false);
            RectTransform vsRect = vsBadge.AddComponent<RectTransform>();
            vsRect.anchorMin = new Vector2(0.5f, 1f);
            vsRect.anchorMax = new Vector2(0.5f, 1f);
            vsRect.pivot = new Vector2(0.5f, 1f);
            vsRect.anchoredPosition = new Vector2(0f, -24f);
            vsRect.sizeDelta = new Vector2(64f, 64f);
            Image vsBgImg = vsBadge.AddComponent<Image>();
            vsBgImg.sprite = circleSprite;
            vsBgImg.color = new Color(0.05f, 0.08f, 0.14f, 0.95f);
            vsBgImg.raycastTarget = false;
            GameObject vsRingObj = new GameObject("InnerRing");
            vsRingObj.transform.SetParent(vsBadge.transform, false);
            RectTransform vsRingR = vsRingObj.AddComponent<RectTransform>();
            vsRingR.anchorMin = Vector2.zero;
            vsRingR.anchorMax = Vector2.one;
            vsRingR.offsetMin = new Vector2(-3f, -3f);
            vsRingR.offsetMax = new Vector2(3f, 3f);
            Image vsRingImg = vsRingObj.AddComponent<Image>();
            vsRingImg.sprite = ringSprite;
            vsRingImg.color = new Color(0.98f, 0.78f, 0.24f, 0.92f);
            vsRingImg.raycastTarget = false;
            CreateText(vsBadge.transform, "VsTxt", "VS", 22f, Vector2.zero, new Vector2(54f, 36f), FontStyles.Bold, new Color(1f, 0.86f, 0.34f, 1f)).raycastTarget = false;

            // Floating Center Impact Popup
            TextMeshProUGUI impactTxt = CreateText(duelHud.transform, "DuelImpactText", "", 30f, new Vector2(0f, 125f), new Vector2(560f, 52f), FontStyles.Bold, new Color(1f, 0.90f, 0.34f, 1f));
            impactTxt.textWrappingMode = TextWrappingModes.NoWrap;
            impactTxt.raycastTarget = false;
            Shadow impSh = impactTxt.gameObject.AddComponent<Shadow>();
            impSh.effectColor = new Color(0f, 0f, 0f, 0.92f);
            impSh.effectDistance = new Vector2(2f, -2f);
            impactTxt.gameObject.SetActive(false);

            // Bottom Circular Skill Controls Deck
            GameObject bottom = CreateBox(duelHud.transform, "DuelBottomControls", Vector2.zero, new Vector2(660f, 196f), new Color(0.05f, 0.08f, 0.14f, 0.93f));
            RectTransform botRect = bottom.GetComponent<RectTransform>();
            botRect.anchorMin = new Vector2(0.5f, 0f);
            botRect.anchorMax = new Vector2(0.5f, 0f);
            botRect.pivot = new Vector2(0.5f, 0f);
            botRect.anchoredPosition = new Vector2(0f, 18f);
            AddOutline(bottom, new Color(0.96f, 0.76f, 0.24f, 0.86f), 1.6f);
            CreateBox(bottom.transform, "TopAccentBar", new Vector2(0f, 96f), new Vector2(660f, 4f), new Color(0.96f, 0.76f, 0.24f, 1f)).GetComponent<Image>().raycastTarget = false;

            TextMeshProUGUI log = CreateText(bottom.transform, "CombatLog", "Laban sa Tingting!", 15f, new Vector2(0f, 75f), new Vector2(620f, 24f), FontStyles.Bold, Color.white);
            log.textWrappingMode = TextWrappingModes.NoWrap;
            log.enableAutoSizing = true;
            log.fontSizeMin = 12f;
            log.fontSizeMax = 15.5f;

            GameObject balTrack = CreateBox(bottom.transform, "BalanceTrack", new Vector2(0f, 46f), new Vector2(460f, 14f), new Color(0.09f, 0.12f, 0.18f, 1f));
            AddOutline(balTrack, new Color(0.28f, 0.36f, 0.48f, 0.80f), 1f);
            CreateBox(balTrack.transform, "SafeZone", Vector2.zero, new Vector2(148f, 14f), new Color(0.18f, 0.84f, 0.48f, 0.68f)).GetComponent<Image>().raycastTarget = false;
            GameObject pinObj = CreateBox(balTrack.transform, "BalancePin", Vector2.zero, new Vector2(10f, 22f), new Color(1f, 0.86f, 0.24f, 1f));

            (Button strikeBtn, DuelSkillOrb strikeOrb) = CreateDuelSkillOrb(
                bottom.transform, "StrikeBtn", "HATAW", "[J]",
                new Vector2(-216f, -22f),
                SaveIconAsset("Icon_SkillStrike", HudIconFactory.CreateSkillStrike),
                circleSprite, ringSprite, glowSprite,
                new Color(0.08f, 0.28f, 0.19f, 1f),
                new Color(0.20f, 0.88f, 0.52f, 1f));

            (Button sapotBtn, DuelSkillOrb sapotOrb) = CreateDuelSkillOrb(
                bottom.transform, "SapotBtn", "SAPOT", "[K]",
                new Vector2(-72f, -22f),
                SaveIconAsset("Icon_SkillWeb", HudIconFactory.CreateSkillWeb),
                circleSprite, ringSprite, glowSprite,
                new Color(0.08f, 0.22f, 0.36f, 1f),
                new Color(0.28f, 0.78f, 1.0f, 1f));

            (Button kapitBtn, DuelSkillOrb kapitOrb) = CreateDuelSkillOrb(
                bottom.transform, "KapitBtn", "KAPIT", "[L]",
                new Vector2(72f, -22f),
                SaveIconAsset("Icon_SkillShield", HudIconFactory.CreateSkillShield),
                circleSprite, ringSprite, glowSprite,
                new Color(0.28f, 0.10f, 0.32f, 1f),
                new Color(0.86f, 0.38f, 0.96f, 1f));

            (Button coaxBtn, DuelSkillOrb coaxOrb) = CreateDuelSkillOrb(
                bottom.transform, "CoaxBtn", "BALANSE", "[A/D]",
                new Vector2(216f, -22f),
                SaveIconAsset("Icon_SkillBalance", HudIconFactory.CreateSkillBalance),
                circleSprite, ringSprite, glowSprite,
                new Color(0.32f, 0.22f, 0.06f, 1f),
                new Color(1.0f, 0.80f, 0.24f, 1f));

            duelHud.SetActive(false);

            GameObject resModal = CreateBox(canvasObj.transform, "DuelResultModal", Vector2.zero, new Vector2(500f, 300f), new Color(0.05f, 0.08f, 0.14f, 0.98f));
            AddOutline(resModal, new Color(0.96f, 0.76f, 0.24f, 0.90f), 1.8f);
            CreateBox(resModal.transform, "TopAccentBar", new Vector2(0f, 147f), new Vector2(500f, 6f), new Color(0.96f, 0.76f, 0.24f, 1f)).GetComponent<Image>().raycastTarget = false;
            TextMeshProUGUI resTitle = CreateText(resModal.transform, "Title", "PANALO!", 30, new Vector2(0f, 84f), new Vector2(450f, 44f), FontStyles.Bold, new Color(0.98f, 0.84f, 0.38f, 1f));
            TextMeshProUGUI resBody = CreateText(resModal.transform, "Body", "", 16, new Vector2(0f, 4f), new Vector2(436f, 92f), FontStyles.Normal, new Color(0.88f, 0.93f, 0.99f, 1f));
            Button resOk = CreateButton(resModal.transform, "OkBtn", "BALIK SA MAPA", new Vector2(0f, -94f), new Vector2(248f, 48f), new Color(0.16f, 0.64f, 0.36f, 1f));
            AddOutline(resOk.gameObject, new Color(0.45f, 0.96f, 0.68f, 0.55f), 1.2f);
            resModal.SetActive(false);

            TingtingDuelManager dm = canvasObj.AddComponent<TingtingDuelManager>();
            SerializedObject so = new SerializedObject(dm);
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("playerCamera").objectReferenceValue = playerCamera;
            so.FindProperty("gameplayHud").objectReferenceValue = gameplayHud;
            so.FindProperty("posporoManager").objectReferenceValue = posporoMgr;
            so.FindProperty("duelStageRoot").objectReferenceValue = stageRoot;
            so.FindProperty("duelCamera").objectReferenceValue = duelCam;
            so.FindProperty("playerSpiderAnchor").objectReferenceValue = pAnchor;
            so.FindProperty("rivalSpiderAnchor").objectReferenceValue = rAnchor;
            so.FindProperty("duelHudPanel").objectReferenceValue = duelHud;
            so.FindProperty("playerNameText").objectReferenceValue = pName;
            so.FindProperty("playerHpFill").objectReferenceValue = pHp;
            so.FindProperty("playerHpTrail").objectReferenceValue = pHpTrail;
            so.FindProperty("playerHpText").objectReferenceValue = pHpTxt;
            so.FindProperty("playerGripFill").objectReferenceValue = pGrip;
            so.FindProperty("playerGripText").objectReferenceValue = pGripTxt;
            so.FindProperty("rivalNameText").objectReferenceValue = rName;
            so.FindProperty("rivalHpFill").objectReferenceValue = rHp;
            so.FindProperty("rivalHpTrail").objectReferenceValue = rHpTrail;
            so.FindProperty("rivalHpText").objectReferenceValue = rHpTxt;
            so.FindProperty("rivalGripFill").objectReferenceValue = rGrip;
            so.FindProperty("rivalGripText").objectReferenceValue = rGripTxt;
            so.FindProperty("playerFighterCard").objectReferenceValue = pRect;
            so.FindProperty("rivalFighterCard").objectReferenceValue = rRect;
            so.FindProperty("vsBadgeRect").objectReferenceValue = vsRect;
            so.FindProperty("impactPopupText").objectReferenceValue = impactTxt;
            so.FindProperty("balancePin").objectReferenceValue = pinObj.GetComponent<RectTransform>();
            so.FindProperty("combatLogText").objectReferenceValue = log;
            so.FindProperty("strikeButton").objectReferenceValue = strikeBtn;
            so.FindProperty("sapotButton").objectReferenceValue = sapotBtn;
            so.FindProperty("kapitButton").objectReferenceValue = kapitBtn;
            so.FindProperty("coaxButton").objectReferenceValue = coaxBtn;
            so.FindProperty("strikeOrb").objectReferenceValue = strikeOrb;
            so.FindProperty("sapotOrb").objectReferenceValue = sapotOrb;
            so.FindProperty("kapitOrb").objectReferenceValue = kapitOrb;
            so.FindProperty("coaxOrb").objectReferenceValue = coaxOrb;
            so.FindProperty("resultModal").objectReferenceValue = resModal;
            so.FindProperty("resultTitleText").objectReferenceValue = resTitle;
            so.FindProperty("resultBodyText").objectReferenceValue = resBody;
            so.FindProperty("resultOkButton").objectReferenceValue = resOk;
            so.ApplyModifiedProperties();

            return dm;
        }

        private static (Image fillImg, Image trailImg, TextMeshProUGUI labelTxt) CreateDuelBar(
            Transform parent, string name, Vector2 pos, Vector2 size, Color fillCol, bool withTrail, string initialText, float fontSize)
        {
            GameObject bg = CreateBox(parent, name + "_Bg", pos, size, new Color(0.03f, 0.05f, 0.08f, 1f));
            bg.GetComponent<Image>().raycastTarget = false;
            AddOutline(bg, new Color(0.24f, 0.30f, 0.42f, 0.72f), 1f);

            Image trailImg = null;
            if (withTrail)
            {
                GameObject trailObj = CreateBox(bg.transform, "HpTrail", Vector2.zero, size, new Color(1f, 0.88f, 0.45f, 0.88f));
                RectTransform tRect = trailObj.GetComponent<RectTransform>();
                tRect.anchorMin = Vector2.zero;
                tRect.anchorMax = Vector2.one;
                tRect.offsetMin = Vector2.zero;
                tRect.offsetMax = Vector2.zero;
                trailImg = trailObj.GetComponent<Image>();
                trailImg.raycastTarget = false;
            }

            GameObject fillObj = CreateBox(bg.transform, name, Vector2.zero, size, fillCol);
            RectTransform fRect = fillObj.GetComponent<RectTransform>();
            fRect.anchorMin = Vector2.zero;
            fRect.anchorMax = Vector2.one;
            fRect.offsetMin = Vector2.zero;
            fRect.offsetMax = Vector2.zero;
            Image fillImg = fillObj.GetComponent<Image>();
            fillImg.raycastTarget = false;

            TextMeshProUGUI txt = CreateText(bg.transform, name + "_Label", initialText, fontSize, Vector2.zero, size - new Vector2(12f, 0f), FontStyles.Bold, Color.white);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            txt.raycastTarget = false;
            return (fillImg, trailImg, txt);
        }

        private static (Button, DuelSkillOrb) CreateDuelSkillOrb(
            Transform parent,
            string objName,
            string skillTitle,
            string keyLabel,
            Vector2 pos,
            Sprite iconSprite,
            Sprite circleSprite,
            Sprite ringSprite,
            Sprite glowSprite,
            Color bodyColor,
            Color accentColor)
        {
            GameObject container = new GameObject(objName);
            container.transform.SetParent(parent, false);
            RectTransform cRect = container.AddComponent<RectTransform>();
            cRect.anchoredPosition = pos;
            cRect.sizeDelta = new Vector2(96f, 96f);

            // Outer soft glow
            GameObject glowObj = new GameObject("OuterGlow");
            glowObj.transform.SetParent(container.transform, false);
            RectTransform gRect = glowObj.AddComponent<RectTransform>();
            gRect.sizeDelta = new Vector2(114f, 114f);
            Image gImg = glowObj.AddComponent<Image>();
            gImg.sprite = glowSprite;
            gImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.44f);
            gImg.raycastTarget = false;

            // Circular clickable body
            GameObject bodyObj = new GameObject("OrbBody");
            bodyObj.transform.SetParent(container.transform, false);
            RectTransform bRect = bodyObj.AddComponent<RectTransform>();
            bRect.sizeDelta = new Vector2(82f, 82f);
            Image bImg = bodyObj.AddComponent<Image>();
            bImg.sprite = circleSprite;
            bImg.color = bodyColor;
            Button btn = bodyObj.AddComponent<Button>();
            btn.targetGraphic = bImg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
            cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            btn.colors = cb;

            // Spinning Accent Ring
            GameObject ringObj = new GameObject("InnerRing");
            ringObj.transform.SetParent(container.transform, false);
            RectTransform rRect = ringObj.AddComponent<RectTransform>();
            rRect.sizeDelta = new Vector2(88f, 88f);
            Image rImg = ringObj.AddComponent<Image>();
            rImg.sprite = ringSprite;
            rImg.color = accentColor;
            rImg.raycastTarget = false;

            // Skill Icon
            GameObject iconObj = new GameObject("SkillIcon");
            iconObj.transform.SetParent(container.transform, false);
            RectTransform iRect = iconObj.AddComponent<RectTransform>();
            iRect.sizeDelta = new Vector2(44f, 44f);
            Image iImg = iconObj.AddComponent<Image>();
            iImg.sprite = iconSprite;
            iImg.preserveAspect = true;
            iImg.raycastTarget = false;

            // Radial 360 Cooldown Overlay
            GameObject cdObj = new GameObject("CooldownOverlay");
            cdObj.transform.SetParent(container.transform, false);
            RectTransform cdRect = cdObj.AddComponent<RectTransform>();
            cdRect.sizeDelta = new Vector2(82f, 82f);
            Image cdImg = cdObj.AddComponent<Image>();
            cdImg.sprite = circleSprite;
            cdImg.color = new Color(0.02f, 0.04f, 0.08f, 0.78f);
            cdImg.type = Image.Type.Filled;
            cdImg.fillMethod = Image.FillMethod.Radial360;
            cdImg.fillOrigin = (int)Image.Origin360.Top;
            cdImg.fillClockwise = false;
            cdImg.fillAmount = 0f;
            cdImg.raycastTarget = false;
            cdObj.SetActive(false);

            // Radial 360 Cooldown Progress Rim
            GameObject cdRingObj = new GameObject("CooldownRing");
            cdRingObj.transform.SetParent(container.transform, false);
            RectTransform crRect = cdRingObj.AddComponent<RectTransform>();
            crRect.sizeDelta = new Vector2(90f, 90f);
            Image crImg = cdRingObj.AddComponent<Image>();
            crImg.sprite = ringSprite;
            crImg.color = new Color(1f, 0.88f, 0.42f, 0.92f);
            crImg.type = Image.Type.Filled;
            crImg.fillMethod = Image.FillMethod.Radial360;
            crImg.fillOrigin = (int)Image.Origin360.Top;
            crImg.fillClockwise = false;
            crImg.fillAmount = 0f;
            crImg.raycastTarget = false;
            cdRingObj.SetActive(false);

            // Cooldown Countdown Number
            TextMeshProUGUI cdTxt = CreateText(container.transform, "CooldownText", "0.0", 22f, Vector2.zero, new Vector2(68f, 36f), FontStyles.Bold, Color.white);
            cdTxt.raycastTarget = false;
            cdTxt.gameObject.SetActive(false);

            // Ready Shockwave Ring
            GameObject readyObj = new GameObject("ReadyFlashRing");
            readyObj.transform.SetParent(container.transform, false);
            RectTransform rfRect = readyObj.AddComponent<RectTransform>();
            rfRect.sizeDelta = new Vector2(88f, 88f);
            Image rfImg = readyObj.AddComponent<Image>();
            rfImg.sprite = ringSprite;
            rfImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0f);
            rfImg.raycastTarget = false;

            // Keycap Badge (bottom-right of circle)
            GameObject keyBadge = CreateBox(container.transform, "KeyBadge", new Vector2(28f, -28f), new Vector2(44f, 20f), new Color(0.05f, 0.08f, 0.14f, 0.98f));
            keyBadge.GetComponent<Image>().raycastTarget = false;
            AddOutline(keyBadge, accentColor, 1.1f);
            TextMeshProUGUI keyTxt = CreateText(keyBadge.transform, "KeyTxt", keyLabel, 11f, Vector2.zero, new Vector2(40f, 16f), FontStyles.Bold, Color.white);
            keyTxt.raycastTarget = false;

            // Skill Name under Orb
            TextMeshProUGUI titleTxt = CreateText(container.transform, "SkillName", skillTitle, 12.5f, new Vector2(0f, -54f), new Vector2(104f, 20f), FontStyles.Bold, Color.Lerp(accentColor, Color.white, 0.55f));
            titleTxt.raycastTarget = false;

            DuelSkillOrb orb = container.AddComponent<DuelSkillOrb>();
            orb.ConfigureColors(accentColor, accentColor);
            return (btn, orb);
        }

        private static Sprite SaveCircleSpriteAsset(string circleName, Color col)
        {
            const string folder = "Assets/_Project/Sprites/Gagamba";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{circleName}.png";

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            float r = size * 0.485f;
            float cx = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cx;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(r + 0.6f - d);
                    px[y * size + x] = new Color(col.r, col.g, col.b, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void ConfigureNpcChallengers(GameObject npcsRoot, GameObject canvasObj, NpcInteractionManager npcMgr, TingtingDuelManager duelMgr, PosporoManager posporoMgr)
        {
            var pool = new (SpiderSpeciesId sp, int lvl, int reward)[]
            {
                (SpiderSpeciesId.Bahay, 1, 20),
                (SpiderSpeciesId.Talbos, 2, 26),
                (SpiderSpeciesId.Gumamela, 3, 32),
                (SpiderSpeciesId.Kuryente, 4, 38),
                (SpiderSpeciesId.Bato, 4, 42),
                (SpiderSpeciesId.Hari, 5, 65)
            };

            NpcDialogue[] dialogues = npcsRoot.GetComponentsInChildren<NpcDialogue>();
            GameObject playerObj = GameObject.Find("Player");
            Transform playerTr = playerObj != null ? playerObj.transform : null;
            int idx = 0;
            foreach (NpcDialogue d in dialogues)
            {
                if (d == null) continue;

                NpcOverheadBubble bubble = d.gameObject.GetComponent<NpcOverheadBubble>();
                if (bubble == null) bubble = d.gameObject.AddComponent<NpcOverheadBubble>();
                if (d.IsMerchant)
                {
                    bubble.Configure(new[]
                    {
                        $"{d.NpcName}: Libreng Hamog at Patpat!",
                        "Pindutin ang [E] upang bumili!",
                        "Kailangan ng gamot o tulong?"
                    }, playerTr);
                    continue;
                }

                bubble.Configure(new[]
                {
                    $"{d.NpcName}: Laban sa tingting?",
                    "Tara, subukan natin ang Gagamba mo!",
                    "Pindutin ang [E] para hamunin ako!"
                }, playerTr);

                var entry = pool[idx % pool.Length];
                NpcGagambaChallenger ch = d.gameObject.GetComponent<NpcGagambaChallenger>();
                if (ch == null) ch = d.gameObject.AddComponent<NpcGagambaChallenger>();
                ch.Configure(entry.sp, entry.lvl, entry.reward, "Tingnan ang mga puno at damuhan para sa sapot ng Gagamba!");
                idx++;
            }

            Transform dialoguePanel = canvasObj.transform.Find("DialoguePanel");
            if (dialoguePanel != null && npcMgr != null)
            {
                Button duelBtn = CreateButton(dialoguePanel, "DuelChallengeButton", "Hamunin sa Laban ng Tingting!", new Vector2(-135f, -90f), new Vector2(510f, 40f), new Color(0.74f, 0.24f, 0.24f, 1f));
                TextMeshProUGUI duelTxt = duelBtn.GetComponentInChildren<TextMeshProUGUI>();
                duelTxt.fontSize = 15;
                duelTxt.textWrappingMode = TextWrappingModes.NoWrap;
                duelTxt.enableAutoSizing = true;
                duelTxt.fontSizeMin = 11.5f;
                duelTxt.fontSizeMax = 15f;
                duelBtn.gameObject.SetActive(false);

                SerializedObject mgrSo = new SerializedObject(npcMgr);
                mgrSo.FindProperty("duelManager").objectReferenceValue = duelMgr;
                mgrSo.FindProperty("posporoManager").objectReferenceValue = posporoMgr;
                mgrSo.FindProperty("duelChallengeButton").objectReferenceValue = duelBtn;
                mgrSo.FindProperty("duelChallengeButtonText").objectReferenceValue = duelTxt;
                mgrSo.ApplyModifiedProperties();
            }
        }

        private static void SetupSpiderVisualRegistry(GameObject sysMarker)
        {
            string[] prefabPaths =
            {
                "Assets/AntikMisirOrumcegi/Prefabs/Spider_Bronze.prefab",
                "Assets/AntikMisirOrumcegi/Prefabs/Spider_Gold.prefab",
                "Assets/AntikMisirOrumcegi/Prefabs/Spider_Obsidian.prefab",
                "Assets/AntikMisirOrumcegi/Prefabs/Spider_Sand.prefab"
            };
            var prefabs = new GameObject[prefabPaths.Length];
            for (int i = 0; i < prefabPaths.Length; i++)
            {
                prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);
            }

            string[] srcMatPaths =
            {
                "Assets/AntikMisirOrumcegi/Materials/Spider_Bronze.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Sand.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Bronze.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Obsidian.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Obsidian.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Gold.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Obsidian.mat",
                "Assets/AntikMisirOrumcegi/Materials/Spider_Gold.mat"
            };

            const string folder = "Assets/_Project/Materials/Spiders";
            System.IO.Directory.CreateDirectory(folder);
            var speciesMats = new Material[8];
            for (int i = 0; i < 8; i++)
            {
                SpiderSpeciesId id = (SpiderSpeciesId)i;
                SpiderSpeciesData sp = GagambaCatalog.GetSpecies(id);
                string dstPath = $"{folder}/SpiderMat_{id}.mat";
                Material srcMat = AssetDatabase.LoadAssetAtPath<Material>(srcMatPaths[i]);
                Material dstMat = AssetDatabase.LoadAssetAtPath<Material>(dstPath);
                if (dstMat == null && srcMat != null)
                {
                    dstMat = new Material(srcMat);
                    AssetDatabase.CreateAsset(dstMat, dstPath);
                }
                else if (dstMat != null && srcMat != null && dstMat.shader != srcMat.shader)
                {
                    dstMat.shader = srcMat.shader;
                }

                if (dstMat != null)
                {
                    Color tint = Color.Lerp(Color.white, sp.bodyColor, 0.58f);
                    dstMat.SetColor("_BaseColor", tint);
                    dstMat.color = tint;
                    dstMat.EnableKeyword("_EMISSION");
                    dstMat.SetColor("_EmissionColor", sp.auraColor * (sp.isKing ? 1.8f : 0.9f));
                    EditorUtility.SetDirty(dstMat);
                }
                speciesMats[i] = dstMat;
            }
            AssetDatabase.SaveAssets();

            SpiderVisualRegistry reg = sysMarker.AddComponent<SpiderVisualRegistry>();
            SerializedObject so = new SerializedObject(reg);
            AssignArray(so.FindProperty("basePrefabs"), prefabs);
            AssignArray(so.FindProperty("speciesMaterials"), speciesMats);
            so.ApplyModifiedProperties();
        }

        private static Texture2D CreateBanigTexture()
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            Color a = new Color(0.84f, 0.64f, 0.32f);
            Color b = new Color(0.70f, 0.50f, 0.22f);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool check = ((x / 8) + (y / 8)) % 2 == 0;
                    px[y * size + x] = check ? a : b;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        private static Sprite SaveArrowSpriteAsset(string arrowName, Color col)
        {
            const string folder = "Assets/_Project/Sprites/Gagamba";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{arrowName}.png";

            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float t = (y - 8f) / 48f;
                float outerHalfW = (1f - t) * 22f;
                float notchHalfW = y < 20 ? (1f - (y - 8f) / 12f) * 8f : -1f;
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x - 31.5f);
                    bool inside = y >= 8 && y <= 56 && dx <= outerHalfW && dx >= notchHalfW;
                    px[y * size + x] = inside ? col : Color.clear;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Sprite SaveRingSpriteAsset(string ringName, Color col, float innerR, float outerR)
        {
            const string folder = "Assets/_Project/Sprites/Gagamba";
            System.IO.Directory.CreateDirectory(folder);
            string assetPath = $"{folder}/{ringName}.png";

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - size * 0.5f) / size;
                    float dy = (y - size * 0.5f) / size;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    px[y * size + x] = (d >= innerR && d <= outerR) ? col : Color.clear;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            System.IO.File.WriteAllBytes(assetPath, png);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Image CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color fillCol)
        {
            GameObject bg = CreateBox(parent, name + "_Bg", pos, size, new Color(0.05f, 0.06f, 0.10f, 1f));
            GameObject fill = CreateBox(bg.transform, name, Vector2.zero, size, fillCol);
            Image img = fill.GetComponent<Image>();
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            return img;
        }

        private static TextMeshProUGUI AddButtonLeftIcon(Button btn, Sprite icon, float btnWidth = 304f)
        {
            TextMeshProUGUI lbl = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (lbl != null)
            {
                lbl.fontSize = 15f;
                lbl.alignment = TextAlignmentOptions.Left;
                lbl.textWrappingMode = TextWrappingModes.NoWrap;
                lbl.enableAutoSizing = true;
                lbl.fontSizeMin = 12f;
                lbl.fontSizeMax = 15f;
                RectTransform lblRect = lbl.rectTransform;
                lblRect.anchoredPosition = new Vector2(20f, 0f);
                lblRect.sizeDelta = new Vector2(btnWidth - 68f, 40f);
            }

            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(btn.transform, false);
            RectTransform ir = iconObj.AddComponent<RectTransform>();
            ir.anchoredPosition = new Vector2(-(btnWidth * 0.5f - 28f), 0f);
            ir.sizeDelta = new Vector2(30f, 30f);
            Image img = iconObj.AddComponent<Image>();
            img.sprite = icon;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return lbl;
        }

        private static void CreateStatTile(Transform parent, string name, Vector2 pos, Color accentCol, string statLabel, string initialValue)
        {
            GameObject tile = CreateBox(parent, name, pos, new Vector2(176f, 34f), new Color(0.04f, 0.06f, 0.11f, 0.96f));
            tile.GetComponent<Image>().raycastTarget = false;
            AddOutline(tile, new Color(accentCol.r, accentCol.g, accentCol.b, 0.26f), 1f);
            CreateBox(tile.transform, "StatAccent", new Vector2(-84.5f, 0f), new Vector2(4f, 28f), accentCol).GetComponent<Image>().raycastTarget = false;

            TextMeshProUGUI lbl = CreateText(tile.transform, "Label", statLabel, 11f, new Vector2(-34f, 4f), new Vector2(84f, 18f), FontStyles.Bold, new Color(0.68f, 0.76f, 0.88f, 1f));
            lbl.alignment = TextAlignmentOptions.Left;
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            lbl.raycastTarget = false;

            TextMeshProUGUI val = CreateText(tile.transform, "Value", initialValue, 13.5f, new Vector2(40f, 4f), new Vector2(82f, 20f), FontStyles.Bold, Color.white);
            val.alignment = TextAlignmentOptions.Right;
            val.textWrappingMode = TextWrappingModes.NoWrap;
            val.enableAutoSizing = true;
            val.fontSizeMin = 10.5f;
            val.fontSizeMax = 13.5f;
            val.raycastTarget = false;

            GameObject barBg = CreateBox(tile.transform, "StatBar_Bg", new Vector2(3f, -11.5f), new Vector2(160f, 4f), new Color(0.14f, 0.18f, 0.26f, 0.95f));
            barBg.GetComponent<Image>().raycastTarget = false;
            GameObject barFill = new GameObject("StatBarFill");
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform fillRect = barFill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImg = barFill.AddComponent<Image>();
            fillImg.color = accentCol;
            fillImg.raycastTarget = false;
        }

        private static GameObject CreateBox(Transform parent, string name, Vector2 pos, Vector2 size, Color col)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = col;
            return go;
        }

        private static void AddOutline(GameObject go, Color col, float thickness = 1.5f)
        {
            Outline o = go.AddComponent<Outline>();
            o.effectColor = col;
            o.effectDistance = new Vector2(thickness, -thickness);
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, Vector2 pos, Vector2 dims, FontStyles style, Color col)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = dims;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = col;
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = col.r < 0.35f ? new Color(1f, 1f, 1f, 0.14f) : new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(1f, -1f);
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgCol)
        {
            GameObject go = CreateBox(parent, name, pos, size, bgCol);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            TextMeshProUGUI txt = CreateText(go.transform, "Label", label, 16, Vector2.zero, size - new Vector2(10f, 6f), FontStyles.Bold, Color.white);
            txt.raycastTarget = false;
            return btn;
        }

        private static void AssignArray<T>(SerializedProperty prop, T[] items) where T : Object
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static GagambaShopManager CreateShopUI(
            GameObject canvasObj,
            Transform playerTransform,
            PlayerController playerController,
            PosporoManager posporoMgr,
            BackpackManager backpackManager)
        {
            GameObject promptPanel = CreateBox(canvasObj.transform, "ShopPromptPanel", new Vector2(0f, -210f), new Vector2(460f, 48f), new Color(0.08f, 0.10f, 0.14f, 0.82f));
            AddOutline(promptPanel, new Color(1f, 0.82f, 0.40f, 0.82f), 1.2f);
            TextMeshProUGUI promptTxt = CreateText(promptPanel.transform, "PromptTxt", "[E] Buksan ang Tindahan ng Gagamba", 17.5f, Vector2.zero, new Vector2(436f, 38f), FontStyles.Bold, Color.white);
            promptTxt.textWrappingMode = TextWrappingModes.NoWrap;
            promptTxt.enableAutoSizing = true;
            promptTxt.fontSizeMin = 13.5f;
            promptTxt.fontSizeMax = 17.5f;
            promptPanel.SetActive(false);

            GameObject modal = CreateBox(canvasObj.transform, "GagambaShopModal", new Vector2(0f, -12f), new Vector2(780f, 540f), new Color(0.08f, 0.10f, 0.14f, 0.94f));
            AddOutline(modal, new Color(0.95f, 0.78f, 0.36f, 0.88f), 1.6f);

            TextMeshProUGUI titleTxt = CreateText(modal.transform, "ShopTitle", "TINDAHAN NG GAGAMBA", 26f, new Vector2(-90f, 232f), new Vector2(540f, 34f), FontStyles.Bold, new Color(0.98f, 0.82f, 0.36f, 1f));
            titleTxt.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI statsTxt = CreateText(modal.transform, "ShopStatsText", "Barya: 25  •  Posporo: 1/6  •  Lambat Antas 1", 16f, new Vector2(-90f, 200f), new Vector2(540f, 24f), FontStyles.Bold, new Color(0.54f, 0.91f, 0.71f, 1f));
            statsTxt.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI spiderStatusTxt = CreateText(modal.transform, "ActiveSpiderStatusText", "Aktibong Gagamba: Gagambang Bahay (A1)", 14.5f, new Vector2(-90f, 174f), new Vector2(540f, 22f), FontStyles.Normal, new Color(0.88f, 0.92f, 0.97f, 1f));
            spiderStatusTxt.alignment = TextAlignmentOptions.Left;
            spiderStatusTxt.textWrappingMode = TextWrappingModes.NoWrap;
            spiderStatusTxt.enableAutoSizing = true;
            spiderStatusTxt.fontSizeMin = 12f;
            spiderStatusTxt.fontSizeMax = 14.5f;

            Button closeBtn = CreateButton(modal.transform, "CloseBtn", "X", new Vector2(350f, 226f), new Vector2(42f, 42f), new Color(0.60f, 0.20f, 0.22f, 1f));

            CreateBox(modal.transform, "ShopDivider", new Vector2(0f, 152f), new Vector2(728f, 2f), new Color(1f, 1f, 1f, 0.16f));

            (Button hamogBtn, TextMeshProUGUI hamogTxt) = CreateShopItemCard(
                modal.transform,
                "Card_Hamog",
                new Vector2(-182f, 56f),
                SaveIconAsset("Icon_Potion", HudIconFactory.CreatePotion),
                "Libreng Hamog",
                "Ibalik sa 100% ang Buhay at Kapit ng lahat ng gagamba sa Posporo.",
                "HamogBtn",
                "Libreng Hamog • 100% Buhay at Kapit",
                new Color(0.12f, 0.50f, 0.66f, 1f),
                new Color(0.32f, 0.78f, 0.94f, 0.85f));

            (Button stickBtn, TextMeshProUGUI stickTxt) = CreateShopItemCard(
                modal.transform,
                "Card_Stick",
                new Vector2(182f, 56f),
                SaveIconAsset("Icon_Stick", HudIconFactory.CreateCatchNet),
                "Palakasin ang Lambat",
                "Pataasin ang Antas ng Lambat para sa bihira at Haring Gagamba.",
                "StickBtn",
                "Lambat A1 -> A2 • 25 Barya",
                new Color(0.58f, 0.42f, 0.12f, 1f),
                new Color(0.96f, 0.78f, 0.32f, 0.85f));

            (Button expandBtn, TextMeshProUGUI expandTxt) = CreateShopItemCard(
                modal.transform,
                "Card_ExpandBox",
                new Vector2(-182f, -114f),
                SaveIconAsset("Icon_Backpack", HudIconFactory.CreateBackpack),
                "Palakihin ang Posporo",
                "Dagdagan mula 6 hanggang 8 ang lagayan ng iyong mga gagamba.",
                "ExpandBoxBtn",
                "Palakihin ang Kahon • 35 Barya (6->8)",
                new Color(0.22f, 0.42f, 0.72f, 1f),
                new Color(0.45f, 0.72f, 1.0f, 0.85f));

            (Button pulotBtn, TextMeshProUGUI pulotTxt) = CreateShopItemCard(
                modal.transform,
                "Card_Pulot",
                new Vector2(182f, -114f),
                SaveIconAsset("Icon_Heart", HudIconFactory.CreateHeart),
                "Matamis na Pulot",
                "Pakainin ang aktibong gagamba para sa +55 XP at buong lakas.",
                "PulotBtn",
                "Pulot +55 XP • 20 Barya",
                new Color(0.14f, 0.56f, 0.36f, 1f),
                new Color(0.36f, 0.88f, 0.58f, 0.85f));

            CreateText(modal.transform, "ShopHint", "[ESC] Isara ang Tindahan   •   Lumapit sa Tindahan o Tindero upang bumili", 13.5f, new Vector2(0f, -238f), new Vector2(680f, 22f), FontStyles.Normal, new Color(0.73f, 0.77f, 0.83f, 1f));
            modal.SetActive(false);

            GagambaShopManager mgr = canvasObj.AddComponent<GagambaShopManager>();
            SerializedObject so = new SerializedObject(mgr);
            so.FindProperty("playerTransform").objectReferenceValue = playerTransform;
            so.FindProperty("playerController").objectReferenceValue = playerController;
            so.FindProperty("posporoManager").objectReferenceValue = posporoMgr;
            so.FindProperty("backpackManager").objectReferenceValue = backpackManager;
            so.FindProperty("shopPromptPanel").objectReferenceValue = promptPanel;
            so.FindProperty("shopPromptText").objectReferenceValue = promptTxt;
            so.FindProperty("shopModal").objectReferenceValue = modal;
            so.FindProperty("headerStatsText").objectReferenceValue = statsTxt;
            so.FindProperty("activeSpiderStatusText").objectReferenceValue = spiderStatusTxt;
            so.FindProperty("hamogHealButton").objectReferenceValue = hamogBtn;
            so.FindProperty("hamogHealText").objectReferenceValue = hamogTxt;
            so.FindProperty("upgradeStickButton").objectReferenceValue = stickBtn;
            so.FindProperty("upgradeStickText").objectReferenceValue = stickTxt;
            so.FindProperty("expandBoxButton").objectReferenceValue = expandBtn;
            so.FindProperty("expandBoxText").objectReferenceValue = expandTxt;
            so.FindProperty("feedPulotButton").objectReferenceValue = pulotBtn;
            so.FindProperty("feedPulotText").objectReferenceValue = pulotTxt;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.ApplyModifiedProperties();

            return mgr;
        }

        private static (Button, TextMeshProUGUI) CreateShopItemCard(
            Transform parent,
            string cardName,
            Vector2 pos,
            Sprite icon,
            string title,
            string desc,
            string btnName,
            string btnLabel,
            Color btnColor,
            Color accentColor)
        {
            GameObject card = CreateBox(parent, cardName, pos, new Vector2(350f, 156f), new Color(0.08f, 0.11f, 0.18f, 0.98f));
            AddOutline(card, new Color(accentColor.r, accentColor.g, accentColor.b, 0.55f), 1.4f);
            CreateBox(card.transform, "TopAccentBar", new Vector2(0f, 75.5f), new Vector2(350f, 5f), accentColor);

            GameObject iconGlowObj = new GameObject("IconGlow");
            iconGlowObj.transform.SetParent(card.transform, false);
            RectTransform glowRect = iconGlowObj.AddComponent<RectTransform>();
            glowRect.anchoredPosition = new Vector2(-132f, 30f);
            glowRect.sizeDelta = new Vector2(78f, 78f);
            Image glowImg = iconGlowObj.AddComponent<Image>();
            glowImg.sprite = HudIconFactory.GetGlowRingSprite();
            glowImg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.42f);
            glowImg.raycastTarget = false;

            GameObject iconBg = CreateBox(card.transform, "IconBg", new Vector2(-132f, 30f), new Vector2(56f, 56f), new Color(0.04f, 0.06f, 0.11f, 0.96f));
            AddOutline(iconBg, accentColor, 1.2f);

            GameObject iconObj = new GameObject("Icon_ShopItem");
            iconObj.transform.SetParent(iconBg.transform, false);
            RectTransform iconRect = iconObj.AddComponent<RectTransform>();
            iconRect.anchoredPosition = Vector2.zero;
            iconRect.sizeDelta = new Vector2(38f, 38f);
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = icon;
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            TextMeshProUGUI cardTitle = CreateText(card.transform, "Title", title, 17.5f, new Vector2(28f, 48f), new Vector2(246f, 26f), FontStyles.Bold, Color.white);
            cardTitle.alignment = TextAlignmentOptions.Left;
            cardTitle.textWrappingMode = TextWrappingModes.NoWrap;
            cardTitle.enableAutoSizing = true;
            cardTitle.fontSizeMin = 14f;
            cardTitle.fontSizeMax = 17.5f;

            TextMeshProUGUI cardDesc = CreateText(card.transform, "Desc", desc, 13.5f, new Vector2(28f, 14f), new Vector2(246f, 40f), FontStyles.Normal, new Color(0.81f, 0.85f, 0.90f, 1f));
            cardDesc.alignment = TextAlignmentOptions.TopLeft;
            cardDesc.textWrappingMode = TextWrappingModes.Normal;

            Button btn = CreateButton(card.transform, btnName, btnLabel, new Vector2(0f, -46f), new Vector2(322f, 42f), btnColor);
            AddOutline(btn.gameObject, accentColor, 1f);
            TextMeshProUGUI btnTxt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (btnTxt != null)
            {
                btnTxt.fontSize = 14.5f;
                btnTxt.textWrappingMode = TextWrappingModes.NoWrap;
                btnTxt.enableAutoSizing = true;
                btnTxt.fontSizeMin = 11.5f;
                btnTxt.fontSizeMax = 14.5f;
            }
            return (btn, btnTxt);
        }

        private static void SpawnGagambaShopStall(GameObject player)
        {
            GameObject stallPrefab = BuildOrLoadShopStallPrefab();
            if (stallPrefab == null) return;

            (Vector3 spot, Quaternion rot) = FindShopGroundSpot(player);
            GameObject stallObj = PrefabUtility.InstantiatePrefab(stallPrefab) as GameObject;
            if (stallObj == null)
            {
                stallObj = Object.Instantiate(stallPrefab);
            }
            stallObj.name = "GagambaShopStall";
            stallObj.transform.SetPositionAndRotation(spot, rot);
            Undo.RegisterCreatedObjectUndo(stallObj, "Create GagambaShopStall");

            AttachShopkeeperKid(stallObj, player != null ? player.transform : null);
            PruneGrassNearShop(spot, 3.8f);
        }

        private static GameObject BuildOrLoadShopStallPrefab()
        {
            const string folder = "Assets/_Project/Prefabs";
            const string matFolder = "Assets/_Project/Materials/Shop";
            System.IO.Directory.CreateDirectory(folder);
            System.IO.Directory.CreateDirectory(matFolder);

            Material woodDark = CreateShopMaterial(matFolder + "/ShopWoodDark.mat", new Color(0.32f, 0.20f, 0.11f), 0f, 0.25f);
            Material woodWarm = CreateShopMaterial(matFolder + "/ShopWoodWarm.mat", new Color(0.54f, 0.34f, 0.17f), 0f, 0.30f);
            Material counterTopMat = CreateShopMaterial(matFolder + "/ShopCounterTop.mat", new Color(0.68f, 0.48f, 0.27f), 0f, 0.38f);
            Material awningRed = CreateShopMaterial(matFolder + "/ShopAwningRed.mat", new Color(0.76f, 0.20f, 0.16f), 0f, 0.20f);
            Material awningCream = CreateShopMaterial(matFolder + "/ShopAwningCream.mat", new Color(0.92f, 0.85f, 0.68f), 0f, 0.20f);
            Material signBg = CreateShopMaterial(matFolder + "/ShopSignBg.mat", new Color(0.14f, 0.12f, 0.10f), 0f, 0.30f);
            Material goldTrim = CreateShopMaterial(matFolder + "/ShopGoldTrim.mat", new Color(0.92f, 0.72f, 0.20f), 0.35f, 0.55f);
            Material jarGlass = CreateShopMaterial(matFolder + "/ShopGlassJar.mat", new Color(0.76f, 0.90f, 0.94f), 0.1f, 0.85f);
            Material hamogTeal = CreateShopMaterial(matFolder + "/ShopHamogTeal.mat", new Color(0.14f, 0.72f, 0.86f), 0.05f, 0.75f, new Color(0.08f, 0.42f, 0.54f));
            Material pulotGold = CreateShopMaterial(matFolder + "/ShopPulotGold.mat", new Color(0.96f, 0.68f, 0.14f), 0.05f, 0.70f, new Color(0.45f, 0.28f, 0.04f));
            Material lanternGlow = CreateShopMaterial(matFolder + "/ShopLanternGlow.mat", new Color(1.0f, 0.88f, 0.48f), 0f, 0.6f, new Color(1.0f, 0.78f, 0.32f) * 1.8f);
            Material boxRed = CreateShopMaterial(matFolder + "/ShopMatchboxRed.mat", new Color(0.80f, 0.22f, 0.18f), 0f, 0.25f);
            Material boxYellow = CreateShopMaterial(matFolder + "/ShopMatchboxYellow.mat", new Color(0.92f, 0.74f, 0.20f), 0f, 0.25f);
            Material stickMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Stick_Mat.mat");
            if (stickMat == null) stickMat = woodWarm;
            AssetDatabase.SaveAssets();

            GameObject root = new GameObject("GagambaShopStall");

            // Wooden foundation & deck
            CreateShopPart("DeckFoundation", PrimitiveType.Cube, root.transform, new Vector3(0f, -0.10f, -0.10f), Vector3.zero, new Vector3(3.9f, 0.50f, 2.95f), woodDark);
            CreateShopPart("DeckFloor", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.14f, -0.10f), Vector3.zero, new Vector3(3.75f, 0.10f, 2.75f), woodWarm);
            CreateShopPart("FrontStep", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.06f, 1.48f), Vector3.zero, new Vector3(2.4f, 0.14f, 0.48f), woodWarm);

            // Front sales counter
            CreateShopPart("CounterBody", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.62f, 0.76f), Vector3.zero, new Vector3(3.25f, 0.92f, 0.68f), woodWarm);
            CreateShopPart("CounterTop", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.12f, 0.78f), Vector3.zero, new Vector3(3.48f, 0.10f, 0.88f), counterTopMat);
            for (int slat = -2; slat <= 2; slat++)
            {
                CreateShopPart($"CounterSlat_{slat + 2}", PrimitiveType.Cube, root.transform, new Vector3(slat * 0.68f, 0.62f, 1.11f), Vector3.zero, new Vector3(0.08f, 0.86f, 0.05f), woodDark);
            }

            // Back wall, half side walls, & shelves
            CreateShopPart("BackWall", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.35f, -1.28f), Vector3.zero, new Vector3(3.55f, 2.35f, 0.14f), woodWarm);
            CreateShopPart("SideHalfWall_L", PrimitiveType.Cube, root.transform, new Vector3(-1.74f, 0.68f, -0.22f), Vector3.zero, new Vector3(0.12f, 1.04f, 2.05f), woodWarm);
            CreateShopPart("SideHalfWall_R", PrimitiveType.Cube, root.transform, new Vector3(1.74f, 0.68f, -0.22f), Vector3.zero, new Vector3(0.12f, 1.04f, 2.05f), woodWarm);
            CreateShopPart("BackShelf_Lower", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.16f, -1.02f), Vector3.zero, new Vector3(3.18f, 0.08f, 0.36f), counterTopMat);
            CreateShopPart("BackShelf_Upper", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.72f, -1.02f), Vector3.zero, new Vector3(3.18f, 0.08f, 0.36f), counterTopMat);

            // 4 Corner Posts & Roof Frame
            CreateShopPart("Post_FL", PrimitiveType.Cube, root.transform, new Vector3(-1.72f, 1.38f, 0.98f), Vector3.zero, new Vector3(0.18f, 2.48f, 0.18f), woodDark);
            CreateShopPart("Post_FR", PrimitiveType.Cube, root.transform, new Vector3(1.72f, 1.38f, 0.98f), Vector3.zero, new Vector3(0.18f, 2.48f, 0.18f), woodDark);
            CreateShopPart("Post_BL", PrimitiveType.Cube, root.transform, new Vector3(-1.72f, 1.46f, -1.26f), Vector3.zero, new Vector3(0.18f, 2.66f, 0.18f), woodDark);
            CreateShopPart("Post_BR", PrimitiveType.Cube, root.transform, new Vector3(1.72f, 1.46f, -1.26f), Vector3.zero, new Vector3(0.18f, 2.66f, 0.18f), woodDark);
            CreateShopPart("Beam_Front", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.52f, 0.98f), Vector3.zero, new Vector3(3.68f, 0.14f, 0.16f), woodDark);
            CreateShopPart("Beam_Back", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.70f, -1.26f), Vector3.zero, new Vector3(3.68f, 0.14f, 0.16f), woodDark);

            // Slanted Striped Awning Roof
            GameObject roofPivot = new GameObject("AwningRoof");
            roofPivot.transform.SetParent(root.transform, false);
            roofPivot.transform.localPosition = new Vector3(0f, 2.74f, 0.02f);
            roofPivot.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
            const int stripeCount = 7;
            float panelWidth = 4.24f / stripeCount;
            for (int i = 0; i < stripeCount; i++)
            {
                float x = -2.12f + panelWidth * (i + 0.5f);
                Material stripeMat = (i % 2 == 0) ? awningRed : awningCream;
                CreateShopPart($"AwningStripe_{i}", PrimitiveType.Cube, roofPivot.transform, new Vector3(x, 0f, 0f), Vector3.zero, new Vector3(panelWidth * 0.99f, 0.11f, 3.32f), stripeMat);
                CreateShopPart($"AwningValance_{i}", PrimitiveType.Cube, roofPivot.transform, new Vector3(x, -0.14f, 1.62f), Vector3.zero, new Vector3(panelWidth * 0.96f, 0.22f, 0.08f), stripeMat);
            }

            // Overhead Signboard ("TINDAHAN NG GAGAMBA")
            CreateShopPart("SignBoard", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.66f, 1.48f), Vector3.zero, new Vector3(2.85f, 0.56f, 0.10f), signBg);
            CreateShopPart("SignBorder_Top", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.95f, 1.48f), Vector3.zero, new Vector3(2.94f, 0.06f, 0.12f), goldTrim);
            CreateShopPart("SignBorder_Bot", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.37f, 1.48f), Vector3.zero, new Vector3(2.94f, 0.06f, 0.12f), goldTrim);

            GameObject signTextObj = new GameObject("SignText");
            signTextObj.transform.SetParent(root.transform, false);
            signTextObj.transform.localPosition = new Vector3(0f, 2.66f, 1.545f);
            signTextObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro signTmp = signTextObj.AddComponent<TextMeshPro>();
            signTmp.rectTransform.sizeDelta = new Vector2(2.70f, 0.48f);
            signTmp.text = "TINDAHAN NG GAGAMBA";
            signTmp.fontSize = 2.45f;
            signTmp.fontStyle = FontStyles.Bold;
            signTmp.alignment = TextAlignmentOptions.Center;
            signTmp.textWrappingMode = TextWrappingModes.NoWrap;
            signTmp.enableAutoSizing = true;
            signTmp.fontSizeMin = 1.4f;
            signTmp.fontSizeMax = 2.5f;
            signTmp.color = new Color(1.0f, 0.85f, 0.34f, 1f);

            // Merchandise: 4 Spider Display Jars on BackShelf_Upper
            Color[] jarTints =
            {
                new Color(0.24f, 0.88f, 0.44f),
                new Color(1.0f, 0.78f, 0.18f),
                new Color(0.26f, 0.80f, 1.0f),
                new Color(0.95f, 0.32f, 0.36f)
            };
            for (int j = 0; j < jarTints.Length; j++)
            {
                float jx = -1.08f + j * 0.72f;
                Material glowJarMat = CreateShopMaterial($"{matFolder}/ShopJarGlow_{j}.mat", jarTints[j], 0f, 0.5f, jarTints[j] * 1.4f);
                CreateShopPart($"SpiderJar_Glass_{j}", PrimitiveType.Cylinder, root.transform, new Vector3(jx, 1.94f, -1.00f), Vector3.zero, new Vector3(0.24f, 0.18f, 0.24f), jarGlass);
                CreateShopPart($"SpiderJar_Lid_{j}", PrimitiveType.Cylinder, root.transform, new Vector3(jx, 2.13f, -1.00f), Vector3.zero, new Vector3(0.26f, 0.03f, 0.26f), woodDark);
                CreateShopPart($"SpiderJar_Orb_{j}", PrimitiveType.Sphere, root.transform, new Vector3(jx, 1.93f, -1.00f), Vector3.zero, new Vector3(0.11f, 0.10f, 0.11f), glowJarMat);
            }

            // Counter Merchandise: Hamog Dew Bottles (left), Posporo Matchboxes (center), Pulot Honey Jars (right)
            for (int b = 0; b < 3; b++)
            {
                float bx = -1.30f + b * 0.24f;
                CreateShopPart($"HamogBottle_{b}", PrimitiveType.Cylinder, root.transform, new Vector3(bx, 1.32f, 0.82f), Vector3.zero, new Vector3(0.14f, 0.16f, 0.14f), hamogTeal);
                CreateShopPart($"HamogCork_{b}", PrimitiveType.Cylinder, root.transform, new Vector3(bx, 1.49f, 0.82f), Vector3.zero, new Vector3(0.08f, 0.03f, 0.08f), woodDark);
            }

            CreateShopPart("MatchboxStack_1", PrimitiveType.Cube, root.transform, new Vector3(-0.22f, 1.22f, 0.82f), new Vector3(0f, 8f, 0f), new Vector3(0.26f, 0.09f, 0.16f), boxRed);
            CreateShopPart("MatchboxStack_2", PrimitiveType.Cube, root.transform, new Vector3(-0.18f, 1.31f, 0.82f), new Vector3(0f, -12f, 0f), new Vector3(0.26f, 0.09f, 0.16f), boxYellow);
            CreateShopPart("MatchboxStack_3", PrimitiveType.Cube, root.transform, new Vector3(0.12f, 1.22f, 0.80f), new Vector3(0f, 18f, 0f), new Vector3(0.26f, 0.09f, 0.16f), boxRed);

            for (int p = 0; p < 3; p++)
            {
                float px = 0.84f + p * 0.24f;
                CreateShopPart($"PulotJar_{p}", PrimitiveType.Cylinder, root.transform, new Vector3(px, 1.31f, 0.80f), Vector3.zero, new Vector3(0.15f, 0.14f, 0.15f), pulotGold);
                CreateShopPart($"PulotLid_{p}", PrimitiveType.Cylinder, root.transform, new Vector3(px, 1.46f, 0.80f), Vector3.zero, new Vector3(0.16f, 0.03f, 0.16f), goldTrim);
            }

            // Wooden Stick (Patpat) Bucket on lower shelf / front right corner
            CreateShopPart("PatpatBucket", PrimitiveType.Cylinder, root.transform, new Vector3(1.50f, 0.42f, 1.18f), Vector3.zero, new Vector3(0.42f, 0.24f, 0.42f), woodDark);
            for (int st = 0; st < 5; st++)
            {
                float tiltZ = -12f + st * 6f;
                float tiltX = (st % 2 == 0 ? 8f : -8f);
                CreateShopPart($"DisplayPatpat_{st}", PrimitiveType.Cylinder, root.transform, new Vector3(1.50f + (st - 2) * 0.04f, 0.80f, 1.18f), new Vector3(tiltX, 0f, tiltZ), new Vector3(0.035f, 0.46f, 0.035f), stickMat);
            }

            // Hanging Lantern + Warm Point Light
            GameObject lanternPivot = new GameObject("HangingLantern");
            lanternPivot.transform.SetParent(root.transform, false);
            lanternPivot.transform.localPosition = new Vector3(-1.46f, 2.46f, 1.30f);
            CreateShopPart("LanternChain", PrimitiveType.Cylinder, lanternPivot.transform, new Vector3(0f, -0.14f, 0f), Vector3.zero, new Vector3(0.03f, 0.14f, 0.03f), woodDark);
            CreateShopPart("LanternCap", PrimitiveType.Cylinder, lanternPivot.transform, new Vector3(0f, -0.28f, 0f), Vector3.zero, new Vector3(0.22f, 0.04f, 0.22f), woodDark);
            CreateShopPart("LanternBulb", PrimitiveType.Sphere, lanternPivot.transform, new Vector3(0f, -0.42f, 0f), Vector3.zero, new Vector3(0.22f, 0.26f, 0.22f), lanternGlow);
            GameObject lightObj = new GameObject("LanternLight");
            lightObj.transform.SetParent(lanternPivot.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, -0.48f, 0.12f);
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.82f, 0.45f);
            l.range = 9.5f;
            l.intensity = 2.4f;

            // Interaction & NPC anchors + Shopkeeper Standpoint
            GameObject shopkeeperAnchor = new GameObject("ShopkeeperAnchor");
            shopkeeperAnchor.transform.SetParent(root.transform, false);
            shopkeeperAnchor.transform.localPosition = new Vector3(0f, 0.19f, -0.36f);

            GameObject interactAnchor = new GameObject("InteractAnchor");
            interactAnchor.transform.SetParent(root.transform, false);
            interactAnchor.transform.localPosition = new Vector3(0f, 0.9f, 1.58f);

            GameObject visitAnchor = new GameObject("NpcVisitAnchor");
            visitAnchor.transform.SetParent(root.transform, false);
            visitAnchor.transform.localPosition = new Vector3(0f, 0.1f, 2.65f);

            BoxCollider rootCol = root.AddComponent<BoxCollider>();
            rootCol.center = new Vector3(0f, 1.32f, -0.10f);
            rootCol.size = new Vector3(3.85f, 2.60f, 2.65f);

            GagambaShopStall stallComp = root.AddComponent<GagambaShopStall>();
            SerializedObject stallSo = new SerializedObject(stallComp);
            stallSo.FindProperty("shopName").stringValue = "Tindahan ng Gagamba";
            stallSo.FindProperty("interactRange").floatValue = 4.6f;
            stallSo.FindProperty("interactAnchor").objectReferenceValue = interactAnchor.transform;
            stallSo.FindProperty("npcVisitAnchor").objectReferenceValue = visitAnchor.transform;
            stallSo.FindProperty("shopkeeperTransform").objectReferenceValue = shopkeeperAnchor.transform;
            stallSo.FindProperty("lanternTransform").objectReferenceValue = lanternPivot.transform;
            stallSo.FindProperty("lanternLight").objectReferenceValue = l;
            stallSo.ApplyModifiedProperties();

            string prefabPath = folder + "/GagambaShopStall.prefab";
            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return savedPrefab;
        }

        private static GameObject CreateShopPart(string name, PrimitiveType primitive, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            Collider c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.transform.localScale = localScale;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mat != null) mr.sharedMaterial = mat;
            return go;
        }

        private static Material CreateShopMaterial(string path, Color baseColor, float metallic, float smoothness, Color? emissionColor = null)
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(lit);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != lit)
            {
                mat.shader = lit;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.color = baseColor;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (emissionColor.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor.Value);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void AttachShopkeeperKid(GameObject stallObj, Transform playerTr)
        {
            if (stallObj == null) return;
            Transform anchor = stallObj.transform.Find("ShopkeeperAnchor");
            Transform parentTr = anchor != null ? anchor : stallObj.transform;

            GameObject kidPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/Kid_Mika.prefab");
            if (kidPrefab == null) kidPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/Kid_Toto.prefab");
            if (kidPrefab == null) return;

            GameObject kid = PrefabUtility.InstantiatePrefab(kidPrefab, parentTr) as GameObject;
            if (kid == null) kid = Object.Instantiate(kidPrefab, parentTr);
            kid.name = "ShopkeeperKid";
            kid.transform.localPosition = Vector3.zero;
            kid.transform.localRotation = Quaternion.identity;

            foreach (Collider c in kid.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(c);
            }
            CharacterController cc = kid.GetComponent<CharacterController>();
            if (cc != null) Object.DestroyImmediate(cc);
            NpcWalker walker = kid.GetComponent<NpcWalker>();
            if (walker != null) Object.DestroyImmediate(walker);

            NpcOverheadBubble bubble = kid.AddComponent<NpcOverheadBubble>();
            bubble.Configure(new[]
            {
                "Tindahan ng Gagamba! Bili na!",
                "Libreng Hamog, Pulot, at Lambat dito!",
                "Lumapit at pindutin [E] para bumili!"
            }, playerTr);

            GagambaShopStall stallComp = stallObj.GetComponent<GagambaShopStall>();
            if (stallComp != null)
            {
                SerializedObject so = new SerializedObject(stallComp);
                so.FindProperty("shopkeeperTransform").objectReferenceValue = kid.transform;
                so.ApplyModifiedProperties();
            }
        }

        private static (Vector3, Quaternion) FindShopGroundSpot(GameObject player)
        {
            Vector3 pPos = player != null ? player.transform.position : Vector3.zero;
            Vector3 pFwd = player != null ? player.transform.forward : Vector3.forward;
            pFwd.y = 0f;
            if (pFwd.sqrMagnitude < 0.01f) pFwd = Vector3.forward;
            pFwd.Normalize();

            Vector3 preferredCenter = pPos + pFwd * 15f;
            float[] radii = { 0f, 5f, 10f, 15f, 22f, 30f, 40f };

            for (int r = 0; r < radii.Length; r++)
            {
                int steps = r == 0 ? 1 : 16;
                for (int s = 0; s < steps; s++)
                {
                    float ang = (s / (float)steps) * Mathf.PI * 2f;
                    Vector3 probe = new Vector3(
                        preferredCenter.x + Mathf.Cos(ang) * radii[r],
                        pPos.y + 45f,
                        preferredCenter.z + Mathf.Sin(ang) * radii[r]);

                    if (!TryRaycastStrictShopGround(player, probe, out Vector3 centerHit)) continue;

                    Vector3 toPlayer = pPos - centerHit;
                    toPlayer.y = 0f;
                    Quaternion facingRot = toPlayer.sqrMagnitude > 0.25f
                        ? Quaternion.LookRotation(toPlayer.normalized, Vector3.up)
                        : Quaternion.identity;

                    if (!IsValidShopFootprint(player, centerHit, facingRot, out float baseY)) continue;

                    return (new Vector3(centerHit.x, baseY, centerHit.z), facingRot);
                }
            }

            if (TryRaycastStrictShopGround(player, new Vector3(pPos.x + 8f, pPos.y + 45f, pPos.z + 8f), out Vector3 fallback))
            {
                Vector3 toPlayer = pPos - fallback;
                toPlayer.y = 0f;
                Quaternion rot = toPlayer.sqrMagnitude > 0.25f ? Quaternion.LookRotation(toPlayer.normalized, Vector3.up) : Quaternion.identity;
                return (fallback, rot);
            }

            return (pPos + pFwd * 10f, Quaternion.LookRotation(-pFwd, Vector3.up));
        }

        private static bool IsValidShopFootprint(GameObject player, Vector3 centerHit, Quaternion rot, out float baseY)
        {
            baseY = centerHit.y;
            Vector2[] localChecks =
            {
                new Vector2(-1.85f, -1.35f),
                new Vector2(1.85f, -1.35f),
                new Vector2(-1.85f, 1.35f),
                new Vector2(1.85f, 1.35f),
                new Vector2(0f, 2.55f),
                new Vector2(-1.20f, 2.30f),
                new Vector2(1.20f, 2.30f)
            };

            float minY = centerHit.y;
            float maxY = centerHit.y;
            for (int i = 0; i < localChecks.Length; i++)
            {
                Vector3 worldPt = centerHit + rot * new Vector3(localChecks[i].x, 0f, localChecks[i].y);
                Vector3 probe = new Vector3(worldPt.x, centerHit.y + 12f, worldPt.z);
                if (!TryRaycastStrictShopGround(player, probe, out Vector3 ptHit)) return false;
                minY = Mathf.Min(minY, ptHit.y);
                maxY = Mathf.Max(maxY, ptHit.y);

                // Overhead canopy check
                RaycastHit[] upHits = Physics.RaycastAll(ptHit + Vector3.up * 0.25f, Vector3.up, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                for (int u = 0; u < upHits.Length; u++)
                {
                    Collider uc = upHits[u].collider;
                    if (uc == null || (player != null && uc.transform.IsChildOf(player.transform))) continue;
                    if (uc.transform.root.name == "MapGrass" || uc.transform.root.name == "MapBoundaryWalls") continue;
                    if (ContainsAny(uc.gameObject.name, "Tree", "Pine", "Oak", "Bush", "Leaves", "Crown", "House", "Roof", "Bridge")) return false;
                }
            }

            if (maxY - minY > 0.55f) return false;

            // Volume obstacle check (trees, houses, rocks, water, vehicles)
            Collider[] overlaps = Physics.OverlapBox(
                centerHit + Vector3.up * 1.95f,
                new Vector3(2.25f, 1.45f, 2.05f),
                rot,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < overlaps.Length; i++)
            {
                Collider c = overlaps[i];
                if (c == null || (player != null && c.transform.IsChildOf(player.transform))) continue;
                string rootName = c.transform.root.name;
                if (rootName == "MapGrass" || rootName == "MapBoundaryWalls" || rootName == "CharacterPreviewStage") continue;
                string objName = c.gameObject.name;
                string parentName = c.transform.parent != null ? c.transform.parent.name : string.Empty;
                if (IsRoadOrWaterName(objName) || IsRoadOrWaterName(parentName)) return false;
                if (ContainsAny(objName, "Tree", "Pine", "Oak", "Bush", "Plant", "Foliage", "Trunk", "Leaves", "Crown", "House", "Home", "Barn", "Warehouse", "Mill", "Tent", "Fence", "Wall", "Rock", "Boulder", "Stone", "Cart", "Basket", "Well", "Pole", "Traffic", "Lamp", "Light", "NPC_", "Merchant_", "WildSpider"))
                {
                    return false;
                }
            }

            baseY = Mathf.Lerp(minY, centerHit.y, 0.35f);
            return true;
        }

        private static bool TryRaycastStrictShopGround(GameObject player, Vector3 origin, out Vector3 hitPoint)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 140f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (player != null && hit.collider.transform.IsChildOf(player.transform)) continue;
                string rootName = hit.collider.transform.root.name;
                if (rootName == "CharacterPreviewStage" || rootName == "MapBoundaryWalls" || rootName == "MapGrass") continue;

                string n = hit.collider.gameObject.name;
                string pName = hit.collider.transform.parent != null ? hit.collider.transform.parent.name : string.Empty;
                if (IsRoadOrWaterName(n) || IsRoadOrWaterName(pName))
                {
                    hitPoint = Vector3.zero;
                    return false;
                }

                if (ContainsAny(n, "Tree", "Pine", "Oak", "Bush", "Plant", "Foliage", "Trunk", "Leaves", "Crown", "House", "Home", "Shop", "Cabin", "Barn", "Building", "Fence", "Wall", "Rock", "Stone", "Boulder", "Mountain", "Light", "Lamp", "Traffic", "Pole", "Cart", "Well", "Basket", "Tent", "Warehouse", "Mill", "NPC_", "Merchant_", "WildSpider"))
                {
                    hitPoint = Vector3.zero;
                    return false;
                }

                if (hit.normal.y >= 0.85f)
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

        private static void PruneGrassNearShop(Vector3 shopPos, float radius)
        {
            GameObject grassRoot = GameObject.Find("MapGrass");
            if (grassRoot == null) return;

            WindGrassField field = grassRoot.GetComponent<WindGrassField>();
            if (field != null)
            {
                int removed = field.RemoveInRadius(shopPos, radius);
                if (removed > 0) EditorUtility.SetDirty(field);
            }

            float radiusSq = radius * radius;
            var toRemove = new System.Collections.Generic.List<GameObject>();
            Transform rootTr = grassRoot.transform;
            for (int i = 0; i < rootTr.childCount; i++)
            {
                Transform child = rootTr.GetChild(i);
                if (child == null || child.name == "GrassV2" || child.name == "GrassWindV3" || child.name.StartsWith("GrassChunk_")) continue;
                float dx = child.position.x - shopPos.x;
                float dz = child.position.z - shopPos.z;
                if (dx * dx + dz * dz <= radiusSq)
                {
                    toRemove.Add(child.gameObject);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                Undo.DestroyObjectImmediate(toRemove[i]);
            }
        }

        private static void DestroyIfExists(string name)
        {
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i] != null && roots[i].name == name)
                {
                    Undo.DestroyObjectImmediate(roots[i]);
                }
            }
        }

        private static void RemoveComponentIfExists<T>(GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (comp != null) Undo.DestroyObjectImmediate(comp);
        }
    }
}
