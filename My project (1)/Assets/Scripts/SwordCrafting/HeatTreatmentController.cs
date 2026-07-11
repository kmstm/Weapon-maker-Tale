using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class HeatTreatmentController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Forge targetForge;
        [SerializeField] private QuenchingWaterTank targetQuenchingWaterTank;

        [Header("Ideal Quenching Temperature")]
        [SerializeField] private float idealQuenchingMinimumTemperature = 760f;
        [SerializeField] private float idealQuenchingMaximumTemperature = 860f;
        [SerializeField] private float scoreFalloffTemperatureRange = 300f;

        [Header("Runtime State")]
        [SerializeField] private float heatTreatmentScore;
        [SerializeField] private MetalWorkpiece heatTreatmentMetalWorkpiece;

        public float HeatTreatmentScore { get { return heatTreatmentScore; } }

        private void OnValidate()
        {
            idealQuenchingMinimumTemperature = Mathf.Max(0f, idealQuenchingMinimumTemperature);
            idealQuenchingMaximumTemperature = Mathf.Max(idealQuenchingMinimumTemperature, idealQuenchingMaximumTemperature);
            scoreFalloffTemperatureRange = Mathf.Max(1f, scoreFalloffTemperatureRange);
            heatTreatmentScore = Mathf.Clamp(heatTreatmentScore, 0f, 100f);
        }

        public void StartHeatTreatment(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || metalWorkpiece.IsBroken)
            {
                return;
            }

            heatTreatmentMetalWorkpiece = metalWorkpiece;

            if (targetForge != null && !targetForge.HasMetalWorkpiece())
            {
                targetForge.PlaceMetalWorkpiece(heatTreatmentMetalWorkpiece);
            }
        }

        public void CompleteHeatTreatment()
        {
            MetalWorkpiece metalWorkpieceForQuenching = heatTreatmentMetalWorkpiece;

            if (targetForge != null && targetForge.HasMetalWorkpiece())
            {
                metalWorkpieceForQuenching = targetForge.RemoveMetalWorkpiece();
            }

            if (metalWorkpieceForQuenching == null)
            {
                return;
            }

            QuenchMetalWorkpiece(metalWorkpieceForQuenching);
        }

        public void QuenchMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || metalWorkpiece.IsBroken)
            {
                return;
            }

            float quenchingTemperature = metalWorkpiece.CurrentTemperature;
            heatTreatmentScore = CalculateHeatTreatmentScore(quenchingTemperature);

            if (targetQuenchingWaterTank != null && !targetQuenchingWaterTank.HasMetalWorkpiece())
            {
                targetQuenchingWaterTank.PlaceMetalWorkpieceForQuenching(metalWorkpiece);
            }

            heatTreatmentMetalWorkpiece = metalWorkpiece;
        }

        public float CalculateHeatTreatmentScore(float quenchingTemperature)
        {
            if (quenchingTemperature >= idealQuenchingMinimumTemperature &&
                quenchingTemperature <= idealQuenchingMaximumTemperature)
            {
                return 100f;
            }

            float distanceFromIdealRange = quenchingTemperature < idealQuenchingMinimumTemperature
                ? idealQuenchingMinimumTemperature - quenchingTemperature
                : quenchingTemperature - idealQuenchingMaximumTemperature;

            return Mathf.Clamp(100f - distanceFromIdealRange / scoreFalloffTemperatureRange * 100f, 0f, 100f);
        }
    }
}
