using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace BlacksmithStory.SwordCrafting
{
    [ExecuteAlways]
    public class MakerTestSceneBootstrapper : MonoBehaviour
    {
        [Header("Runtime Setup")]
        [SerializeField] private bool createMapInEditMode = true;
        [SerializeField] private bool spawnPlayerOnAwake = true;

        private const BindingFlags FieldBindingFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        private void OnEnable()
        {
            if (!Application.isPlaying && createMapInEditMode)
            {
                EnsurePreplacedSceneObjects();
                BindExistingSceneObjects();
            }
        }

        private void Awake()
        {
            if (!Application.isPlaying && createMapInEditMode)
            {
                return;
            }

            BindExistingSceneObjects();
        }

        private void BindExistingSceneObjects()
        {
            Transform playerTransform = FindNamedTransform("Maker Test Player");
            Transform handPlacementPoint = playerTransform == null ? null : FindChildTransform(playerTransform, "Player Hand Placement");
            Camera firstPersonCamera = Camera.main;

            if (spawnPlayerOnAwake && playerTransform == null)
            {
                playerTransform = CreatePlayer(firstPersonCamera, out handPlacementPoint);
            }
            else if (playerTransform != null && handPlacementPoint == null)
            {
                handPlacementPoint = CreatePlacementPoint("Player Hand Placement", playerTransform, new Vector3(0.45f, 0.05f, 0.85f));
            }

            if (firstPersonCamera == null)
            {
                firstPersonCamera = CreateFirstPersonCamera(playerTransform);
            }
            else if (playerTransform != null)
            {
                AttachCameraToPlayer(firstPersonCamera.transform, playerTransform);
            }

            MakerTestPlayerController existingPlayerController = playerTransform == null ? null : playerTransform.GetComponent<MakerTestPlayerController>();
            if (existingPlayerController == null && playerTransform != null)
            {
                existingPlayerController = playerTransform.gameObject.AddComponent<MakerTestPlayerController>();
            }

            if (existingPlayerController != null)
            {
                SetPrivateField(existingPlayerController, "cameraTransform", firstPersonCamera == null ? null : firstPersonCamera.transform);
            }

            MetalWorkpiece[] metalWorkpieces = FindObjectsByType<MetalWorkpiece>(FindObjectsSortMode.None);
            Forge forge = FindStationComponent<Forge>("Forge - Press F To Heat", new Vector3(0f, 0.35f, 3.3f));
            Anvil anvil = FindStationComponent<Anvil>("Anvil - Press F To Place Metal", new Vector3(-2.6f, 0.35f, 2.35f));
            BlueprintDrawingDesk blueprintDrawingDesk = FindStationComponent<BlueprintDrawingDesk>("Blueprint Desk - Press F To Draw", new Vector3(-4.35f, 0.38f, 2.35f));
            BlueprintOverlay blueprintOverlay = FindStationComponent<BlueprintOverlay>("Blueprint Overlay On Anvil");
            QuenchingWaterTank quenchingWaterTank = FindStationComponent<QuenchingWaterTank>("Water Tank - Press F To Quench", new Vector3(2.6f, 0.35f, 2.35f));
            HeatTreatmentController heatTreatmentController = FindFirstObjectByType<HeatTreatmentController>();
            HandleAttachmentController handleAttachmentController = FindFirstObjectByType<HandleAttachmentController>();
            SwordQualityCalculator swordQualityCalculator = FindFirstObjectByType<SwordQualityCalculator>();
            SwordCraftingManager swordCraftingManager = FindFirstObjectByType<SwordCraftingManager>();
            HammerInputController hammerInputController = FindFirstObjectByType<HammerInputController>();
            RefiningInputController refiningInputController = FindFirstObjectByType<RefiningInputController>();
            MakerTestDirectInteractionController directInteractionController = FindFirstObjectByType<MakerTestDirectInteractionController>();
            TextMesh statusTextMesh = FindStatusTextMesh();

            for (int metalWorkpieceIndex = 0; metalWorkpieceIndex < metalWorkpieces.Length; metalWorkpieceIndex++)
            {
                ConfigureMetalWorkpiece(metalWorkpieces[metalWorkpieceIndex]);
            }

            SwordHandleData testHandleData = CreateRuntimeHandleData();
            if (handleAttachmentController != null)
            {
                SetPrivateField(handleAttachmentController, "availableSwordHandles", new List<SwordHandleData> { testHandleData });
                handleAttachmentController.SelectSwordHandle(testHandleData);
            }

            if (heatTreatmentController != null)
            {
                SetPrivateField(heatTreatmentController, "targetForge", forge);
                SetPrivateField(heatTreatmentController, "targetQuenchingWaterTank", quenchingWaterTank);
            }

            if (forge != null)
            {
                SetPrivateField(forge, "metalPlacementPoint", FindChildTransform(forge.transform, "Forge Metal Placement"));
                SetPrivateField(forge, "heatingSpeedPerSecond", 110f);
            }

            if (anvil != null)
            {
                Transform anvilMetalPlacementPoint = FindChildTransform(anvil.transform, "Anvil Metal Placement");
                SetLocalPosition(anvilMetalPlacementPoint, new Vector3(0f, 0.65f, 0f));
                SetPrivateField(anvil, "metalPlacementPoint", anvilMetalPlacementPoint);
            }

            if (quenchingWaterTank != null)
            {
                SetPrivateField(quenchingWaterTank, "quenchingPlacementPoint", FindChildTransform(quenchingWaterTank.transform, "Quenching Metal Placement"));
            }

            if (swordCraftingManager != null)
            {
                SetPrivateField(swordCraftingManager, "forge", forge);
                SetPrivateField(swordCraftingManager, "anvil", anvil);
                SetPrivateField(swordCraftingManager, "heatTreatmentController", heatTreatmentController);
                SetPrivateField(swordCraftingManager, "handleAttachmentController", handleAttachmentController);
                SetPrivateField(swordCraftingManager, "swordQualityCalculator", swordQualityCalculator);
                SetPrivateField(swordCraftingManager, "activeMetalWorkpiece", null);
                SetPrivateField(swordCraftingManager, "swordName", "Maker Test Sword");
                SetPrivateField(swordCraftingManager, "craftingParticipantNames", new List<string> { "Single Player Tester" });
            }

            if (anvil != null)
            {
                SetPrivateField(anvil, "craftingCamera", firstPersonCamera);
            }

            if (blueprintOverlay != null)
            {
                blueprintOverlay.Configure(anvil, blueprintDrawingDesk);
            }

            if (hammerInputController != null)
            {
                SetPrivateField(hammerInputController, "targetAnvil", anvil);
                SetPrivateField(hammerInputController, "swordCraftingManager", swordCraftingManager);
            }

            if (refiningInputController != null)
            {
                SetPrivateField(refiningInputController, "targetAnvil", anvil);
                SetPrivateField(refiningInputController, "swordCraftingManager", swordCraftingManager);
                SetPrivateField(refiningInputController, "craftingCamera", firstPersonCamera);
            }

            if (directInteractionController != null)
            {
                SetPrivateField(directInteractionController, "craftingCamera", firstPersonCamera);
                SetPrivateField(directInteractionController, "swordCraftingManager", swordCraftingManager);
                SetPrivateField(directInteractionController, "forge", forge);
                SetPrivateField(directInteractionController, "anvil", anvil);
                SetPrivateField(directInteractionController, "blueprintDrawingDesk", blueprintDrawingDesk);
                SetPrivateField(directInteractionController, "quenchingWaterTank", quenchingWaterTank);
                SetPrivateField(directInteractionController, "heatTreatmentController", heatTreatmentController);
                SetPrivateField(directInteractionController, "handleAttachmentController", handleAttachmentController);
                SetPrivateField(directInteractionController, "activeMetalWorkpiece", null);
                SetPrivateField(directInteractionController, "hammerInputController", hammerInputController);
                SetPrivateField(directInteractionController, "statusTextMesh", statusTextMesh);
                SetPrivateField(directInteractionController, "playerTransform", playerTransform);
                SetPrivateField(directInteractionController, "handPlacementPoint", handPlacementPoint);
            }

            if (directInteractionController != null && handPlacementPoint != null)
            {
                SetPrivateField(directInteractionController, "startWithMetalInHand", false);
            }

            if (swordQualityCalculator != null)
            {
                SetPrivateField(swordQualityCalculator, "blueprintDrawingDesk", blueprintDrawingDesk);
            }
        }

        private Transform CreatePlayer(Camera firstPersonCamera, out Transform handPlacementPoint)
        {
            GameObject playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "Maker Test Player";
            playerObject.transform.position = new Vector3(0f, 0.9f, 0f);
            playerObject.transform.rotation = Quaternion.identity;

            Renderer renderer = playerObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.2f, 0.55f, 0.85f);
            }

            handPlacementPoint = CreatePlacementPoint("Player Hand Placement", playerObject.transform, new Vector3(0.45f, 0.35f, 0.85f));

            MakerTestPlayerController playerController = playerObject.AddComponent<MakerTestPlayerController>();
            if (firstPersonCamera == null)
            {
                firstPersonCamera = CreateFirstPersonCamera(playerObject.transform);
            }
            else
            {
                AttachCameraToPlayer(firstPersonCamera.transform, playerObject.transform);
            }

            SetPrivateField(playerController, "cameraTransform", firstPersonCamera == null ? null : firstPersonCamera.transform);
            return playerObject.transform;
        }

        private Camera CreateFirstPersonCamera(Transform playerTransform)
        {
            GameObject cameraObject = new GameObject("First Person Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            if (playerTransform != null)
            {
                AttachCameraToPlayer(cameraObject.transform, playerTransform);
            }
            else
            {
                cameraObject.transform.position = new Vector3(0f, 1.6f, 0f);
                cameraObject.transform.rotation = Quaternion.identity;
            }

            return camera;
        }

        private void AttachCameraToPlayer(Transform cameraTransform, Transform playerTransform)
        {
            if (cameraTransform == null || playerTransform == null)
            {
                return;
            }

            cameraTransform.SetParent(playerTransform);
            cameraTransform.localPosition = new Vector3(0f, 0.72f, 0f);
            cameraTransform.localRotation = Quaternion.identity;
        }

        private Transform CreatePlacementPoint(string objectName, Transform parent, Vector3 localPosition)
        {
            GameObject placementPointObject = new GameObject(objectName);
            placementPointObject.transform.SetParent(parent);
            placementPointObject.transform.localPosition = localPosition;
            placementPointObject.transform.localRotation = Quaternion.identity;
            placementPointObject.transform.localScale = Vector3.one;
            return placementPointObject.transform;
        }

        private void EnsurePreplacedSceneObjects()
        {
            EnsureLight();
            EnsureGround();

            Transform playerTransform = FindNamedTransform("Maker Test Player");
            if (playerTransform == null)
            {
                playerTransform = CreateEditorPlayer();
            }

            Camera firstPersonCamera = Camera.main;
            if (firstPersonCamera == null)
            {
                firstPersonCamera = CreateFirstPersonCamera(playerTransform);
            }
            else
            {
                AttachCameraToPlayer(firstPersonCamera.transform, playerTransform);
            }

            EnsureMetalWorkpieces();
            EnsureStations();
            EnsureToolsAndFinishObjects();
            EnsureControllers();
            EnsureWorldText();

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
#endif
        }

        private Transform CreateEditorPlayer()
        {
            GameObject playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "Maker Test Player";
            playerObject.transform.position = new Vector3(0f, 0.9f, 0f);

            Renderer renderer = playerObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                renderer.sharedMaterial.color = new Color(0.2f, 0.55f, 0.85f);
            }

            CreatePlacementPoint("Player Hand Placement", playerObject.transform, new Vector3(0.45f, 0.35f, 0.85f));
            playerObject.AddComponent<MakerTestPlayerController>();
            return playerObject.transform;
        }

        private void EnsureLight()
        {
            if (FindFirstObjectByType<Light>() != null)
            {
                return;
            }

            GameObject lightObject = new GameObject("Maker Test Directional Light");
            lightObject.transform.position = new Vector3(0f, 4f, -2f);
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
        }

        private void EnsureGround()
        {
            if (FindNamedTransform("Maker Test Flat Ground") != null)
            {
                return;
            }

            GameObject groundObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            groundObject.name = "Maker Test Flat Ground";
            groundObject.transform.position = new Vector3(0f, -0.05f, 0f);
            groundObject.transform.localScale = new Vector3(12f, 0.1f, 12f);
            SetObjectColor(groundObject, new Color(0.2f, 0.24f, 0.2f));
        }

        private void EnsureMetalWorkpieces()
        {
            EnsureMetalWorkpieceObject("Gray Metal Workpiece", new Vector3(-1.6f, 0.25f, -3.25f), new Color(0.55f, 0.55f, 0.58f));
            EnsureMetalWorkpieceObject("Yellow Metal Workpiece", new Vector3(0f, 0.25f, -3.25f), new Color(1f, 0.82f, 0.12f));
            EnsureMetalWorkpieceObject("Blue Metal Workpiece", new Vector3(1.6f, 0.25f, -3.25f), new Color(0.18f, 0.45f, 1f));
        }

        private void EnsureMetalWorkpieceObject(string objectName, Vector3 position, Color color)
        {
            Transform metalTransform = FindNamedTransform(objectName);
            if (metalTransform == null && objectName == "Gray Metal Workpiece")
            {
                Transform legacyMetalTransform = FindNamedTransform("Test Metal Workpiece");
                if (legacyMetalTransform != null)
                {
                    legacyMetalTransform.name = objectName;
                    metalTransform = legacyMetalTransform;
                }
            }

            GameObject metalObject;
            if (metalTransform == null)
            {
                metalObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
                metalObject.name = objectName;
                metalObject.AddComponent<MetalWorkpiece>();
            }
            else
            {
                metalObject = metalTransform.gameObject;
                if (metalObject.GetComponent<MetalWorkpiece>() == null)
                {
                    metalObject.AddComponent<MetalWorkpiece>();
                }
            }

            metalObject.transform.SetParent(null);
            metalObject.transform.position = position;
            metalObject.transform.rotation = Quaternion.identity;
            metalObject.transform.localScale = new Vector3(0.625f, 0.28f, 0.65f);
            SetObjectColor(metalObject, color);
        }

        private void EnsureStations()
        {
            NormalizeExistingMakerTestInteractables();

            if (FindFirstObjectByType<Forge>() == null)
            {
                GameObject forgeObject = CreateStationObject("Forge - Press F To Heat", new Vector3(0f, 0.35f, 3.3f), new Vector3(1.4f, 0.7f, 1.4f), Color.red);
                forgeObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.StartHeatTreatment, "Forge - Press F To Heat");
                forgeObject.AddComponent<Forge>();
                CreatePlacementPoint("Forge Metal Placement", forgeObject.transform, new Vector3(0f, 0.6f, 0f));
            }

            if (FindFirstObjectByType<Anvil>() == null)
            {
                GameObject anvilObject = CreateStationObject("Anvil - Press F To Place Metal", new Vector3(-2.6f, 0.35f, 2.35f), new Vector3(1.6f, 0.45f, 1f), Color.gray);
                anvilObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.MoveMetalToAnvil, "Anvil - Press F To Place Metal");
                anvilObject.AddComponent<Anvil>();
                CreatePlacementPoint("Anvil Metal Placement", anvilObject.transform, new Vector3(0f, 0.65f, 0f));
            }

            if (FindFirstObjectByType<BlueprintDrawingDesk>() == null)
            {
                GameObject blueprintDeskObject = CreateStationObject("Blueprint Desk - Press F To Draw", new Vector3(-4.35f, 0.38f, 2.35f), new Vector3(1.45f, 0.55f, 1.05f), new Color(0.45f, 0.28f, 0.12f));
                blueprintDeskObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.OpenBlueprintDesk, "Blueprint Desk - Press F To Draw");
                blueprintDeskObject.AddComponent<BlueprintDrawingDesk>();
            }

            if (FindFirstObjectByType<BlueprintOverlay>() == null)
            {
                CreateBlueprintOverlayObject();
            }

            if (FindFirstObjectByType<QuenchingWaterTank>() == null)
            {
                GameObject waterTankObject = CreateStationObject("Water Tank - Press F To Quench", new Vector3(2.6f, 0.35f, 2.35f), new Vector3(1.4f, 0.55f, 1.4f), Color.blue);
                waterTankObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.QuenchMetal, "Water Tank - Press F To Quench");
                waterTankObject.AddComponent<QuenchingWaterTank>();
                CreatePlacementPoint("Quenching Metal Placement", waterTankObject.transform, new Vector3(0f, 0.55f, 0f));
            }
        }

        private void EnsureToolsAndFinishObjects()
        {
            NormalizeExistingMakerTestInteractables();

            if (FindNamedTransform("Hammer Tool - Press F To Select") == null)
            {
                CreateToolObject("Hammer Tool - Press F To Select", MakerTestInteractionAction.SelectHammerTool, new Vector3(-1.2f, 0.25f, -1.35f), new Vector3(0.75f, 0.18f, 0.18f), new Color(0.45f, 0.24f, 0.1f));
            }

            if (FindNamedTransform("File Tool - Press F To Select") == null)
            {
                CreateToolObject("File Tool - Press F To Select", MakerTestInteractionAction.SelectRefiningTool, new Vector3(1.2f, 0.25f, -1.35f), new Vector3(0.9f, 0.08f, 0.08f), Color.white);
            }

            if (FindNamedTransform("Handle Rack - Press F To Attach") == null)
            {
                GameObject handleRackObject = CreateStationObject("Handle Rack - Press F To Attach", new Vector3(-3f, 0.25f, -1.6f), new Vector3(1.2f, 0.35f, 0.5f), new Color(0.34f, 0.18f, 0.08f));
                handleRackObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.AttachHandle, "Handle Rack - Press F To Attach");
            }

            if (FindNamedTransform("FINISH Box - Place Metal Here") == null)
            {
                GameObject completionPedestalObject = CreateStationObject("FINISH Box - Place Metal Here", new Vector3(3f, 0.25f, -1.6f), new Vector3(1.2f, 0.35f, 0.5f), new Color(0.95f, 0.75f, 0.25f));
                completionPedestalObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.CompleteSword, "FINISH Box - Place Metal Here");
            }
        }

        private void NormalizeExistingMakerTestInteractables()
        {
            MakerTestInteractable[] interactables = FindObjectsByType<MakerTestInteractable>(FindObjectsSortMode.None);
            for (int interactableIndex = 0; interactableIndex < interactables.Length; interactableIndex++)
            {
                MakerTestInteractable interactable = interactables[interactableIndex];
                if (interactable == null)
                {
                    continue;
                }

                if (ConfigureInteractableFromStationComponent(interactable))
                {
                    continue;
                }

                switch (interactable.InteractionAction)
                {
                    case MakerTestInteractionAction.SelectHammerTool:
                        interactable.Configure(MakerTestInteractionAction.SelectHammerTool, "Hammer Tool - Press F To Select");
                        break;
                    case MakerTestInteractionAction.SelectRefiningTool:
                        interactable.Configure(MakerTestInteractionAction.SelectRefiningTool, "File Tool - Press F To Select");
                        break;
                    case MakerTestInteractionAction.MoveMetalToAnvil:
                        interactable.Configure(MakerTestInteractionAction.MoveMetalToAnvil, "Anvil - Press F To Place Metal");
                        break;
                    case MakerTestInteractionAction.OpenBlueprintDesk:
                        interactable.Configure(MakerTestInteractionAction.OpenBlueprintDesk, "Blueprint Desk - Press F To Draw");
                        break;
                    case MakerTestInteractionAction.StartHeatTreatment:
                        interactable.Configure(MakerTestInteractionAction.StartHeatTreatment, "Forge - Press F To Heat");
                        break;
                    case MakerTestInteractionAction.QuenchMetal:
                        interactable.Configure(MakerTestInteractionAction.QuenchMetal, "Water Tank - Press F To Quench");
                        break;
                    case MakerTestInteractionAction.AttachHandle:
                        interactable.Configure(MakerTestInteractionAction.AttachHandle, "Handle Rack - Press F To Attach");
                        break;
                    case MakerTestInteractionAction.CompleteSword:
                        interactable.Configure(MakerTestInteractionAction.CompleteSword, "FINISH Box - Place Metal Here");
                        break;
                }
            }
        }

        private bool ConfigureInteractableFromStationComponent(MakerTestInteractable interactable)
        {
            if (interactable == null)
            {
                return false;
            }

            if (interactable.GetComponent<Forge>() != null)
            {
                interactable.Configure(MakerTestInteractionAction.StartHeatTreatment, "Forge - Press F To Heat");
                return true;
            }

            if (interactable.GetComponent<Anvil>() != null)
            {
                interactable.Configure(MakerTestInteractionAction.MoveMetalToAnvil, "Anvil - Press F To Place Metal");
                return true;
            }

            if (interactable.GetComponent<BlueprintDrawingDesk>() != null)
            {
                interactable.Configure(MakerTestInteractionAction.OpenBlueprintDesk, "Blueprint Desk - Press F To Draw");
                return true;
            }

            if (interactable.GetComponent<QuenchingWaterTank>() != null)
            {
                interactable.Configure(MakerTestInteractionAction.QuenchMetal, "Water Tank - Press F To Quench");
                return true;
            }

            return false;
        }

        private void EnsureControllers()
        {
            if (FindFirstObjectByType<HeatTreatmentController>() == null)
            {
                GameObject controllerObject = new GameObject("Maker Test Controllers");
                controllerObject.AddComponent<HeatTreatmentController>();
                controllerObject.AddComponent<HandleAttachmentController>();
                controllerObject.AddComponent<SwordQualityCalculator>();
                controllerObject.AddComponent<SwordCraftingManager>();
            }

            if (FindFirstObjectByType<MakerTestDirectInteractionController>() == null)
            {
                GameObject inputObject = new GameObject("Maker Test Input Controllers");
                inputObject.AddComponent<HammerInputController>();
                inputObject.AddComponent<RefiningInputController>();
                inputObject.AddComponent<MakerTestDirectInteractionController>();
            }
        }

        private void EnsureWorldText()
        {
            EnsureWorldLabel("HAMMER", new Vector3(-1.2f, 0.7f, -1.35f));
            EnsureWorldLabel("FILE", new Vector3(1.2f, 0.7f, -1.35f));
            EnsureWorldLabel("FORGE", new Vector3(0f, 1.25f, 3.3f));
            EnsureWorldLabel("ANVIL", new Vector3(-2.6f, 1.1f, 2.35f));
            EnsureWorldLabel("BLUEPRINT", new Vector3(-4.35f, 1.15f, 2.35f));
            EnsureWorldLabel("WATER", new Vector3(2.6f, 1.15f, 2.35f));
            EnsureWorldLabel("HANDLE", new Vector3(-3f, 0.8f, -1.6f));
            EnsureWorldLabel("FINISH", new Vector3(3f, 0.8f, -1.6f));

            if (FindNamedTransform("Maker Test Instructions") == null)
            {
                TextMesh instructionText = CreateTextMesh("Maker Test Instructions", new Vector3(4.45f, 0.28f, -1.95f), 0.085f);
                instructionText.text = "Direct 3D Test\nWASD: move, Mouse: look.\nF: pick/place/interact.\nDraw at BLUEPRINT desk before forging.\nChoose one metal behind player.\nForge front, anvil left, water right.\nLeft click: hammer/refine metal.\nPlace metal on FINISH box to complete.";
                instructionText.anchor = TextAnchor.LowerRight;
                instructionText.alignment = TextAlignment.Right;
            }

            if (FindNamedTransform("Maker Test 3D Status Board") == null)
            {
                TextMesh statusText = CreateTextMesh("Maker Test 3D Status Board", new Vector3(4.55f, 0.02f, -2.35f), 0.082f);
                statusText.anchor = TextAnchor.LowerRight;
                statusText.alignment = TextAlignment.Right;
            }
        }

        private GameObject CreateStationObject(string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject stationObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stationObject.name = objectName;
            stationObject.transform.position = position;
            stationObject.transform.localScale = scale;
            SetObjectColor(stationObject, color);
            return stationObject;
        }

        private GameObject CreateToolObject(string objectName, MakerTestInteractionAction interactionAction, Vector3 position, Vector3 scale, Color color)
        {
            GameObject toolObject = CreateStationObject(objectName, position, scale, color);
            toolObject.AddComponent<MakerTestInteractable>().Configure(interactionAction, objectName);
            return toolObject;
        }

        private GameObject CreateBlueprintOverlayObject()
        {
            GameObject overlayObject = GameObject.CreatePrimitive(PrimitiveType.Plane);
            overlayObject.name = "Blueprint Overlay On Anvil";
            overlayObject.transform.position = new Vector3(-2.6f, 0.84f, 2.35f);
            overlayObject.transform.localScale = new Vector3(0.18f, 1f, 0.12f);

            Collider overlayCollider = overlayObject.GetComponent<Collider>();
            if (overlayCollider != null)
            {
                overlayCollider.enabled = false;
            }

            Renderer renderer = overlayObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material overlayMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                overlayMaterial.color = new Color(1f, 1f, 1f, 0.45f);
                renderer.sharedMaterial = overlayMaterial;
            }

            MeshRenderer meshRenderer = overlayObject.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }

            overlayObject.AddComponent<BlueprintOverlay>();
            return overlayObject;
        }

        private void EnsureWorldLabel(string label, Vector3 position)
        {
            if (FindNamedTransform(label + " Label") != null)
            {
                return;
            }

            TextMesh textMesh = CreateTextMesh(label + " Label", position, 0.16f);
            textMesh.text = label;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
        }

        private TextMesh CreateTextMesh(string objectName, Vector3 position, float characterSize)
        {
            GameObject textObject = new GameObject(objectName);
            textObject.transform.position = position;
            textObject.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
            TextMesh textMesh = textObject.AddComponent<TextMesh>();
            textMesh.characterSize = characterSize;
            return textMesh;
        }

        private Transform FindNamedTransform(string objectName)
        {
            GameObject gameObject = GameObject.Find(objectName);
            return gameObject == null ? null : gameObject.transform;
        }

        private T FindStationComponent<T>(string preferredObjectName) where T : Component
        {
            Transform namedTransform = FindNamedTransform(preferredObjectName);
            T namedComponent = namedTransform == null ? null : namedTransform.GetComponent<T>();
            if (namedComponent != null)
            {
                return namedComponent;
            }

            return FindFirstObjectByType<T>();
        }

        private T FindStationComponent<T>(string preferredObjectName, Vector3 preferredPosition) where T : Component
        {
            T[] components = FindObjectsByType<T>(FindObjectsSortMode.None);
            T bestComponent = null;
            float bestScore = float.MaxValue;

            for (int componentIndex = 0; componentIndex < components.Length; componentIndex++)
            {
                T component = components[componentIndex];
                if (component == null)
                {
                    continue;
                }

                float score = Vector3.SqrMagnitude(component.transform.position - preferredPosition);
                if (component.name == preferredObjectName)
                {
                    score -= 1000f;
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    bestComponent = component;
                }
            }

            return bestComponent;
        }

        private void SetObjectColor(GameObject gameObject, Color color)
        {
            Renderer renderer = gameObject.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.sharedMaterial.color = color;
        }

        private TextMesh FindStatusTextMesh()
        {
            TextMesh[] textMeshes = FindObjectsByType<TextMesh>(FindObjectsSortMode.None);
            for (int index = 0; index < textMeshes.Length; index++)
            {
                if (textMeshes[index].name == "Maker Test 3D Status Board")
                {
                    return textMeshes[index];
                }
            }

            return null;
        }

        private Transform FindChildTransform(Transform parent, string childName)
        {
            if (parent == null)
            {
                return null;
            }

            Transform childTransform = parent.Find(childName);
            return childTransform;
        }

        private void SetLocalPosition(Transform targetTransform, Vector3 localPosition)
        {
            if (targetTransform == null)
            {
                return;
            }

            targetTransform.localPosition = localPosition;
        }

        private void ConfigureMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            string materialName = GetMaterialNameForMetalWorkpiece(metalWorkpiece);
            SetPrivateField(metalWorkpiece, "swordName", materialName + " Sword");
            SetPrivateField(metalWorkpiece, "materialName", materialName);
            SetPrivateField(metalWorkpiece, "materialQualityBonus", GetMaterialQualityBonusForMetalWorkpiece(metalWorkpiece));
            SetPrivateField(metalWorkpiece, "currentTemperature", 0f);
            SetPrivateField(metalWorkpiece, "minimumHotTemperature", 500f);
            SetPrivateField(metalWorkpiece, "maximumTemperature", 1000f);
            SetPrivateField(metalWorkpiece, "coolingSpeedPerSecond", 18f);
            SetPrivateField(metalWorkpiece, "temporaryShapeMatchScore", 85f);

            SetPrivateField(metalWorkpiece, "gridWidth", 64);
            SetPrivateField(metalWorkpiece, "gridLength", 32);
            SetPrivateField(metalWorkpiece, "workpieceWidth", 1f);
            SetPrivateField(metalWorkpiece, "workpieceLength", 0.65f);
            SetPrivateField(metalWorkpiece, "initialThickness", GetInitialThicknessForMetalWorkpiece(metalWorkpiece));
            SetPrivateField(metalWorkpiece, "minimumThickness", 0.05f);
            SetPrivateField(metalWorkpiece, "maximumThickness", 1.2f);
            SetPrivateField(metalWorkpiece, "hardness", GetHardnessForMetalWorkpiece(metalWorkpiece));
            SetPrivateField(metalWorkpiece, "coldDeformationMultiplier", GetColdDeformationMultiplierForMetalWorkpiece(metalWorkpiece));
            SetPrivateField(metalWorkpiece, "hotDeformationMultiplier", GetHotDeformationMultiplierForMetalWorkpiece(metalWorkpiece));
            metalWorkpiece.InitializeHeightMap();
        }

        private string GetMaterialNameForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return "Test Steel";
            }

            if (metalWorkpiece.name.Contains("Yellow"))
            {
                return "Yellow Alloy";
            }

            if (metalWorkpiece.name.Contains("Blue"))
            {
                return "Blue Alloy";
            }

            return "Gray Steel";
        }

        private float GetMaterialQualityBonusForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return 0f;
            }

            if (metalWorkpiece.name.Contains("Yellow"))
            {
                return 8f;
            }

            if (metalWorkpiece.name.Contains("Blue"))
            {
                return 12f;
            }

            return 5f;
        }

        private float GetInitialThicknessForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return 0.75f;
            }

            if (metalWorkpiece.name.Contains("Yellow"))
            {
                return 0.82f;
            }

            if (metalWorkpiece.name.Contains("Blue"))
            {
                return 0.7f;
            }

            return 0.75f;
        }

        private float GetHardnessForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null)
            {
                return 1f;
            }

            if (metalWorkpiece.name.Contains("Yellow"))
            {
                return 0.85f;
            }

            if (metalWorkpiece.name.Contains("Blue"))
            {
                return 1.25f;
            }

            return 1f;
        }

        private float GetColdDeformationMultiplierForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece != null && metalWorkpiece.name.Contains("Blue"))
            {
                return 0.08f;
            }

            return 0.15f;
        }

        private float GetHotDeformationMultiplierForMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece != null && metalWorkpiece.name.Contains("Yellow"))
            {
                return 1.15f;
            }

            return 1f;
        }

        private SwordHandleData CreateRuntimeHandleData()
        {
            SwordHandleData swordHandleData = ScriptableObject.CreateInstance<SwordHandleData>();
            swordHandleData.name = "Maker Test Handle";
            SetPrivateField(swordHandleData, "handleDisplayName", "Maker Test Handle");
            SetPrivateField(swordHandleData, "gripQualityBonus", 35f);
            SetPrivateField(swordHandleData, "appearanceScoreBonus", 30f);
            return swordHandleData;
        }

        private void SetPrivateField(object targetObject, string fieldName, object value)
        {
            if (targetObject == null)
            {
                return;
            }

            FieldInfo fieldInfo = targetObject.GetType().GetField(fieldName, FieldBindingFlags);
            if (fieldInfo == null)
            {
                Debug.LogWarning("Field not found: " + targetObject.GetType().Name + "." + fieldName);
                return;
            }

            fieldInfo.SetValue(targetObject, value);
        }
    }
}
