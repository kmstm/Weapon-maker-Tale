using BlacksmithStory.SwordCrafting;
using UnityEngine;

namespace BlacksmithStory.UI
{
    public class SwordHeatingStatusUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SwordCraftingManager swordCraftingManager;
        [SerializeField] private MetalWorkpiece fallbackMetalWorkpiece;

        [Header("Layout")]
        [SerializeField] private bool showOnScreen;
        [SerializeField] private Vector2 panelPosition = new Vector2(20f, 20f);
        [SerializeField] private Vector2 panelSize = new Vector2(300f, 190f);

        private void Awake()
        {
            if (swordCraftingManager == null)
            {
                swordCraftingManager = FindFirstObjectByType<SwordCraftingManager>();
            }
        }

        private void OnGUI()
        {
            if (!showOnScreen)
            {
                return;
            }

            MetalWorkpiece displayedMetalWorkpiece = GetDisplayedMetalWorkpiece();

            GUILayout.BeginArea(new Rect(panelPosition, panelSize), GUI.skin.box);
            GUILayout.Label("Sword Crafting Status");

            if (displayedMetalWorkpiece == null)
            {
                GUILayout.Label("Metal workpiece: None");
                GUILayout.EndArea();
                return;
            }

            GUILayout.Label("Step: " + GetCurrentCraftingStepText());
            GUILayout.Label("Temperature: " + Mathf.RoundToInt(displayedMetalWorkpiece.CurrentTemperature));
            GUILayout.Label("State: " + displayedMetalWorkpiece.CurrentTemperatureState);
            GUILayout.Label("Shape match: " + displayedMetalWorkpiece.GetShapeMatchScore().ToString("0.0"));
            GUILayout.Label("Smoothness: " + displayedMetalWorkpiece.GetSmoothnessScore().ToString("0.0"));
            GUILayout.Label("Sharpness: " + displayedMetalWorkpiece.GetSharpnessScore().ToString("0.0"));
            DrawCompletedSwordData();
            GUILayout.EndArea();
        }

        private MetalWorkpiece GetDisplayedMetalWorkpiece()
        {
            if (swordCraftingManager != null && swordCraftingManager.ActiveMetalWorkpiece != null)
            {
                return swordCraftingManager.ActiveMetalWorkpiece;
            }

            return fallbackMetalWorkpiece;
        }

        private string GetCurrentCraftingStepText()
        {
            return swordCraftingManager == null ? "No Manager" : swordCraftingManager.CurrentCraftingStep.ToString();
        }

        private void DrawCompletedSwordData()
        {
            if (swordCraftingManager == null || swordCraftingManager.GetCompletedSwordData() == null)
            {
                return;
            }

            SwordData swordData = swordCraftingManager.GetCompletedSwordData();
            GUILayout.Space(6f);
            GUILayout.Label("Completed: " + swordData.swordName);
            GUILayout.Label("Grade: " + swordData.qualityGrade + " / Score: " + swordData.qualityScore.ToString("0.0"));
            GUILayout.Label("Tale Counter: " + swordData.taleCounter.ToString("0.0"));
        }
    }
}
