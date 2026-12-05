using UnityEngine;

namespace Project.Gagamba
{
    public class NpcGagambaChallenger : MonoBehaviour
    {
        [SerializeField] private SpiderSpeciesId rivalSpecies = SpiderSpeciesId.Talbos;
        [SerializeField] private int rivalLevel = 2;
        [SerializeField] private int rewardBarya = 25;
        [SerializeField] private string rumorTip = "I spotted a rare Gagambang Gumamela near the trees!";
        [SerializeField] private float duelCooldown = 25f;

        private float _cooldownTimer;
        private float _huntTimer;
        private WildSpiderSpot _huntTarget;

        public SpiderSpeciesId RivalSpecies => rivalSpecies;
        public int RivalLevel => rivalLevel;
        public int RewardBarya => rewardBarya;
        public string RumorTip => rumorTip;
        public bool CanDuelNow => _cooldownTimer <= 0f;

        private void Start()
        {
            _huntTimer = Random.Range(4f, 10f);
        }

        public void Configure(SpiderSpeciesId species, int level, int reward, string tip)
        {
            rivalSpecies = species;
            rivalLevel = Mathf.Max(1, level);
            rewardBarya = Mathf.Max(5, reward);
            rumorTip = tip;
        }

        public void StartCooldown()
        {
            _cooldownTimer = duelCooldown;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            _huntTimer -= Time.deltaTime;
            if (_huntTarget != null)
            {
                if (!_huntTarget.IsActive)
                {
                    _huntTarget = null;
                    return;
                }

                float d = Vector3.Distance(transform.position, _huntTarget.transform.position);
                if (d <= 2.8f)
                {
                    SteadyHandCatchUI playerCatch = Object.FindAnyObjectByType<SteadyHandCatchUI>();
                    if (playerCatch == null || !playerCatch.IsCatching)
                    {
                        NPC.NpcWalker walker = GetComponent<NPC.NpcWalker>();
                        if (walker != null) walker.TriggerStickSwing();
                        _huntTarget.PlayPinchRecoil(true);
                        _huntTarget.MarkTamed();
                        rivalLevel = Mathf.Min(9, rivalLevel + 1);
                        rewardBarya += 5;
                    }
                    _huntTarget = null;
                    _huntTimer = Random.Range(12f, 20f);
                }
            }
            else if (_huntTimer <= 0f)
            {
                _huntTimer = Random.Range(10f, 18f);
                TrySeekNearestSpider();
            }
        }

        private void TrySeekNearestSpider()
        {
            NPC.NpcWalker walker = GetComponent<NPC.NpcWalker>();
            if (walker == null) return;

            WildSpiderSpot[] spots = Object.FindObjectsByType<WildSpiderSpot>();
            WildSpiderSpot best = null;
            float bestDist = 28f;
            for (int i = 0; i < spots.Length; i++)
            {
                if (spots[i] == null || !spots[i].IsActive) continue;
                float d = Vector3.Distance(transform.position, spots[i].transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = spots[i];
                }
            }

            if (best != null)
            {
                _huntTarget = best;
                walker.SetPriorityTarget(best.transform.position);
            }
        }
    }
}
