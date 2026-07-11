using System;

namespace BlacksmithStory.SwordCrafting
{
    [Serializable]
    public class SwordQualityResult
    {
        public float totalScore;
        public SwordQualityGrade qualityGrade;
        public float shapeMatchScore;
        public float smoothnessScore;
        public float sharpnessScore;
        public float heatTreatmentScore;
        public float handleScore;
    }
}
