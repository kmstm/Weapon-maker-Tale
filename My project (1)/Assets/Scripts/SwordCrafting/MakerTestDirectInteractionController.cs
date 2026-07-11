using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class MakerTestDirectInteractionController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera craftingCamera;
        [SerializeField] private SwordCraftingManager swordCraftingManager;
        [SerializeField] private Forge forge;
        [SerializeField] private Anvil anvil;
        [SerializeField] private BlueprintDrawingDesk blueprintDrawingDesk;
        [SerializeField] private QuenchingWaterTank quenchingWaterTank;
        [SerializeField] private HeatTreatmentController heatTreatmentController;
        [SerializeField] private HandleAttachmentController handleAttachmentController;
        [SerializeField] private MetalWorkpiece activeMetalWorkpiece;
        [SerializeField] private HammerInputController hammerInputController;
        [SerializeField] private TextMesh statusTextMesh;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform handPlacementPoint;
        [SerializeField] private float interactionRange = 4f;
        [SerializeField] private float dropDistanceFromPlayer = 1.4f;
        [SerializeField] private float metalDropHeightOffset = 0.2f;
        [SerializeField] private bool startWithMetalInHand;

        [Header("Runtime State")]
        [SerializeField] private MakerTestInteractionAction selectedTool = MakerTestInteractionAction.SelectHammerTool;
        [SerializeField] private MetalWorkpiece carriedMetalWorkpiece;

        private void Start()
        {
            SelectHammerTool();

            if (startWithMetalInHand && activeMetalWorkpiece != null)
            {
                PickUpMetalWorkpiece(activeMetalWorkpiece);
            }
        }

        private void Update()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                UpdateStatusBoard();
                return;
            }

            if (SwordCraftingMouseInput.IsInteractPressedThisFrame())
            {
                TryInteractWithWorldObject();
            }

            UpdateStatusBoard();
        }

        private void TryInteractWithWorldObject()
        {
            Camera cameraForRaycast = craftingCamera != null ? craftingCamera : Camera.main;
            if (cameraForRaycast == null)
            {
                return;
            }

            Ray ray = cameraForRaycast.ScreenPointToRay(SwordCraftingMouseInput.GetMousePosition());
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
            {
                DropCarriedMetalInFrontOfPlayer();
                return;
            }

            MakerTestInteractable interactable = hit.collider.GetComponentInParent<MakerTestInteractable>();
            if (interactable != null)
            {
                ExecuteInteraction(ResolveInteractionAction(interactable), interactable.transform);
                return;
            }

            MetalWorkpiece clickedMetalWorkpiece = hit.collider.GetComponentInParent<MetalWorkpiece>();
            if (clickedMetalWorkpiece != null && carriedMetalWorkpiece == null && IsWithinInteractionRange(clickedMetalWorkpiece.transform.position))
            {
                PickUpLooseMetalWorkpiece(clickedMetalWorkpiece);
                return;
            }

            if (carriedMetalWorkpiece != null && IsWithinInteractionRange(hit.point))
            {
                DropCarriedMetalAtWorldPoint(hit.point);
                return;
            }

            if (carriedMetalWorkpiece != null)
            {
                DropCarriedMetalInFrontOfPlayer();
            }
        }

        private MakerTestInteractionAction ResolveInteractionAction(MakerTestInteractable interactable)
        {
            if (interactable == null)
            {
                return MakerTestInteractionAction.None;
            }

            if (interactable.GetComponent<Forge>() != null)
            {
                return MakerTestInteractionAction.StartHeatTreatment;
            }

            if (interactable.GetComponent<Anvil>() != null)
            {
                return MakerTestInteractionAction.MoveMetalToAnvil;
            }

            if (interactable.GetComponent<BlueprintDrawingDesk>() != null)
            {
                return MakerTestInteractionAction.OpenBlueprintDesk;
            }

            if (interactable.GetComponent<QuenchingWaterTank>() != null)
            {
                return MakerTestInteractionAction.QuenchMetal;
            }

            return interactable.InteractionAction;
        }

        private void ExecuteInteraction(MakerTestInteractionAction action, Transform interactionTransform)
        {
            if (interactionTransform != null && !IsWithinInteractionRange(interactionTransform.position))
            {
                return;
            }

            switch (action)
            {
                case MakerTestInteractionAction.SelectHammerTool:
                    SelectHammerTool();
                    break;
                case MakerTestInteractionAction.SelectRefiningTool:
                    SelectRefiningTool();
                    break;
                case MakerTestInteractionAction.MoveMetalToAnvil:
                    ToggleMetalOnAnvil();
                    break;
                case MakerTestInteractionAction.OpenBlueprintDesk:
                    BlueprintDrawingDesk drawingDesk = GetBlueprintDrawingDeskForInteraction(interactionTransform);
                    if (drawingDesk != null)
                    {
                        drawingDesk.ToggleDesk();
                    }
                    break;
                case MakerTestInteractionAction.StartHeatTreatment:
                    ToggleMetalInForge();
                    break;
                case MakerTestInteractionAction.QuenchMetal:
                    ToggleMetalInWater();
                    break;
                case MakerTestInteractionAction.AttachHandle:
                    if (swordCraftingManager != null)
                    {
                        swordCraftingManager.AttachSelectedHandle();
                    }
                    break;
                case MakerTestInteractionAction.CompleteSword:
                    PlaceCarriedMetalOnFinishBoxAndComplete(interactionTransform);
                    break;
            }
        }

        private BlueprintDrawingDesk GetBlueprintDrawingDeskForInteraction(Transform interactionTransform)
        {
            if (interactionTransform == null)
            {
                return null;
            }

            BlueprintDrawingDesk drawingDesk = interactionTransform.GetComponentInParent<BlueprintDrawingDesk>();
            if (drawingDesk == null)
            {
                drawingDesk = interactionTransform.GetComponentInChildren<BlueprintDrawingDesk>();
            }

            return drawingDesk;
        }

        private void SelectHammerTool()
        {
            selectedTool = MakerTestInteractionAction.SelectHammerTool;

            if (swordCraftingManager != null)
            {
                swordCraftingManager.SwitchToHammeringStep();
            }
        }

        private void SelectRefiningTool()
        {
            selectedTool = MakerTestInteractionAction.SelectRefiningTool;

            if (swordCraftingManager != null)
            {
                swordCraftingManager.SwitchToRefiningStep();
            }
        }

        private void ToggleMetalOnAnvil()
        {
            if (swordCraftingManager == null || anvil == null)
            {
                return;
            }

            if (carriedMetalWorkpiece != null)
            {
                PlaceCarriedMetalOnAnvil();
                return;
            }

            MetalWorkpiece metalWorkpieceOnAnvil = anvil.RemoveMetalWorkpiece();
            if (metalWorkpieceOnAnvil != null)
            {
                PickUpMetalWorkpiece(metalWorkpieceOnAnvil);
            }
        }

        private void ToggleMetalInForge()
        {
            if (swordCraftingManager == null || forge == null)
            {
                return;
            }

            if (carriedMetalWorkpiece != null)
            {
                PlaceCarriedMetalInForge();
                return;
            }

            MetalWorkpiece metalWorkpieceInForge = swordCraftingManager.RemoveMetalFromForge();
            if (metalWorkpieceInForge != null)
            {
                PickUpMetalWorkpiece(metalWorkpieceInForge);
            }
        }

        private void ToggleMetalInWater()
        {
            if (swordCraftingManager == null || heatTreatmentController == null || quenchingWaterTank == null)
            {
                return;
            }

            if (carriedMetalWorkpiece != null)
            {
                PlaceCarriedMetalInWater();
                return;
            }

            MetalWorkpiece metalWorkpieceInWater = quenchingWaterTank.RemoveMetalWorkpiece();
            if (metalWorkpieceInWater != null)
            {
                PickUpMetalWorkpiece(metalWorkpieceInWater);
                if (swordCraftingManager != null)
                {
                    swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpieceInWater);
                }
            }
        }

        private void PlaceCarriedMetalOnAnvil()
        {
            if (carriedMetalWorkpiece == null || anvil == null || anvil.HasMetalWorkpiece())
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = carriedMetalWorkpiece;
            ReleaseCarriedMetalParent();
            anvil.PlaceMetalWorkpiece(metalWorkpiece);
            swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);

            if (selectedTool == MakerTestInteractionAction.SelectRefiningTool)
            {
                swordCraftingManager.SwitchToRefiningStep();
            }
            else
            {
                swordCraftingManager.SwitchToHammeringStep();
            }
        }

        private void PlaceCarriedMetalInForge()
        {
            if (carriedMetalWorkpiece == null || forge == null || forge.HasMetalWorkpiece())
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = carriedMetalWorkpiece;
            ReleaseCarriedMetalParent();
            swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);
            swordCraftingManager.StartHeatTreatment();
        }

        private void PlaceCarriedMetalInWater()
        {
            if (carriedMetalWorkpiece == null || heatTreatmentController == null || quenchingWaterTank == null || quenchingWaterTank.HasMetalWorkpiece())
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = carriedMetalWorkpiece;
            ReleaseCarriedMetalParent();
            heatTreatmentController.QuenchMetalWorkpiece(metalWorkpiece);
            if (swordCraftingManager != null)
            {
                swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);
                swordCraftingManager.SwitchToFinishingStep();
            }
        }

        private void PlaceCarriedMetalOnFinishBoxAndComplete(Transform finishBoxTransform)
        {
            if (carriedMetalWorkpiece == null || swordCraftingManager == null || finishBoxTransform == null)
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = carriedMetalWorkpiece;
            ReleaseCarriedMetalParent();
            SetMetalWorkpieceWorldPosition(metalWorkpiece, GetFinishPlacementPosition(finishBoxTransform));
            metalWorkpiece.transform.rotation = finishBoxTransform.rotation;
            swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);
            swordCraftingManager.SwitchToFinishingStep();
            swordCraftingManager.CompleteSwordCrafting();
        }

        private Vector3 GetFinishPlacementPosition(Transform finishBoxTransform)
        {
            Renderer finishRenderer = finishBoxTransform.GetComponentInChildren<Renderer>();
            if (finishRenderer != null)
            {
                return finishRenderer.bounds.center + Vector3.up * (finishRenderer.bounds.extents.y + metalDropHeightOffset);
            }

            return finishBoxTransform.position + Vector3.up * metalDropHeightOffset;
        }

        private void PickUpLooseMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return;
            }

            PickUpMetalWorkpiece(metalWorkpiece);
            activeMetalWorkpiece = metalWorkpiece;
            if (swordCraftingManager != null)
            {
                swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);
            }
        }

        private void PickUpMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || handPlacementPoint == null)
            {
                return;
            }

            RemoveMetalFromCurrentStation(metalWorkpiece);
            carriedMetalWorkpiece = metalWorkpiece;
            Transform metalTransform = metalWorkpiece.transform;
            metalTransform.SetParent(handPlacementPoint);
            metalTransform.localPosition = Vector3.zero;
            metalTransform.localRotation = Quaternion.identity;
            SetMetalCollidersEnabled(metalWorkpiece, false);
        }

        private void DropCarriedMetalAtWorldPoint(Vector3 worldPoint)
        {
            if (carriedMetalWorkpiece == null)
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = carriedMetalWorkpiece;
            ReleaseCarriedMetalParent();
            SetMetalWorkpieceWorldPosition(metalWorkpiece, worldPoint + Vector3.up * metalDropHeightOffset);

            if (swordCraftingManager != null)
            {
                swordCraftingManager.SetActiveMetalWorkpiece(metalWorkpiece);
            }
        }

        private void DropCarriedMetalInFrontOfPlayer()
        {
            if (carriedMetalWorkpiece == null)
            {
                return;
            }

            Transform referenceTransform = playerTransform != null ? playerTransform : transform;
            Vector3 dropPosition = referenceTransform.position + referenceTransform.forward * dropDistanceFromPlayer;
            DropCarriedMetalAtWorldPoint(dropPosition);
        }

        private void SetMetalWorkpieceWorldPosition(MetalWorkpiece metalWorkpiece, Vector3 worldPosition)
        {
            if (metalWorkpiece == null)
            {
                return;
            }

            metalWorkpiece.transform.position = worldPosition;
        }

        private void RemoveMetalFromCurrentStation(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return;
            }

            if (anvil != null && anvil.GetCurrentMetalWorkpiece() == metalWorkpiece)
            {
                anvil.RemoveMetalWorkpiece();
            }

            if (forge != null && forge.CurrentMetalWorkpiece == metalWorkpiece)
            {
                forge.RemoveMetalWorkpiece();
            }

            if (quenchingWaterTank != null && quenchingWaterTank.CurrentMetalWorkpiece == metalWorkpiece)
            {
                quenchingWaterTank.RemoveMetalWorkpiece();
            }
        }

        private void ReleaseCarriedMetalParent()
        {
            if (carriedMetalWorkpiece == null)
            {
                return;
            }

            SetMetalCollidersEnabled(carriedMetalWorkpiece, true);
            carriedMetalWorkpiece.transform.SetParent(null);
            carriedMetalWorkpiece = null;
        }

        private void SetMetalCollidersEnabled(MetalWorkpiece metalWorkpiece, bool value)
        {
            if (metalWorkpiece == null)
            {
                return;
            }

            Collider[] colliders = metalWorkpiece.GetComponentsInChildren<Collider>();
            for (int colliderIndex = 0; colliderIndex < colliders.Length; colliderIndex++)
            {
                Collider collider = colliders[colliderIndex];
                if (collider == null)
                {
                    continue;
                }

                if (value && metalWorkpiece.GetComponent<MeshCollider>() != null && !(collider is MeshCollider))
                {
                    collider.enabled = false;
                    continue;
                }

                collider.enabled = value;
            }
        }

        private bool IsWithinInteractionRange(Vector3 worldPosition)
        {
            if (playerTransform == null)
            {
                return true;
            }

            return Vector3.Distance(playerTransform.position, worldPosition) <= interactionRange;
        }

        private void UpdateStatusBoard()
        {
            if (statusTextMesh == null || activeMetalWorkpiece == null || swordCraftingManager == null)
            {
                if (statusTextMesh != null)
                {
                    statusTextMesh.text =
                "Maker_Test Direct 3D\n" +
                "Tool: " + GetSelectedToolName() + "\n" +
                "Hand: " + GetCarriedMetalText() + "\n" +
                "Blueprint: " + GetBlueprintStateText() + "\n" +
                "Choose one metal behind player.\n" +
                "Look at metal and press F to pick up.";
                }

                return;
            }

            SwordData swordData = swordCraftingManager.GetCompletedSwordData();
            string completedText = swordData == null
                ? "Completed: No"
                : "Completed: " + swordData.qualityGrade + " / " + swordData.qualityScore.ToString("0.0") + " / Tale " + swordData.taleCounter.ToString("0");

            statusTextMesh.text =
                "Maker_Test Direct 3D\n" +
                "Tool: " + GetSelectedToolName() + "\n" +
                "Hand: " + GetCarriedMetalText() + "\n" +
                "Blueprint: " + GetBlueprintStateText() + "\n" +
                "Step: " + swordCraftingManager.CurrentCraftingStep + "\n" +
                "Temperature: " + activeMetalWorkpiece.CurrentTemperature.ToString("0") + "\n" +
                "Metal State: " + activeMetalWorkpiece.CurrentTemperatureState + "\n" +
                "Shape: " + activeMetalWorkpiece.GetShapeMatchScore().ToString("0") +
                " Smooth: " + activeMetalWorkpiece.GetSmoothnessScore().ToString("0") +
                " Sharp: " + activeMetalWorkpiece.GetSharpnessScore().ToString("0") + "\n" +
                "Hammer Hits: " + GetHammerHitCountText() +
                " Last Power: " + GetLastHammerPowerText() + "\n" +
                "Heat Score: " + (heatTreatmentController == null ? 0f : heatTreatmentController.HeatTreatmentScore).ToString("0") + "\n" +
                "Handle: " + GetHandleStateText() + "\n" +
                completedText;
        }

        private string GetSelectedToolName()
        {
            return selectedTool == MakerTestInteractionAction.SelectRefiningTool ? "File / Refining" : "Hammer";
        }

        private string GetCarriedMetalText()
        {
            return carriedMetalWorkpiece == null ? "Empty" : carriedMetalWorkpiece.name;
        }

        private string GetBlueprintStateText()
        {
            if (blueprintDrawingDesk == null)
            {
                return "No desk";
            }

            return blueprintDrawingDesk.HasBlueprintInk ? "Drawn" : "Blank";
        }

        private string GetHandleStateText()
        {
            if (activeMetalWorkpiece != null && activeMetalWorkpiece.AttachedSwordHandle != null)
            {
                return activeMetalWorkpiece.AttachedSwordHandle.HandleDisplayName;
            }

            return handleAttachmentController != null && handleAttachmentController.HasSelectedHandle() ? "Ready" : "None";
        }

        private string GetHammerHitCountText()
        {
            return hammerInputController == null ? "0" : hammerInputController.TotalHammerHitCount.ToString();
        }

        private string GetLastHammerPowerText()
        {
            return hammerInputController == null ? "0%" : Mathf.RoundToInt(hammerInputController.LastHammerPower * 100f).ToString() + "%";
        }
    }
}
