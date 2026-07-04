using System;
using UnityEngine;

namespace BlacksmithStory.Data
{
    [Serializable]
    public class ForgedSwordData
    {
        [SerializeField] private string swordName;
        [SerializeField] private string makerSignature;
        [SerializeField] private string colorName;
        [SerializeField] private CommissionData commission;
        [SerializeField] private MaterialChoice material;
        [SerializeField] private SwordStats stats;
        [SerializeField] private string evaluationText;

        public string SwordName { get { return swordName; } }
        public string MakerSignature { get { return makerSignature; } }
        public string ColorName { get { return colorName; } }
        public CommissionData Commission { get { return commission; } }
        public MaterialChoice Material { get { return material; } }
        public SwordStats Stats { get { return stats; } }
        public string EvaluationText { get { return evaluationText; } }

        public ForgedSwordData(string swordName, string makerSignature, string colorName, CommissionData commission, MaterialChoice material, SwordStats stats, string evaluationText)
        {
            this.swordName = swordName;
            this.makerSignature = makerSignature;
            this.colorName = colorName;
            this.commission = commission;
            this.material = material;
            this.stats = stats;
            this.evaluationText = evaluationText;
        }
    }
}
