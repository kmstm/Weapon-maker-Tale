using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class RefiningInputController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Anvil targetAnvil;
        [SerializeField] private SwordCraftingManager swordCraftingManager;
        [SerializeField] private Camera craftingCamera;
        [SerializeField] private LayerMask metalHitLayerMask = ~0;

        [Header("Refining Settings")]
        [SerializeField] private float refiningPowerPerSecond = 0.35f;
        [SerializeField] private float refiningRadius = 0.35f;
        [SerializeField] private float bladeSharpeningPowerPerSecond = 0.45f;
        [SerializeField] private float minimumMouseMoveDistance = 1.5f;
        [SerializeField] private bool logRefiningScores;

        private bool isRefining;
        private Vector3 previousMousePosition;

        private void OnValidate()
        {
            refiningPowerPerSecond = Mathf.Max(0f, refiningPowerPerSecond);
            refiningRadius = Mathf.Max(0f, refiningRadius);
            bladeSharpeningPowerPerSecond = Mathf.Max(0f, bladeSharpeningPowerPerSecond);
            minimumMouseMoveDistance = Mathf.Max(0f, minimumMouseMoveDistance);
        }

        private void Update()
        {
            if (SwordCraftingMouseInput.IsLeftButtonPressedThisFrame())
            {
                StartRefining();
            }

            if (isRefining && SwordCraftingMouseInput.IsLeftButtonHeld())
            {
                UpdateRefining();
            }

            if (isRefining && SwordCraftingMouseInput.IsLeftButtonReleasedThisFrame())
            {
                StopRefining();
            }
        }

        private void StartRefining()
        {
            if (targetAnvil == null || !targetAnvil.HasMetalWorkpiece() || !IsRefiningStepActive())
            {
                return;
            }

            isRefining = true;
            previousMousePosition = SwordCraftingMouseInput.GetMousePosition();
        }

        private void UpdateRefining()
        {
            Vector3 currentMousePosition = SwordCraftingMouseInput.GetMousePosition();
            float mouseMoveDistance = Vector3.Distance(currentMousePosition, previousMousePosition);
            previousMousePosition = currentMousePosition;

            if (mouseMoveDistance < minimumMouseMoveDistance || !TryGetRefiningPoint(out Vector3 refiningPoint))
            {
                return;
            }

            MetalWorkpiece metalWorkpiece = targetAnvil.GetCurrentMetalWorkpiece();
            if (metalWorkpiece == null)
            {
                return;
            }

            float movementMultiplier = Mathf.Clamp01(mouseMoveDistance / 30f);
            float refiningPower = refiningPowerPerSecond * movementMultiplier * Time.deltaTime;
            float sharpeningPower = bladeSharpeningPowerPerSecond * movementMultiplier * Time.deltaTime;
            metalWorkpiece.ApplyRefining(refiningPoint, refiningPower, refiningRadius, sharpeningPower);

            if (logRefiningScores)
            {
                Debug.Log("Smoothness: " + metalWorkpiece.GetSmoothnessScore().ToString("0.0") +
                          " / Sharpness: " + metalWorkpiece.GetSharpnessScore().ToString("0.0"));
            }
        }

        private void StopRefining()
        {
            isRefining = false;
        }

        private bool TryGetRefiningPoint(out Vector3 refiningPoint)
        {
            refiningPoint = Vector3.zero;

            if (targetAnvil == null || !targetAnvil.HasMetalWorkpiece() || !IsRefiningStepActive())
            {
                return false;
            }

            Camera cameraForRaycast = craftingCamera != null ? craftingCamera : Camera.main;
            if (cameraForRaycast == null)
            {
                return false;
            }

            Ray ray = cameraForRaycast.ScreenPointToRay(SwordCraftingMouseInput.GetMousePosition());
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, metalHitLayerMask))
            {
                return false;
            }

            MetalWorkpiece hitMetalWorkpiece = hit.collider.GetComponentInParent<MetalWorkpiece>();
            if (hitMetalWorkpiece != targetAnvil.GetCurrentMetalWorkpiece())
            {
                return false;
            }

            refiningPoint = hit.point;
            return true;
        }

        private bool IsRefiningStepActive()
        {
            return swordCraftingManager == null || swordCraftingManager.CurrentCraftingStep == SwordCraftingStep.RefiningBlade;
        }
    }
}
