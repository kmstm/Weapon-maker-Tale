using BlacksmithStory.Data;
using BlacksmithStory.Calculators;
using BlacksmithStory.Managers;
using UnityEngine;

namespace BlacksmithStory.UI
{
    public class BlacksmithCycleUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private bool showOnScreen;
        [SerializeField] private Vector2 panelSize = new Vector2(760f, 620f);
        [SerializeField] private float stageButtonHeight = 34f;

        [Header("Step Amounts")]
        [SerializeField] private float heatButtonAmount = 0.12f;
        [SerializeField] private float polishButtonAmount = 0.14f;

        private CommissionManager commissionManager;
        private CraftingCycleManager cycleManager;
        private SwordRecordManager recordManager;
        private string lastSaveMessage = "";
        private string swordNameInput = "First Sword";
        private string signatureInput = "";
        private string colorInput = "Blue lacquer";
        private string lastPreviewStory = "";
        private Texture2D lineTexture;

        private void Awake()
        {
            commissionManager = GetComponent<CommissionManager>();
            cycleManager = GetComponent<CraftingCycleManager>();
            recordManager = GetComponent<SwordRecordManager>();

            lineTexture = new Texture2D(1, 1);
            lineTexture.SetPixel(0, 0, Color.white);
            lineTexture.Apply();
        }

        private void OnGUI()
        {
            if (!showOnScreen)
            {
                return;
            }

            if (commissionManager == null || cycleManager == null || recordManager == null)
            {
                return;
            }

            Rect panelRect = new Rect(
                (Screen.width - panelSize.x) * 0.5f,
                (Screen.height - panelSize.y) * 0.5f,
                panelSize.x,
                panelSize.y);

            GUI.Box(panelRect, "");
            GUILayout.BeginArea(new Rect(panelRect.x + 18f, panelRect.y + 16f, panelRect.width - 36f, panelRect.height - 32f));
            DrawHeader();
            GUILayout.Space(8f);
            DrawCurrentStage();
            GUILayout.Space(8f);
            DrawFooter();
            GUILayout.EndArea();
        }

        private void DrawHeader()
        {
            GUILayout.Label("Blacksmith Story - First Crafting Cycle");
            GUILayout.Label("Current stage: " + cycleManager.CurrentStage);
            CommissionData commission = commissionManager.CurrentCommission;
            if (commission != null)
            {
                GUILayout.Label("Commission: " + commission.ClientName + " / " + commission.IntendedUse + " / " + commission.RewardGold + "G");
                GUILayout.Label(commission.RequestText);
            }
        }

        private void DrawCurrentStage()
        {
            switch (cycleManager.CurrentStage)
            {
                case BlacksmithCraftStage.Commission:
                    DrawCommissionStage();
                    break;
                case BlacksmithCraftStage.Blueprint:
                    DrawBlueprintStage();
                    break;
                case BlacksmithCraftStage.Material:
                    DrawMaterialStage();
                    break;
                case BlacksmithCraftStage.Heating:
                    DrawHeatingStage();
                    break;
                case BlacksmithCraftStage.Hammering:
                    DrawHammeringStage();
                    break;
                case BlacksmithCraftStage.Polishing:
                    DrawPolishingStage();
                    break;
                case BlacksmithCraftStage.Painting:
                    DrawPaintingStage();
                    break;
                case BlacksmithCraftStage.Signing:
                    DrawSigningStage();
                    break;
                case BlacksmithCraftStage.Complete:
                    DrawCompleteStage();
                    break;
                case BlacksmithCraftStage.Delivery:
                    DrawDeliveryStage();
                    break;
                case BlacksmithCraftStage.Evaluation:
                    DrawEvaluationStage();
                    break;
            }
        }

        private void DrawCommissionStage()
        {
            GUILayout.Label("Choose a commission and begin the cycle.");
            for (int i = 0; i < commissionManager.StarterCommissions.Count; i++)
            {
                CommissionData commission = commissionManager.StarterCommissions[i];
                if (GUILayout.Button(commission.ClientName + " - " + commission.IntendedUse, GUILayout.Height(stageButtonHeight)))
                {
                    commissionManager.SelectCommission(i);
                }
            }

            GUILayout.Space(8f);
            if (GUILayout.Button("Accept commission", GUILayout.Height(stageButtonHeight)))
            {
                lastSaveMessage = "";
                lastPreviewStory = "";
                cycleManager.AcceptCommission();
            }
        }

        private void DrawBlueprintStage()
        {
            GUILayout.Label("Click inside the center box to place 2D blueprint points. At least 2 points are required.");
            Rect canvasRect = GUILayoutUtility.GetRect(620f, 260f, GUILayout.ExpandWidth(true));
            GUI.Box(canvasRect, "Blueprint");
            DrawBlueprintLines(canvasRect);
            HandleBlueprintInput(canvasRect);

            GUILayout.Label("Point count: " + cycleManager.BlueprintPoints.Count + " / " + cycleManager.MaxBlueprintPoints);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear blueprint", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.ClearBlueprint();
            }

            GUI.enabled = cycleManager.BlueprintPoints.Count >= 2;
            if (GUILayout.Button("Confirm blueprint", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishBlueprint();
            }
            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private void DrawMaterialStage()
        {
            GUILayout.Label("Choose one material. Materials only add simple stat bonuses.");
            for (int i = 0; i < cycleManager.Materials.Count; i++)
            {
                MaterialChoice material = cycleManager.Materials[i];
                string prefix = cycleManager.SelectedMaterial == material ? "[Selected] " : "";
                if (GUILayout.Button(prefix + material.MaterialName + "  durability+" + material.DurabilityBonus + " power+" + material.PowerBonus + " elegance+" + material.EleganceBonus, GUILayout.Height(stageButtonHeight)))
                {
                    cycleManager.SelectMaterial(i);
                }
            }

            if (GUILayout.Button("Confirm material", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishMaterialSelection();
            }
        }

        private void DrawHeatingStage()
        {
            GUILayout.Label("Heat the blade. Around 70 percent gives the best quality.");
            GUILayout.HorizontalSlider(cycleManager.HeatAmount, 0f, 1f);
            GUILayout.Label("Heat: " + Mathf.RoundToInt(cycleManager.HeatAmount * 100f) + "% / quality: " + Mathf.RoundToInt(cycleManager.GetHeatQuality() * 100f) + "%");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Add heat", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.AddHeat(heatButtonAmount);
            }

            if (GUILayout.Button("Finish heating", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishHeating();
            }
            GUILayout.EndHorizontal();
        }

        private void DrawHammeringStage()
        {
            GUILayout.Label("Shape the blade with hammer hits. This version records only the hit count.");
            GUILayout.Label("Hammer hits: " + cycleManager.HammerHits + " / " + cycleManager.MaxHammerHits);
            GUILayout.BeginHorizontal();
            GUI.enabled = cycleManager.HammerHits < cycleManager.MaxHammerHits;
            if (GUILayout.Button("Hammer", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.AddHammerHit();
            }
            GUI.enabled = cycleManager.HammerHits > 0;
            if (GUILayout.Button("Confirm shape", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishHammering();
            }
            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private void DrawPolishingStage()
        {
            GUILayout.Label("Polish the sword. This is a small value-building step.");
            GUILayout.HorizontalSlider(cycleManager.PolishAmount, 0f, 1f);
            GUILayout.Label("Polish: " + Mathf.RoundToInt(cycleManager.PolishAmount * 100f) + "%");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Polish", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.AddPolish(polishButtonAmount);
            }

            if (GUILayout.Button("Finish polishing", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishPolishing();
            }
            GUILayout.EndHorizontal();
        }

        private void DrawPaintingStage()
        {
            GUILayout.Label("Name the paint or finish.");
            GUILayout.BeginHorizontal();
            GUILayout.Label("Color:", GUILayout.Width(50f));
            colorInput = GUILayout.TextField(colorInput);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Finish painting", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.ColorName = colorInput;
                cycleManager.FinishPainting();
            }
        }

        private void DrawSigningStage()
        {
            GUILayout.Label("Give the sword a name and leave a maker signature.");
            GUILayout.BeginHorizontal();
            GUILayout.Label("Sword:", GUILayout.Width(70f));
            swordNameInput = GUILayout.TextField(swordNameInput);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Sign:", GUILayout.Width(70f));
            signatureInput = GUILayout.TextField(signatureInput);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Complete sword", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.SwordName = swordNameInput;
                cycleManager.MakerSignature = signatureInput;
                cycleManager.ColorName = colorInput;
                cycleManager.CompleteSword(commissionManager.CurrentCommission);
            }
        }

        private void DrawCompleteStage()
        {
            ForgedSwordData sword = cycleManager.CompletedSword;
            if (sword != null)
            {
                GUILayout.Label("Complete: " + sword.SwordName + " / " + sword.Material.MaterialName + " / " + sword.ColorName);
                GUILayout.Label("Power " + sword.Stats.Power + " / durability " + sword.Stats.Durability + " / elegance " + sword.Stats.Elegance + " / story " + sword.Stats.StoryValue);
            }

            if (GUILayout.Button("Deliver", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.DeliverSword();
            }
        }

        private void DrawDeliveryStage()
        {
            GUILayout.Label("The sword has been delivered to the client.");
            if (GUILayout.Button("Check evaluation", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.FinishEvaluation();
            }
        }

        private void DrawEvaluationStage()
        {
            ForgedSwordData sword = cycleManager.CompletedSword;
            if (sword != null)
            {
                GUILayout.Label("Evaluation");
                GUILayout.TextArea(sword.EvaluationText, GUILayout.Height(64f));
                SwordStoryResult story = recordManager.GenerateStory(sword, cycleManager);
                lastPreviewStory = story != null ? story.StoryText : "";
                GUILayout.Label("Generated story");
                GUILayout.TextArea(lastPreviewStory, GUILayout.Height(118f));
                GUILayout.Label("This sword is treated as a crafted work and can now be saved to the record book.");
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save sword record", GUILayout.Height(stageButtonHeight)))
            {
                recordManager.SaveRecord(cycleManager.CompletedSword, cycleManager);
                lastSaveMessage = "Saved: " + recordManager.SavePath;
            }

            if (GUILayout.Button("Next commission", GUILayout.Height(stageButtonHeight)))
            {
                cycleManager.ResetCycle();
            }
            GUILayout.EndHorizontal();
        }

        private void DrawFooter()
        {
            GUILayout.FlexibleSpace();
            GUILayout.Label("Saved sword records: " + recordManager.Records.records.Count);
            if (!string.IsNullOrEmpty(lastSaveMessage))
            {
                GUILayout.Label(lastSaveMessage);
            }
        }

        private void HandleBlueprintInput(Rect canvasRect)
        {
            Event current = Event.current;
            if (current.type != EventType.MouseDown || current.button != 0 || !canvasRect.Contains(current.mousePosition))
            {
                return;
            }

            Vector2 normalized = new Vector2(
                Mathf.InverseLerp(canvasRect.xMin, canvasRect.xMax, current.mousePosition.x),
                Mathf.InverseLerp(canvasRect.yMin, canvasRect.yMax, current.mousePosition.y));

            if (cycleManager.AddBlueprintPoint(normalized))
            {
                current.Use();
            }
        }

        private void DrawBlueprintLines(Rect canvasRect)
        {
            for (int i = 0; i < cycleManager.BlueprintPoints.Count; i++)
            {
                Vector2 current = ToCanvasPoint(canvasRect, cycleManager.BlueprintPoints[i]);
                GUI.DrawTexture(new Rect(current.x - 3f, current.y - 3f, 6f, 6f), lineTexture);

                if (i > 0)
                {
                    Vector2 previous = ToCanvasPoint(canvasRect, cycleManager.BlueprintPoints[i - 1]);
                    DrawLine(previous, current, Color.white, 2f);
                }
            }
        }

        private Vector2 ToCanvasPoint(Rect rect, Vector2 normalized)
        {
            return new Vector2(
                Mathf.Lerp(rect.xMin, rect.xMax, normalized.x),
                Mathf.Lerp(rect.yMin, rect.yMax, normalized.y));
        }

        private void DrawLine(Vector2 start, Vector2 end, Color color, float width)
        {
            Matrix4x4 matrix = GUI.matrix;
            Color oldColor = GUI.color;
            float angle = Vector3.Angle(end - start, Vector2.right);

            if (start.y > end.y)
            {
                angle = -angle;
            }

            GUI.color = color;
            GUIUtility.RotateAroundPivot(angle, start);
            GUI.DrawTexture(new Rect(start.x, start.y - width * 0.5f, Vector2.Distance(start, end), width), lineTexture);
            GUI.matrix = matrix;
            GUI.color = oldColor;
        }
    }
}
