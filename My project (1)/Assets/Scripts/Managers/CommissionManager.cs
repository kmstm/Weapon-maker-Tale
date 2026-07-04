using System.Collections.Generic;
using BlacksmithStory.Data;
using UnityEngine;

namespace BlacksmithStory.Managers
{
    public class CommissionManager : MonoBehaviour
    {
        [SerializeField] private List<CommissionData> starterCommissions = new List<CommissionData>();
        [SerializeField] private int selectedIndex;

        public CommissionData CurrentCommission { get; private set; }
        public IReadOnlyList<CommissionData> StarterCommissions { get { return starterCommissions; } }

        private void Awake()
        {
            EnsureDefaultCommissions();
            SelectCommission(Mathf.Clamp(selectedIndex, 0, starterCommissions.Count - 1));
        }

        public void SelectCommission(int index)
        {
            EnsureDefaultCommissions();
            selectedIndex = Mathf.Clamp(index, 0, starterCommissions.Count - 1);
            CurrentCommission = starterCommissions[selectedIndex];
        }

        private void EnsureDefaultCommissions()
        {
            if (starterCommissions.Count > 0)
            {
                return;
            }

            starterCommissions.Add(new CommissionData(
                "Young Pilgrim",
                "I need a blade that can travel with me for a long road.",
                "Travel protection",
                12,
                10,
                80));

            starterCommissions.Add(new CommissionData(
                "Village Guard Captain",
                "Make a sturdy sword that can keep danger away.",
                "Village defense",
                15,
                6,
                100));

            starterCommissions.Add(new CommissionData(
                "Nameless Poet",
                "Can you make a sword beautiful enough to become a song?",
                "Keepsake and story",
                7,
                16,
                90));
        }
    }
}
