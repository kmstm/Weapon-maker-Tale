using System.Collections.Generic;
using BlacksmithStory.Data;
using UnityEngine;

namespace BlacksmithStory.Calculators
{
    public class SwordStatCalculator
    {
        private readonly int baseStat;
        private readonly int maxStageScore;

        public SwordStatCalculator(int baseStat, int maxStageScore)
        {
            this.baseStat = Mathf.Max(1, baseStat);
            this.maxStageScore = Mathf.Max(1, maxStageScore);
        }

        public SwordStats Calculate(
            CommissionData commission,
            MaterialChoice material,
            IReadOnlyList<Vector2> blueprintPoints,
            float heatScore,
            int hammerHits,
            float polishScore,
            string colorName,
            string signature)
        {
            int lineComplexity = Mathf.Clamp(blueprintPoints == null ? 0 : blueprintPoints.Count, 0, 20);
            int heat = Mathf.RoundToInt(Mathf.Clamp01(heatScore) * maxStageScore);
            int polish = Mathf.RoundToInt(Mathf.Clamp01(polishScore) * maxStageScore);
            int hammer = Mathf.Clamp(hammerHits, 0, maxStageScore);
            int signatureBonus = string.IsNullOrWhiteSpace(signature) ? 0 : 2;
            int colorBonus = string.IsNullOrWhiteSpace(colorName) ? 0 : 1;
            int materialPower = material != null ? material.PowerBonus : 0;
            int materialDurability = material != null ? material.DurabilityBonus : 0;
            int materialElegance = material != null ? material.EleganceBonus : 0;

            int power = baseStat + materialPower + hammer + lineComplexity / 3;
            int durability = baseStat + materialDurability + heat + hammer / 2;
            int elegance = baseStat + materialElegance + polish + colorBonus + signatureBonus + lineComplexity / 4;
            int fit = 0;

            if (commission != null)
            {
                fit += Mathf.Max(0, maxStageScore - Mathf.Abs(commission.TargetPower - power));
                fit += Mathf.Max(0, maxStageScore - Mathf.Abs(commission.TargetElegance - elegance));
            }

            int storyValue = Mathf.Max(1, (power + durability + elegance + fit) / 4);
            return new SwordStats(power, durability, elegance, storyValue);
        }

        public string Evaluate(CommissionData commission, SwordStats stats)
        {
            if (commission == null || stats == null)
            {
                return "A sword worth recording has been completed.";
            }

            int powerGap = Mathf.Abs(commission.TargetPower - stats.Power);
            int eleganceGap = Mathf.Abs(commission.TargetElegance - stats.Elegance);
            int totalGap = powerGap + eleganceGap;

            if (totalGap <= 4)
            {
                return commission.ClientName + " felt that the sword understood the request exactly.";
            }

            if (totalGap <= 10)
            {
                return commission.ClientName + " saw some flaws, but liked the character left in the blade.";
            }

            return commission.ClientName + " said it was not the requested sword, yet kept staring at its strange shape.";
        }
    }
}
