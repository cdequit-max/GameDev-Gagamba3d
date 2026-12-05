using System;
using System.Collections.Generic;
using Project.Audio;
using Project.Inventory;
using Project.NPC;
using Project.Player;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Gagamba
{
    /// <summary>
    /// Tracks hunter rankings, sort tabs, persistent personal best score, and displays Talaan ng mga Kampeon [R].
    /// </summary>
    public class LeaderboardManager : MonoBehaviour
    {
        public enum SortMode
        {
            Score,
            Caught,
            Wins
        }

        private class HunterEntry
        {
            public string name;
            public string role;
            public int caught;
            public int wins;
            public int barya;
            public int level;
            public int stickTier;
            public int bestSpiderLevel;
            public bool isPlayer;

            public int ComputeScore()
            {
                return caught * 120
                    + wins * 250
                    + barya * 5
                    + level * 180
                    + stickTier * 150
                    + bestSpiderLevel * 90;
            }
        }

        private const string BestScorePrefKey = "Gagamba_BestScore";

        [Header("Core Managers")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PosporoManager posporoManager;
        [SerializeField] private BackpackManager backpackManager;
        [SerializeField] private GameplayHudController gameplayHud;

        [Header("Leaderboard Modal UI")]
        [SerializeField] private GameObject leaderboardModal;
        [SerializeField] private TextMeshProUGUI summaryRankText;
        [SerializeField] private TextMeshProUGUI personalBestText;
        [SerializeField] private Button tabScoreButton;
        [SerializeField] private Button tabCaughtButton;
        [SerializeField] private Button tabWinsButton;
        [SerializeField] private Button closeButton;

        [Header("Rows (10)")]
        [SerializeField] private GameObject[] rowCards;
        [SerializeField] private Image[] rowRankBadgeBgs;
        [SerializeField] private TextMeshProUGUI[] rowRankTexts;
        [SerializeField] private TextMeshProUGUI[] rowNameTexts;
        [SerializeField] private TextMeshProUGUI[] rowRoleTexts;
        [SerializeField] private TextMeshProUGUI[] rowCaughtTexts;
        [SerializeField] private TextMeshProUGUI[] rowWinsTexts;
        [SerializeField] private TextMeshProUGUI[] rowLevelTexts;
        [SerializeField] private TextMeshProUGUI[] rowScoreTexts;

        private readonly List<HunterEntry> _rivals = new List<HunterEntry>();
        private readonly List<HunterEntry> _sorted = new List<HunterEntry>();
        private SortMode _sortMode = SortMode.Score;
        private bool _isOpen;
        private int _bestScore;
        private int _lastPlayerRank = -1;

        public bool IsOpen => _isOpen;
        public int BestScore => _bestScore;

        private void Awake()
        {
            _bestScore = PlayerPrefs.GetInt(BestScorePrefKey, 0);
            SeedRivals();
        }

        private void Start()
        {
            if (posporoManager == null) posporoManager = GetComponent<PosporoManager>();
            if (backpackManager == null) backpackManager = GetComponent<BackpackManager>();
            if (gameplayHud == null) gameplayHud = GetComponent<GameplayHudController>();

            BindButtons();
            if (rowCards != null)
            {
                for (int i = 0; i < rowCards.Length; i++)
                {
                    if (rowCards[i] != null) UiCardJuice.Attach(rowCards[i], 1.024f, false);
                }
            }
            if (leaderboardModal != null)
            {
                Transform hintTr = leaderboardModal.transform.Find("LeaderboardHint");
                TextMeshProUGUI hintTmp = hintTr != null ? hintTr.GetComponent<TextMeshProUGUI>() : null;
                if (hintTmp != null) hintTmp.text = "[R] Buksan / Isara ang Leaderboard   •   [ESC] Isara";
                leaderboardModal.SetActive(false);
            }
            Transform barKeyTr = transform.Find("BackpackHudBar/LeaderboardKeyHint");
            TextMeshProUGUI barKeyTmp = barKeyTr != null ? barKeyTr.GetComponent<TextMeshProUGUI>() : null;
            if (barKeyTmp != null) barKeyTmp.text = "[R]";

            RebuildSortedList(false);
            RefreshUI();
        }

        private void BindButtons()
        {
            if (closeButton != null) closeButton.onClick.AddListener(CloseLeaderboard);
            if (tabScoreButton != null) tabScoreButton.onClick.AddListener(() => SetSortMode(SortMode.Score));
            if (tabCaughtButton != null) tabCaughtButton.onClick.AddListener(() => SetSortMode(SortMode.Caught));
            if (tabWinsButton != null) tabWinsButton.onClick.AddListener(() => SetSortMode(SortMode.Wins));
        }

        private void SeedRivals()
        {
            _rivals.Clear();
            _rivals.Add(new HunterEntry { name = "Ramon", role = "Kampeon ng Kalye", caught = 22, wins = 11, barya = 280, level = 8, stickTier = 4, bestSpiderLevel = 7 });
            _rivals.Add(new HunterEntry { name = "Gela", role = "Kampeon ng Kalye", caught = 19, wins = 9, barya = 230, level = 7, stickTier = 3, bestSpiderLevel = 6 });
            _rivals.Add(new HunterEntry { name = "Bong", role = "Bida sa Tingting", caught = 14, wins = 7, barya = 175, level = 6, stickTier = 3, bestSpiderLevel = 5 });
            _rivals.Add(new HunterEntry { name = "Chloie", role = "Bida sa Tingting", caught = 12, wins = 6, barya = 150, level = 5, stickTier = 2, bestSpiderLevel = 5 });
            _rivals.Add(new HunterEntry { name = "Emman", role = "Batang Kalaban", caught = 9, wins = 4, barya = 120, level = 4, stickTier = 2, bestSpiderLevel = 4 });
            _rivals.Add(new HunterEntry { name = "Pia", role = "Batang Kalaban", caught = 8, wins = 3, barya = 95, level = 4, stickTier = 2, bestSpiderLevel = 4 });
            _rivals.Add(new HunterEntry { name = "Kiko", role = "Batang Mangangaso", caught = 5, wins = 2, barya = 70, level = 3, stickTier = 1, bestSpiderLevel = 3 });
            _rivals.Add(new HunterEntry { name = "Nene", role = "Batang Mangangaso", caught = 4, wins = 2, barya = 60, level = 2, stickTier = 1, bestSpiderLevel = 2 });
            _rivals.Add(new HunterEntry { name = "Miggy", role = "Tagahanap ng Sapot", caught = 3, wins = 1, barya = 45, level = 2, stickTier = 1, bestSpiderLevel = 2 });
            _rivals.Add(new HunterEntry { name = "Jun-Jun", role = "Kalaro sa Baryo", caught = 2, wins = 1, barya = 35, level = 1, stickTier = 1, bestSpiderLevel = 2 });
            _rivals.Add(new HunterEntry { name = "Bea", role = "Tagahanap ng Sapot", caught = 1, wins = 0, barya = 25, level = 1, stickTier = 1, bestSpiderLevel = 1 });
        }

        private void Update()
        {
            if (Time.timeScale == 0f || !MainMenuController.IsGameStarted)
            {
                if (_isOpen && Time.timeScale == 0f) CloseLeaderboard();
                return;
            }

            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            NpcInteractionManager npcMgr = GetComponent<NpcInteractionManager>();

            bool busy = (catchUi != null && catchUi.IsCatching)
                || (duelMgr != null && duelMgr.IsInDuel)
                || (mapCtrl != null && mapCtrl.IsOpen)
                || (shopMgr != null && shopMgr.IsOpen)
                || (npcMgr != null && npcMgr.IsDialogueOpen);

            if (busy)
            {
                if (_isOpen) CloseLeaderboard();
                return;
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.rKey.wasPressedThisFrame)
            {
                if (_isOpen) CloseLeaderboard();
                else OpenLeaderboard();
                return;
            }

            if (_isOpen && kb.escapeKey.wasPressedThisFrame)
            {
                CloseLeaderboard();
            }
        }

        public void NotifyStatsChanged()
        {
            RebuildSortedList(MainMenuController.IsGameStarted);
            if (_isOpen) RefreshUI();
        }

        public void SetSortMode(SortMode mode)
        {
            _sortMode = mode;
            GameAudioManager.Instance?.PlayUiClick();
            RebuildSortedList(false);
            RefreshUI();
            if (_isOpen)
            {
                UiPanelAnimator.PlayStaggered(rowCards, 0.02f, 0.025f, 0.22f, -16f);
            }
        }

        public void OpenLeaderboard()
        {
            TingtingDuelManager duelMgr = GetComponent<TingtingDuelManager>();
            SteadyHandCatchUI catchUi = GetComponent<SteadyHandCatchUI>();
            if ((duelMgr != null && duelMgr.IsInDuel) || (catchUi != null && catchUi.IsCatching)) return;

            InteractiveMapController mapCtrl = GetComponent<InteractiveMapController>();
            if (mapCtrl != null && mapCtrl.IsOpen) mapCtrl.CloseMap();
            GagambaShopManager shopMgr = GetComponent<GagambaShopManager>();
            if (shopMgr != null && shopMgr.IsOpen) shopMgr.CloseShop();
            if (backpackManager != null && backpackManager.IsOpen) backpackManager.CloseBackpack();
            if (posporoManager != null && posporoManager.IsOpen) posporoManager.ClosePosporo();

            _isOpen = true;
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            RebuildSortedList(false);
            RefreshUI();

            if (leaderboardModal != null)
            {
                leaderboardModal.SetActive(true);
                leaderboardModal.transform.SetAsLastSibling();
                UiPanelAnimator.PlayOpen(leaderboardModal, 0.24f, -26f);
                UiPanelAnimator.PlayStaggered(rowCards, 0.05f, 0.032f, 0.24f, -20f);
                Transform toastPanel = transform.Find("GagambaToastPanel");
                if (toastPanel != null && toastPanel.gameObject.activeSelf)
                {
                    toastPanel.SetAsLastSibling();
                }
            }
            GameAudioManager.Instance?.PlayUiClick();
        }

        public void CloseLeaderboard()
        {
            if (!_isOpen) return;
            _isOpen = false;
            if (leaderboardModal != null) leaderboardModal.SetActive(false);

            MainMenuController menuCtrl = GetComponent<MainMenuController>();
            bool otherOpen = menuCtrl != null && menuCtrl.IsAnyInteractivePanelOpen();
            if (playerController != null && MainMenuController.IsGameStarted && !otherOpen && Time.timeScale > 0f)
            {
                playerController.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private HunterEntry BuildPlayerEntry()
        {
            string pName = gameplayHud != null && !string.IsNullOrWhiteSpace(gameplayHud.PlayerName)
                ? gameplayHud.PlayerName
                : "JUAN";
            int caught = posporoManager != null ? posporoManager.SpidersCaught : 0;
            int wins = posporoManager != null ? posporoManager.DuelWins : 0;
            int barya = posporoManager != null ? posporoManager.Barya : 25;
            int lvl = posporoManager != null ? posporoManager.PlayerLevel : 1;
            int netTier = posporoManager != null ? posporoManager.StickTier : 1;
            int bestSpider = posporoManager != null ? posporoManager.BestSpiderLevel : 1;

            return new HunterEntry
            {
                name = pName,
                role = "IKAW (Mangangaso)",
                caught = caught,
                wins = wins,
                barya = barya,
                level = lvl,
                stickTier = netTier,
                bestSpiderLevel = bestSpider,
                isPlayer = true
            };
        }

        private void RebuildSortedList(bool notifyRankUp)
        {
            _sorted.Clear();
            for (int i = 0; i < _rivals.Count; i++)
            {
                _sorted.Add(_rivals[i]);
            }

            HunterEntry playerEntry = BuildPlayerEntry();
            _sorted.Add(playerEntry);

            int pScore = playerEntry.ComputeScore();
            if (pScore > _bestScore)
            {
                _bestScore = pScore;
                PlayerPrefs.SetInt(BestScorePrefKey, _bestScore);
                PlayerPrefs.Save();
            }

            // Compute score-based rank for rank-up notification independently of display tab
            var byScore = new List<HunterEntry>(_sorted);
            byScore.Sort((a, b) => CompareEntries(a, b, SortMode.Score));
            int currentScoreRank = byScore.IndexOf(playerEntry) + 1;
            if (_lastPlayerRank > 0 && currentScoreRank < _lastPlayerRank && notifyRankUp && posporoManager != null)
            {
                posporoManager.ShowToast($"UMAKYAT KA SA RANGGO #{currentScoreRank} sa Leaderboard [R]!");
            }
            _lastPlayerRank = currentScoreRank;

            _sorted.Sort((a, b) => CompareEntries(a, b, _sortMode));
        }

        private static int CompareEntries(HunterEntry a, HunterEntry b, SortMode mode)
        {
            int cmp;
            if (mode == SortMode.Caught)
            {
                cmp = b.caught.CompareTo(a.caught);
                if (cmp != 0) return cmp;
            }
            else if (mode == SortMode.Wins)
            {
                cmp = b.wins.CompareTo(a.wins);
                if (cmp != 0) return cmp;
            }

            cmp = b.ComputeScore().CompareTo(a.ComputeScore());
            if (cmp != 0) return cmp;
            cmp = b.level.CompareTo(a.level);
            if (cmp != 0) return cmp;
            return a.isPlayer ? -1 : (b.isPlayer ? 1 : string.Compare(a.name, b.name, StringComparison.Ordinal));
        }

        public void RefreshUI()
        {
            UpdateTabVisuals();

            int playerRankIdx = -1;
            HunterEntry playerEntry = null;
            for (int i = 0; i < _sorted.Count; i++)
            {
                if (_sorted[i].isPlayer)
                {
                    playerRankIdx = i;
                    playerEntry = _sorted[i];
                    break;
                }
            }

            if (summaryRankText != null && playerEntry != null)
            {
                summaryRankText.text = $"Ranggo Mo: #{playerRankIdx + 1} sa {_sorted.Count}  •  Puntos: {playerEntry.ComputeScore():N0}";
            }
            if (personalBestText != null)
            {
                personalBestText.text = $"PINAKAMATAAS: {_bestScore:N0}";
            }

            if (rowCards == null) return;
            for (int i = 0; i < rowCards.Length; i++)
            {
                if (rowCards[i] == null) continue;

                // Show top 9 + guarantee player appears on row 10 if currently outside top 9
                int entryIdx = i;
                if (i == rowCards.Length - 1 && playerRankIdx >= rowCards.Length)
                {
                    entryIdx = playerRankIdx;
                }

                if (entryIdx >= _sorted.Count)
                {
                    rowCards[i].SetActive(false);
                    continue;
                }

                rowCards[i].SetActive(true);
                HunterEntry e = _sorted[entryIdx];
                int rankNum = entryIdx + 1;

                Image rowBg = rowCards[i].GetComponent<Image>();
                Outline rowOutline = rowCards[i].GetComponent<Outline>();
                if (rowBg != null)
                {
                    rowBg.color = e.isPlayer
                        ? new Color(0.08f, 0.21f, 0.17f, 1f)
                        : (rankNum == 1 ? new Color(0.16f, 0.13f, 0.06f, 1f) : new Color(0.08f, 0.11f, 0.18f, 0.96f));
                }
                if (rowOutline != null)
                {
                    rowOutline.effectColor = e.isPlayer
                        ? new Color(0.30f, 0.94f, 0.62f, 1f)
                        : (rankNum == 1 ? new Color(0.98f, 0.80f, 0.24f, 0.92f) : new Color(0.24f, 0.32f, 0.45f, 0.72f));
                    rowOutline.effectDistance = (e.isPlayer || rankNum == 1) ? new Vector2(2f, -2f) : new Vector2(1.2f, -1.2f);
                }

                if (rowRankBadgeBgs != null && i < rowRankBadgeBgs.Length && rowRankBadgeBgs[i] != null)
                {
                    rowRankBadgeBgs[i].color = rankNum == 1
                        ? new Color(0.96f, 0.76f, 0.16f, 1f)
                        : (rankNum == 2 ? new Color(0.76f, 0.82f, 0.90f, 1f)
                        : (rankNum == 3 ? new Color(0.78f, 0.46f, 0.22f, 1f)
                        : new Color(0.16f, 0.22f, 0.34f, 1f)));
                }
                if (rowRankTexts != null && i < rowRankTexts.Length && rowRankTexts[i] != null)
                {
                    rowRankTexts[i].text = $"#{rankNum}";
                    rowRankTexts[i].color = rankNum <= 3 ? new Color(0.06f, 0.08f, 0.12f, 1f) : Color.white;
                }
                if (rowNameTexts != null && i < rowNameTexts.Length && rowNameTexts[i] != null)
                {
                    rowNameTexts[i].text = e.isPlayer ? $"{e.name} (IKAW)" : e.name;
                    rowNameTexts[i].color = e.isPlayer ? new Color(0.56f, 1f, 0.78f, 1f) : Color.white;
                }
                if (rowRoleTexts != null && i < rowRoleTexts.Length && rowRoleTexts[i] != null)
                {
                    rowRoleTexts[i].text = e.role;
                    rowRoleTexts[i].color = e.isPlayer ? new Color(0.74f, 0.96f, 0.86f, 1f) : new Color(0.68f, 0.76f, 0.88f, 1f);
                }
                if (rowCaughtTexts != null && i < rowCaughtTexts.Length && rowCaughtTexts[i] != null)
                {
                    rowCaughtTexts[i].text = e.caught.ToString();
                }
                if (rowWinsTexts != null && i < rowWinsTexts.Length && rowWinsTexts[i] != null)
                {
                    rowWinsTexts[i].text = e.wins.ToString();
                }
                if (rowLevelTexts != null && i < rowLevelTexts.Length && rowLevelTexts[i] != null)
                {
                    rowLevelTexts[i].text = $"A{e.level}";
                }
                if (rowScoreTexts != null && i < rowScoreTexts.Length && rowScoreTexts[i] != null)
                {
                    rowScoreTexts[i].text = $"{e.ComputeScore():N0}";
                    rowScoreTexts[i].color = e.isPlayer ? new Color(0.45f, 1f, 0.74f, 1f) : new Color(1f, 0.84f, 0.34f, 1f);
                }
            }
        }

        private void UpdateTabVisuals()
        {
            ApplyTabColor(tabScoreButton, _sortMode == SortMode.Score);
            ApplyTabColor(tabCaughtButton, _sortMode == SortMode.Caught);
            ApplyTabColor(tabWinsButton, _sortMode == SortMode.Wins);
        }

        private static void ApplyTabColor(Button btn, bool active)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.color = active ? new Color(0.90f, 0.66f, 0.14f, 1f) : new Color(0.14f, 0.19f, 0.28f, 1f);
            }
            TextMeshProUGUI txt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
            {
                txt.color = active ? new Color(0.06f, 0.08f, 0.12f, 1f) : new Color(0.84f, 0.90f, 0.98f, 1f);
            }
        }
    }
}
