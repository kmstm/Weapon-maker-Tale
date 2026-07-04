using System.Collections.Generic;
using BlacksmithStory.Calculators;
using BlacksmithStory.Data;
using UnityEngine;

namespace BlacksmithStory.Managers
{
    public class CraftingCycleManager : MonoBehaviour
    {
        [Header("Tunable Values")]
        [SerializeField] private int baseStat = 5;
        [SerializeField] private int maxStageScore = 10;
        [SerializeField] private float idealHeat = 0.72f;
        [SerializeField] private int maxBlueprintPoints = 24;
        [SerializeField] private int maxHammerHits = 10;

        [Header("Runtime State")]
        [SerializeField] private BlacksmithCraftStage currentStage = BlacksmithCraftStage.Commission;
        [SerializeField] private string swordName = "Unnamed Sword";
        [SerializeField] private string makerSignature = "";
        [SerializeField] private string colorName = "Blue lacquer";
        [SerializeField] private float heatAmount;
        [SerializeField] private int hammerHits;
        [SerializeField] private float polishAmount;

        private readonly List<Vector2> blueprintPoints = new List<Vector2>();
        private readonly List<MaterialChoice> materials = new List<MaterialChoice>();
        private SwordStatCalculator calculator;
        private MaterialChoice selectedMaterial;
        private ForgedSwordData completedSword;

        public BlacksmithCraftStage CurrentStage { get { return currentStage; } }
        public string SwordName { get { return swordName; } set { swordName = string.IsNullOrWhiteSpace(value) ? "Unnamed Sword" : value; } }
        public string MakerSignature { get { return makerSignature; } set { makerSignature = value ?? ""; } }
        public string ColorName { get { return colorName; } set { colorName = value ?? ""; } }
        public float HeatAmount { get { return heatAmount; } }
        public int HammerHits { get { return hammerHits; } }
        public float PolishAmount { get { return polishAmount; } }
        public IReadOnlyList<Vector2> BlueprintPoints { get { return blueprintPoints; } }
        public IReadOnlyList<MaterialChoice> Materials { get { return materials; } }
        public MaterialChoice SelectedMaterial { get { return selectedMaterial; } }
        public ForgedSwordData CompletedSword { get { return completedSword; } }
        public int MaxBlueprintPoints { get { return maxBlueprintPoints; } }
        public int MaxHammerHits { get { return maxHammerHits; } }

        private void Awake()
        {
            calculator = new SwordStatCalculator(baseStat, maxStageScore);
            EnsureDefaultMaterials();
            selectedMaterial = materials[0];
        }

        public void ResetCycle()
        {
            currentStage = BlacksmithCraftStage.Commission;
            swordName = "Unnamed Sword";
            makerSignature = "";
            colorName = "Blue lacquer";
            heatAmount = 0f;
            hammerHits = 0;
            polishAmount = 0f;
            blueprintPoints.Clear();
            selectedMaterial = materials.Count > 0 ? materials[0] : null;
            completedSword = null;
        }

        public void AcceptCommission()
        {
            currentStage = BlacksmithCraftStage.Blueprint;
        }

        public bool AddBlueprintPoint(Vector2 normalizedPoint)
        {
            if (currentStage != BlacksmithCraftStage.Blueprint || blueprintPoints.Count >= maxBlueprintPoints)
            {
                return false;
            }

            blueprintPoints.Add(new Vector2(Mathf.Clamp01(normalizedPoint.x), Mathf.Clamp01(normalizedPoint.y)));
            return true;
        }

        public void ClearBlueprint()
        {
            if (currentStage == BlacksmithCraftStage.Blueprint)
            {
                blueprintPoints.Clear();
            }
        }

        public void FinishBlueprint()
        {
            if (currentStage == BlacksmithCraftStage.Blueprint && blueprintPoints.Count >= 2)
            {
                currentStage = BlacksmithCraftStage.Material;
            }
        }

        public void SelectMaterial(int index)
        {
            if (materials.Count == 0)
            {
                return;
            }

            selectedMaterial = materials[Mathf.Clamp(index, 0, materials.Count - 1)];
        }

        public void FinishMaterialSelection()
        {
            if (currentStage == BlacksmithCraftStage.Material)
            {
                currentStage = BlacksmithCraftStage.Heating;
            }
        }

        public void AddHeat(float amount)
        {
            if (currentStage == BlacksmithCraftStage.Heating)
            {
                heatAmount = Mathf.Clamp01(heatAmount + amount);
            }
        }

        public void FinishHeating()
        {
            if (currentStage == BlacksmithCraftStage.Heating)
            {
                currentStage = BlacksmithCraftStage.Hammering;
            }
        }

        public void AddHammerHit()
        {
            if (currentStage == BlacksmithCraftStage.Hammering)
            {
                hammerHits = Mathf.Clamp(hammerHits + 1, 0, maxHammerHits);
            }
        }

        public void FinishHammering()
        {
            if (currentStage == BlacksmithCraftStage.Hammering && hammerHits > 0)
            {
                currentStage = BlacksmithCraftStage.Polishing;
            }
        }

        public void AddPolish(float amount)
        {
            if (currentStage == BlacksmithCraftStage.Polishing)
            {
                polishAmount = Mathf.Clamp01(polishAmount + amount);
            }
        }

        public void FinishPolishing()
        {
            if (currentStage == BlacksmithCraftStage.Polishing)
            {
                currentStage = BlacksmithCraftStage.Painting;
            }
        }

        public void FinishPainting()
        {
            if (currentStage == BlacksmithCraftStage.Painting)
            {
                currentStage = BlacksmithCraftStage.Signing;
            }
        }

        public ForgedSwordData CompleteSword(CommissionData commission)
        {
            if (currentStage != BlacksmithCraftStage.Signing)
            {
                return completedSword;
            }

            SwordStats stats = calculator.Calculate(
                commission,
                selectedMaterial,
                blueprintPoints,
                GetHeatQuality(),
                hammerHits,
                polishAmount,
                colorName,
                makerSignature);

            string evaluation = calculator.Evaluate(commission, stats);
            completedSword = new ForgedSwordData(swordName, makerSignature, colorName, commission, selectedMaterial, stats, evaluation);
            currentStage = BlacksmithCraftStage.Complete;
            return completedSword;
        }

        public void DeliverSword()
        {
            if (currentStage == BlacksmithCraftStage.Complete)
            {
                currentStage = BlacksmithCraftStage.Delivery;
            }
        }

        public void FinishEvaluation()
        {
            if (currentStage == BlacksmithCraftStage.Delivery)
            {
                currentStage = BlacksmithCraftStage.Evaluation;
            }
        }

        public float GetHeatQuality()
        {
            return Mathf.Clamp01(1f - Mathf.Abs(idealHeat - heatAmount) / Mathf.Max(idealHeat, 1f - idealHeat));
        }

        private void EnsureDefaultMaterials()
        {
            if (materials.Count > 0)
            {
                return;
            }

            materials.Add(new MaterialChoice("Soft iron", 4, 1, 1));
            materials.Add(new MaterialChoice("Steel", 2, 4, 0));
            materials.Add(new MaterialChoice("Silver alloy", 1, 1, 4));
        }
    }
}
