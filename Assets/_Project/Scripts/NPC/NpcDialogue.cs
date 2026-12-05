using System;
using UnityEngine;

namespace Project.NPC
{
    public class NpcDialogue : MonoBehaviour
    {
        [Serializable]
        public class MerchantOffer
        {
            public string itemName;
            public string category;
            public string description;
            public bool isEquippable;
            public int stock = 3;
            public GameObject worldPrefab;
        }

        [Header("NPC Identity")]
        [SerializeField] private string npcName = "Town Guard";
        [SerializeField] private string roleTitle = "Mercenary";
        [SerializeField] private float interactRange = 3.5f;

        [Header("Dialogue Lines")]
        [TextArea(2, 4)]
        [SerializeField] private string[] dialogueLines =
        {
            "Watch your step out there—spiders have been spotted near the cliffs.",
            "Stay on the main road if you want to stay safe."
        };

        [Header("Merchant")]
        [SerializeField] private bool isMerchant;
        [SerializeField] private MerchantOffer[] merchantOffers;

        private NpcWalker _walker;

        public string NpcName => npcName;
        public string RoleTitle => roleTitle;
        public float InteractRange => interactRange;
        public string[] DialogueLines => dialogueLines;
        public bool IsMerchant => isMerchant;
        public MerchantOffer[] MerchantOffers => merchantOffers;

        private void Awake()
        {
            _walker = GetComponent<NpcWalker>();
        }

        public void Configure(string newName, string newRole, string[] newLines)
        {
            npcName = newName;
            roleTitle = newRole;
            dialogueLines = newLines;
            isMerchant = false;
            merchantOffers = null;
        }

        public void ConfigureMerchant(string newName, string newRole, string[] newLines, MerchantOffer[] offers)
        {
            npcName = newName;
            roleTitle = newRole;
            dialogueLines = newLines;
            isMerchant = true;
            merchantOffers = offers;
        }

        public void BeginChat(Transform listener)
        {
            if (_walker != null)
            {
                _walker.SetTalking(true, listener);
            }
        }

        public void EndChat()
        {
            if (_walker != null)
            {
                _walker.SetTalking(false, null);
            }
        }
    }
}
