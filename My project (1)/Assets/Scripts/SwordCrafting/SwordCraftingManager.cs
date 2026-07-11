using System.Collections.Generic;
using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class SwordCraftingManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Forge forge;
        [SerializeField] private Anvil anvil;
        [SerializeField] private HeatTreatmentController heatTreatmentController;
        [SerializeField] private HandleAttachmentController handleAttachmentController;
        [SerializeField] private SwordQualityCalculator swordQualityCalculator;
        [SerializeField] private MetalWorkpiece activeMetalWorkpiece;

        [Header("Completion Data")]
        [SerializeField] private string swordName = "Unnamed Sword";
        [SerializeField] private List<string> craftingParticipantNames = new List<string>();

        [Header("Runtime State")]
        [SerializeField] private SwordCraftingStep currentCraftingStep = SwordCraftingStep.None;
        [SerializeField] private SwordData completedSwordData;
        [SerializeField] private SwordQualityResult completedQualityResult;

        public SwordCraftingStep CurrentCraftingStep { get { return currentCraftingStep; } }
        public MetalWorkpiece ActiveMetalWorkpiece { get { return activeMetalWorkpiece; } }
        public SwordQualityResult CompletedQualityResult { get { return completedQualityResult; } }

        private void Awake()
        {
            if (activeMetalWorkpiece != null && currentCraftingStep == SwordCraftingStep.None)
            {
                currentCraftingStep = SwordCraftingStep.HeatingMetal;
            }
        }

        public void SetActiveMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            activeMetalWorkpiece = metalWorkpiece;
            currentCraftingStep = activeMetalWorkpiece == null ? SwordCraftingStep.None : SwordCraftingStep.HeatingMetal;
        }

        public bool TryPlaceActiveMetalInForge()
        {
            if (forge == null || activeMetalWorkpiece == null || forge.HasMetalWorkpiece())
            {
                return false;
            }

            currentCraftingStep = SwordCraftingStep.HeatingMetal;
            forge.PlaceMetalWorkpiece(activeMetalWorkpiece);
            return true;
        }

        public MetalWorkpiece RemoveMetalFromForge()
        {
            if (forge == null || !forge.HasMetalWorkpiece())
            {
                return null;
            }

            MetalWorkpiece removedMetalWorkpiece = forge.RemoveMetalWorkpiece();
            activeMetalWorkpiece = removedMetalWorkpiece;
            return removedMetalWorkpiece;
        }

        public bool CanAdvanceToHammering()
        {
            return activeMetalWorkpiece != null && activeMetalWorkpiece.IsHotEnoughForHammering();
        }

        public void AdvanceToHammeringIfReady()
        {
            if (!CanAdvanceToHammering())
            {
                return;
            }

            currentCraftingStep = SwordCraftingStep.HammeringMetal;
        }

        public bool TryPlaceActiveMetalOnAnvil()
        {
            if (anvil == null || activeMetalWorkpiece == null || anvil.HasMetalWorkpiece())
            {
                return false;
            }

            anvil.PlaceMetalWorkpiece(activeMetalWorkpiece);
            currentCraftingStep = SwordCraftingStep.HammeringMetal;
            return true;
        }

        public MetalWorkpiece RemoveMetalFromAnvil()
        {
            if (anvil == null || !anvil.HasMetalWorkpiece())
            {
                return null;
            }

            MetalWorkpiece removedMetalWorkpiece = anvil.RemoveMetalWorkpiece();
            activeMetalWorkpiece = removedMetalWorkpiece;
            return removedMetalWorkpiece;
        }

        public void SwitchToHammeringStep()
        {
            if (!CanSwitchToHammeringStep())
            {
                return;
            }

            currentCraftingStep = SwordCraftingStep.HammeringMetal;
        }

        public void SwitchToRefiningStep()
        {
            if (!CanSwitchToRefiningStep())
            {
                return;
            }

            currentCraftingStep = SwordCraftingStep.RefiningBlade;
        }

        public void SwitchToFinishingStep()
        {
            if (activeMetalWorkpiece == null || activeMetalWorkpiece.IsBroken)
            {
                return;
            }

            currentCraftingStep = SwordCraftingStep.FinishingSword;
        }

        public bool CanSwitchToRefiningStep()
        {
            return activeMetalWorkpiece != null &&
                   !activeMetalWorkpiece.IsBroken &&
                   (currentCraftingStep == SwordCraftingStep.HammeringMetal ||
                    currentCraftingStep == SwordCraftingStep.HeatingMetal ||
                    currentCraftingStep == SwordCraftingStep.RefiningBlade);
        }

        public bool CanSwitchToHammeringStep()
        {
            return activeMetalWorkpiece != null &&
                   !activeMetalWorkpiece.IsBroken &&
                   (currentCraftingStep == SwordCraftingStep.RefiningBlade ||
                    currentCraftingStep == SwordCraftingStep.HammeringMetal ||
                    currentCraftingStep == SwordCraftingStep.HeatingMetal);
        }

        public float GetShapeMatchScore()
        {
            return activeMetalWorkpiece == null ? 0f : activeMetalWorkpiece.GetShapeMatchScore();
        }

        public float GetSmoothnessScore()
        {
            return activeMetalWorkpiece == null ? 0f : activeMetalWorkpiece.GetSmoothnessScore();
        }

        public float GetSharpnessScore()
        {
            return activeMetalWorkpiece == null ? 0f : activeMetalWorkpiece.GetSharpnessScore();
        }

        public void StartHeatTreatment()
        {
            if (activeMetalWorkpiece == null || heatTreatmentController == null)
            {
                return;
            }

            if (anvil != null && anvil.GetCurrentMetalWorkpiece() == activeMetalWorkpiece)
            {
                anvil.RemoveMetalWorkpiece();
            }

            currentCraftingStep = SwordCraftingStep.FinishingSword;
            heatTreatmentController.StartHeatTreatment(activeMetalWorkpiece);
        }

        public void CompleteHeatTreatment()
        {
            if (heatTreatmentController == null)
            {
                return;
            }

            heatTreatmentController.CompleteHeatTreatment();
        }

        public void AttachSelectedHandle()
        {
            if (activeMetalWorkpiece == null || handleAttachmentController == null)
            {
                return;
            }

            handleAttachmentController.AttachSelectedHandle(activeMetalWorkpiece);
        }

        public void CompleteSwordCrafting()
        {
            if (activeMetalWorkpiece == null || activeMetalWorkpiece.IsBroken)
            {
                MarkCraftingFailed();
                return;
            }

            SwordHandleData swordHandleData = ResolveSwordHandleData();
            if (swordHandleData == null)
            {
                return;
            }

            if (swordQualityCalculator == null)
            {
                swordQualityCalculator = GetComponent<SwordQualityCalculator>();
            }

            if (swordQualityCalculator == null)
            {
                return;
            }

            activeMetalWorkpiece.SetSwordName(swordName);
            float heatTreatmentScore = heatTreatmentController == null ? 0f : heatTreatmentController.HeatTreatmentScore;
            completedQualityResult = swordQualityCalculator.CalculateFinalQuality(activeMetalWorkpiece, swordHandleData, heatTreatmentScore);
            completedSwordData = CreateSwordData(completedQualityResult, swordHandleData);
            currentCraftingStep = SwordCraftingStep.Completed;
        }

        public SwordData GetCompletedSwordData()
        {
            return completedSwordData;
        }

        public void ResetCraftingProcess()
        {
            completedSwordData = null;
            completedQualityResult = null;
            currentCraftingStep = activeMetalWorkpiece == null ? SwordCraftingStep.None : SwordCraftingStep.HeatingMetal;
        }

        public void MarkCraftingFailed()
        {
            currentCraftingStep = SwordCraftingStep.Failed;
        }

        public void ResetCraftingStep()
        {
            currentCraftingStep = activeMetalWorkpiece == null ? SwordCraftingStep.None : SwordCraftingStep.HeatingMetal;
        }

        private SwordHandleData ResolveSwordHandleData()
        {
            if (activeMetalWorkpiece != null && activeMetalWorkpiece.AttachedSwordHandle != null)
            {
                return activeMetalWorkpiece.AttachedSwordHandle;
            }

            if (handleAttachmentController != null && handleAttachmentController.AttachedSwordHandle != null)
            {
                return handleAttachmentController.AttachedSwordHandle;
            }

            return handleAttachmentController == null ? null : handleAttachmentController.SelectedSwordHandle;
        }

        private SwordData CreateSwordData(SwordQualityResult qualityResult, SwordHandleData swordHandleData)
        {
            SwordData swordData = new SwordData();
            swordData.swordName = string.IsNullOrWhiteSpace(swordName) ? activeMetalWorkpiece.SwordName : swordName;
            swordData.materialName = activeMetalWorkpiece.MaterialName;
            swordData.handleName = swordHandleData == null ? "" : swordHandleData.HandleDisplayName;
            swordData.qualityGrade = qualityResult.qualityGrade;
            swordData.qualityScore = qualityResult.totalScore;
            swordData.taleCounter = swordQualityCalculator.GetTaleCounterForGrade(qualityResult.qualityGrade);
            swordData.activity = 0f;
            swordData.craftingParticipantNames = new List<string>(craftingParticipantNames);
            return swordData;
        }
    }
}
