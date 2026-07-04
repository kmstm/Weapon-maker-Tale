using System;
using UnityEngine;

namespace BlacksmithStory.Data
{
    [Serializable]
    public class CommissionData
    {
        [SerializeField] private string clientName;
        [SerializeField] private string requestText;
        [SerializeField] private string intendedUse;
        [SerializeField] private int targetPower;
        [SerializeField] private int targetElegance;
        [SerializeField] private int rewardGold;

        public string ClientName { get { return clientName; } }
        public string RequestText { get { return requestText; } }
        public string IntendedUse { get { return intendedUse; } }
        public int TargetPower { get { return targetPower; } }
        public int TargetElegance { get { return targetElegance; } }
        public int RewardGold { get { return rewardGold; } }

        public CommissionData(string clientName, string requestText, string intendedUse, int targetPower, int targetElegance, int rewardGold)
        {
            this.clientName = clientName;
            this.requestText = requestText;
            this.intendedUse = intendedUse;
            this.targetPower = targetPower;
            this.targetElegance = targetElegance;
            this.rewardGold = rewardGold;
        }
    }
}
