using BlacksmithStory.SwordCrafting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlacksmithStory.Editor
{
    public static class MakerTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Maker_Test.unity";

        [MenuItem("Blacksmith Story/Rebuild Maker_Test Scene")]
        public static void RebuildMakerTestScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Maker_Test";

            CreateBootstrapper();
            CreateGround();
            CreateMetalWorkpieces();
            CreateStations();
            CreateToolsAndFinishObjects();
            CreateControllers();
            CreateWorldText();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateBootstrapper()
        {
            GameObject bootstrapperObject = new GameObject("Maker_Test Bootstrapper");
            bootstrapperObject.AddComponent<MakerTestSceneBootstrapper>();
        }

        private static void CreateGround()
        {
            GameObject groundObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            groundObject.name = "Maker Test Flat Ground";
            groundObject.transform.position = new Vector3(0f, -0.05f, 0f);
            groundObject.transform.localScale = new Vector3(12f, 0.1f, 12f);
            SetColor(groundObject, new Color(0.2f, 0.24f, 0.2f));
        }

        private static void CreateMetalWorkpieces()
        {
            CreateMetalWorkpiece("Gray Metal Workpiece", new Vector3(-1.6f, 0.25f, -3.25f), new Color(0.55f, 0.55f, 0.58f));
            CreateMetalWorkpiece("Yellow Metal Workpiece", new Vector3(0f, 0.25f, -3.25f), new Color(1f, 0.82f, 0.12f));
            CreateMetalWorkpiece("Blue Metal Workpiece", new Vector3(1.6f, 0.25f, -3.25f), new Color(0.18f, 0.45f, 1f));
        }

        private static void CreateMetalWorkpiece(string objectName, Vector3 position, Color color)
        {
            GameObject metalObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            metalObject.name = objectName;
            metalObject.transform.position = position;
            metalObject.transform.localScale = new Vector3(0.625f, 0.28f, 0.65f);
            SetColor(metalObject, color);
            metalObject.AddComponent<MetalWorkpiece>();
        }

        private static void CreateStations()
        {
            GameObject forgeObject = CreateStationObject("Forge - Press F To Heat", new Vector3(0f, 0.35f, 3.3f), new Vector3(1.4f, 0.7f, 1.4f), Color.red);
            forgeObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.StartHeatTreatment, "Forge - Press F To Heat");
            forgeObject.AddComponent<Forge>();
            CreatePlacementPoint("Forge Metal Placement", forgeObject.transform, new Vector3(0f, 0.6f, 0f));

            GameObject anvilObject = CreateStationObject("Anvil - Press F To Place Metal", new Vector3(-2.6f, 0.35f, 2.35f), new Vector3(1.6f, 0.45f, 1f), Color.gray);
            anvilObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.MoveMetalToAnvil, "Anvil - Press F To Place Metal");
            anvilObject.AddComponent<Anvil>();
            CreatePlacementPoint("Anvil Metal Placement", anvilObject.transform, new Vector3(0f, 0.65f, 0f));

            GameObject blueprintDeskObject = CreateStationObject("Blueprint Desk - Press F To Draw", new Vector3(-4.35f, 0.38f, 2.35f), new Vector3(1.45f, 0.55f, 1.05f), new Color(0.45f, 0.28f, 0.12f));
            blueprintDeskObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.OpenBlueprintDesk, "Blueprint Desk - Press F To Draw");
            blueprintDeskObject.AddComponent<BlueprintDrawingDesk>();

            CreateBlueprintOverlayObject();

            GameObject waterTankObject = CreateStationObject("Water Tank - Press F To Quench", new Vector3(2.6f, 0.35f, 2.35f), new Vector3(1.4f, 0.55f, 1.4f), Color.blue);
            waterTankObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.QuenchMetal, "Water Tank - Press F To Quench");
            waterTankObject.AddComponent<QuenchingWaterTank>();
            CreatePlacementPoint("Quenching Metal Placement", waterTankObject.transform, new Vector3(0f, 0.55f, 0f));
        }

        private static void CreateToolsAndFinishObjects()
        {
            CreateToolObject("Hammer Tool - Press F To Select", MakerTestInteractionAction.SelectHammerTool, new Vector3(-1.2f, 0.25f, -1.35f), new Vector3(0.75f, 0.18f, 0.18f), new Color(0.45f, 0.24f, 0.1f));
            CreateToolObject("File Tool - Press F To Select", MakerTestInteractionAction.SelectRefiningTool, new Vector3(1.2f, 0.25f, -1.35f), new Vector3(0.9f, 0.08f, 0.08f), Color.white);

            GameObject handleRackObject = CreateStationObject("Handle Rack - Press F To Attach", new Vector3(-3f, 0.25f, -1.6f), new Vector3(1.2f, 0.35f, 0.5f), new Color(0.34f, 0.18f, 0.08f));
            handleRackObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.AttachHandle, "Handle Rack - Press F To Attach");

            GameObject completionPedestalObject = CreateStationObject("FINISH Box - Place Metal Here", new Vector3(3f, 0.25f, -1.6f), new Vector3(1.2f, 0.35f, 0.5f), new Color(0.95f, 0.75f, 0.25f));
            completionPedestalObject.AddComponent<MakerTestInteractable>().Configure(MakerTestInteractionAction.CompleteSword, "FINISH Box - Place Metal Here");
        }

        private static void CreateControllers()
        {
            GameObject controllerObject = new GameObject("Maker Test Controllers");
            controllerObject.AddComponent<HeatTreatmentController>();
            controllerObject.AddComponent<HandleAttachmentController>();
            controllerObject.AddComponent<SwordQualityCalculator>();
            controllerObject.AddComponent<SwordCraftingManager>();

            GameObject inputObject = new GameObject("Maker Test Input Controllers");
            inputObject.AddComponent<HammerInputController>();
            inputObject.AddComponent<RefiningInputController>();
            inputObject.AddComponent<MakerTestDirectInteractionController>();
        }

        private static void CreateWorldText()
        {
            CreateWorldLabel("HAMMER", new Vector3(-1.2f, 0.7f, -1.35f));
            CreateWorldLabel("FILE", new Vector3(1.2f, 0.7f, -1.35f));
            CreateWorldLabel("FORGE", new Vector3(0f, 1.25f, 3.3f));
            CreateWorldLabel("ANVIL", new Vector3(-2.6f, 1.1f, 2.35f));
            CreateWorldLabel("BLUEPRINT", new Vector3(-4.35f, 1.15f, 2.35f));
            CreateWorldLabel("WATER", new Vector3(2.6f, 1.15f, 2.35f));
            CreateWorldLabel("HANDLE", new Vector3(-3f, 0.8f, -1.6f));
            CreateWorldLabel("FINISH", new Vector3(3f, 0.8f, -1.6f));

            TextMesh instructionText = CreateTextMesh("Maker Test Instructions", new Vector3(4.45f, 0.28f, -1.95f), 0.085f);
            instructionText.text = "Direct 3D Test\nWASD: move, Mouse: look.\nF: pick/place/interact.\nDraw at BLUEPRINT desk before forging.\nChoose one metal behind player.\nForge front, anvil left, water right.\nLeft click: hammer/refine metal.\nPlace metal on FINISH box to complete.";
            instructionText.anchor = TextAnchor.LowerRight;
            instructionText.alignment = TextAlignment.Right;

            TextMesh statusText = CreateTextMesh("Maker Test 3D Status Board", new Vector3(4.55f, 0.02f, -2.35f), 0.082f);
            statusText.anchor = TextAnchor.LowerRight;
            statusText.alignment = TextAlignment.Right;
        }

        private static GameObject CreateStationObject(string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject stationObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stationObject.name = objectName;
            stationObject.transform.position = position;
            stationObject.transform.localScale = scale;
            SetColor(stationObject, color);
            return stationObject;
        }

        private static GameObject CreateToolObject(string objectName, MakerTestInteractionAction interactionAction, Vector3 position, Vector3 scale, Color color)
        {
            GameObject toolObject = CreateStationObject(objectName, position, scale, color);
            toolObject.AddComponent<MakerTestInteractable>().Configure(interactionAction, objectName);
            return toolObject;
        }

        private static GameObject CreateBlueprintOverlayObject()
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

        private static void CreatePlacementPoint(string objectName, Transform parent, Vector3 localPosition)
        {
            GameObject placementPointObject = new GameObject(objectName);
            placementPointObject.transform.SetParent(parent);
            placementPointObject.transform.localPosition = localPosition;
            placementPointObject.transform.localRotation = Quaternion.identity;
            placementPointObject.transform.localScale = Vector3.one;
        }

        private static void CreateWorldLabel(string label, Vector3 position)
        {
            TextMesh textMesh = CreateTextMesh(label + " Label", position, 0.16f);
            textMesh.text = label;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
        }

        private static TextMesh CreateTextMesh(string objectName, Vector3 position, float characterSize)
        {
            GameObject textObject = new GameObject(objectName);
            textObject.transform.position = position;
            textObject.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
            TextMesh textMesh = textObject.AddComponent<TextMesh>();
            textMesh.characterSize = characterSize;
            return textMesh;
        }

        private static void SetColor(GameObject gameObject, Color color)
        {
            Renderer renderer = gameObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                renderer.sharedMaterial.color = color;
            }
        }
    }
}
