using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class SwordQualityCalculator : MonoBehaviour
    {
        [Header("Score Weights")]
        [SerializeField] private float shapeMatchWeight = 0.25f;
        [SerializeField] private float smoothnessWeight = 0.2f;
        [SerializeField] private float sharpnessWeight = 0.2f;
        [SerializeField] private float heatTreatmentWeight = 0.25f;
        [SerializeField] private float handleWeight = 0.1f;
        [SerializeField] private BlueprintDrawingDesk blueprintDrawingDesk;

        [Header("Grade Thresholds")]
        [SerializeField] private float normalMinimumScore = 20f;
        [SerializeField] private float goodMinimumScore = 40f;
        [SerializeField] private float excellentMinimumScore = 60f;
        [SerializeField] private float masterpieceMinimumScore = 80f;
        [SerializeField] private float legendaryMinimumScore = 95f;

        [Header("Tale Counter Defaults")]
        [SerializeField] private float crudeTaleCounter = 5f;
        [SerializeField] private float normalTaleCounter = 15f;
        [SerializeField] private float goodTaleCounter = 30f;
        [SerializeField] private float excellentTaleCounter = 50f;
        [SerializeField] private float masterpieceTaleCounter = 80f;
        [SerializeField] private float legendaryTaleCounter = 120f;

        private void OnValidate()
        {
            shapeMatchWeight = Mathf.Max(0f, shapeMatchWeight);
            smoothnessWeight = Mathf.Max(0f, smoothnessWeight);
            sharpnessWeight = Mathf.Max(0f, sharpnessWeight);
            heatTreatmentWeight = Mathf.Max(0f, heatTreatmentWeight);
            handleWeight = Mathf.Max(0f, handleWeight);
            normalMinimumScore = Mathf.Clamp(normalMinimumScore, 0f, 100f);
            goodMinimumScore = Mathf.Clamp(goodMinimumScore, normalMinimumScore, 100f);
            excellentMinimumScore = Mathf.Clamp(excellentMinimumScore, goodMinimumScore, 100f);
            masterpieceMinimumScore = Mathf.Clamp(masterpieceMinimumScore, excellentMinimumScore, 100f);
            legendaryMinimumScore = Mathf.Clamp(legendaryMinimumScore, masterpieceMinimumScore, 100f);
        }

        public SwordQualityResult CalculateFinalQuality(MetalWorkpiece metalWorkpiece, SwordHandleData swordHandleData, float heatTreatmentScore)
        {
            SwordQualityResult result = new SwordQualityResult();
            if (metalWorkpiece == null)
            {
                result.qualityGrade = SwordQualityGrade.Crude;
                return result;
            }

            result.shapeMatchScore = CalculateShapeMatchScore(metalWorkpiece);
            result.smoothnessScore = Mathf.Clamp(metalWorkpiece.GetSmoothnessScore(), 0f, 100f);
            result.sharpnessScore = Mathf.Clamp(metalWorkpiece.GetSharpnessScore(), 0f, 100f);
            result.heatTreatmentScore = Mathf.Clamp(heatTreatmentScore, 0f, 100f);
            result.handleScore = CalculateHandleScore(swordHandleData);

            float totalWeight = Mathf.Max(0.0001f, shapeMatchWeight + smoothnessWeight + sharpnessWeight + heatTreatmentWeight + handleWeight);
            float weightedScore =
                result.shapeMatchScore * shapeMatchWeight +
                result.smoothnessScore * smoothnessWeight +
                result.sharpnessScore * sharpnessWeight +
                result.heatTreatmentScore * heatTreatmentWeight +
                result.handleScore * handleWeight;

            result.totalScore = Mathf.Clamp(weightedScore / totalWeight + metalWorkpiece.MaterialQualityBonus, 0f, 100f);
            result.qualityGrade = GetQualityGrade(result.totalScore);
            return result;
        }

        public float GetTaleCounterForGrade(SwordQualityGrade qualityGrade)
        {
            switch (qualityGrade)
            {
                case SwordQualityGrade.Legendary:
                    return legendaryTaleCounter;
                case SwordQualityGrade.Masterpiece:
                    return masterpieceTaleCounter;
                case SwordQualityGrade.Excellent:
                    return excellentTaleCounter;
                case SwordQualityGrade.Good:
                    return goodTaleCounter;
                case SwordQualityGrade.Normal:
                    return normalTaleCounter;
                default:
                    return crudeTaleCounter;
            }
        }

        private float CalculateHandleScore(SwordHandleData swordHandleData)
        {
            if (swordHandleData == null)
            {
                return 0f;
            }

            return Mathf.Clamp(swordHandleData.GripQualityBonus + swordHandleData.AppearanceScoreBonus, 0f, 100f);
        }

        private float CalculateShapeMatchScore(MetalWorkpiece metalWorkpiece)
        {
            if (blueprintDrawingDesk != null && blueprintDrawingDesk.HasBlueprintInk)
            {
                return Mathf.Clamp(blueprintDrawingDesk.CalculateCompletionScore(metalWorkpiece), 0f, 100f);
            }

            return Mathf.Clamp(metalWorkpiece.GetShapeMatchScore(), 0f, 100f);
        }

        private SwordQualityGrade GetQualityGrade(float totalScore)
        {
            if (totalScore >= legendaryMinimumScore)
            {
                return SwordQualityGrade.Legendary;
            }

            if (totalScore >= masterpieceMinimumScore)
            {
                return SwordQualityGrade.Masterpiece;
            }

            if (totalScore >= excellentMinimumScore)
            {
                return SwordQualityGrade.Excellent;
            }

            if (totalScore >= goodMinimumScore)
            {
                return SwordQualityGrade.Good;
            }

            return totalScore >= normalMinimumScore ? SwordQualityGrade.Normal : SwordQualityGrade.Crude;
        }
    }
}
