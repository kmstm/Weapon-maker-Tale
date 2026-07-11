using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class HammerInputController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Anvil targetAnvil;
        [SerializeField] private SwordCraftingManager swordCraftingManager;

        [Header("Hold Timing")]
        [SerializeField] private float minimumHoldTime = 0.05f;
        [SerializeField] private float maximumHoldTime = 1.2f;

        [Header("Hammer Power")]
        [SerializeField] private float minimumHammerPower = 0.1f;
        [SerializeField] private float maximumHammerPower = 1f;

        [Header("Test Feedback")]
        [SerializeField] private bool showHammerChargeGauge = true;
        [SerializeField] private Vector2 hammerChargeGaugeSize = new Vector2(140f, 18f);
        [SerializeField] private Vector2 hammerChargeGaugeMouseOffset = new Vector2(22f, 8f);
        [SerializeField] private float impactMarkerLifetime = 1.25f;
        [SerializeField] private float impactRadius = 0.175f;
        [SerializeField] private float impactCylinderHeight = 0.04f;
        [SerializeField] private bool showImpactCylinderDebug = true;

        private bool isHoldingHammerInput;
        private float currentHoldTime;
        private int totalHammerHitCount;
        private float lastHammerPower;
        private Vector3 lastHammerHitPoint;

        public bool IsHoldingHammerInput { get { return isHoldingHammerInput; } }
        public float CurrentHoldTime { get { return currentHoldTime; } }
        public float CurrentHammerChargeRatio { get { return CalculateHammerChargeRatio(); } }
        public int TotalHammerHitCount { get { return totalHammerHitCount; } }
        public float LastHammerPower { get { return lastHammerPower; } }
        public Vector3 LastHammerHitPoint { get { return lastHammerHitPoint; } }

        private void OnValidate()
        {
            minimumHoldTime = Mathf.Max(0f, minimumHoldTime);
            maximumHoldTime = Mathf.Max(minimumHoldTime, maximumHoldTime);
            minimumHammerPower = Mathf.Max(0f, minimumHammerPower);
            maximumHammerPower = Mathf.Max(minimumHammerPower, maximumHammerPower);
            impactMarkerLifetime = Mathf.Max(0.1f, impactMarkerLifetime);
            impactRadius = Mathf.Max(0.01f, impactRadius);
            impactCylinderHeight = Mathf.Max(0.01f, impactCylinderHeight);
        }

        private void Update()
        {
            if (SwordCraftingMouseInput.IsLeftButtonPressedThisFrame())
            {
                StartHammerHold();
            }

            if (isHoldingHammerInput && SwordCraftingMouseInput.IsLeftButtonHeld())
            {
                UpdateHammerHold();
            }

            if (isHoldingHammerInput && SwordCraftingMouseInput.IsLeftButtonReleasedThisFrame())
            {
                ReleaseHammerHold();
            }
        }

        private void OnGUI()
        {
            if (!showHammerChargeGauge || !isHoldingHammerInput || !IsHammeringStepActive())
            {
                return;
            }

            Vector3 mousePosition = SwordCraftingMouseInput.GetMousePosition();
            float gaugeX = mousePosition.x + hammerChargeGaugeMouseOffset.x;
            float gaugeY = Screen.height - mousePosition.y + hammerChargeGaugeMouseOffset.y;
            Rect backgroundRect = new Rect(gaugeX, gaugeY, hammerChargeGaugeSize.x, hammerChargeGaugeSize.y);
            Rect fillRect = new Rect(backgroundRect.x + 2f, backgroundRect.y + 2f, (backgroundRect.width - 4f) * CurrentHammerChargeRatio, backgroundRect.height - 4f);

            Color previousColor = GUI.color;
            GUI.color = Color.black;
            GUI.Box(backgroundRect, "");
            GUI.color = Color.Lerp(Color.yellow, Color.red, CurrentHammerChargeRatio);
            GUI.DrawTexture(fillRect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(backgroundRect.x, backgroundRect.y + backgroundRect.height + 2f, 180f, 20f), "Hammer " + Mathf.RoundToInt(CurrentHammerChargeRatio * 100f) + "%");
            GUI.color = previousColor;
        }

        private void StartHammerHold()
        {
            if (targetAnvil == null || !targetAnvil.HasMetalWorkpiece() || !IsHammeringStepActive())
            {
                return;
            }

            isHoldingHammerInput = true;
            currentHoldTime = 0f;
        }

        private void UpdateHammerHold()
        {
            currentHoldTime = Mathf.Min(currentHoldTime + Time.deltaTime, maximumHoldTime);
        }

        private void ReleaseHammerHold()
        {
            isHoldingHammerInput = false;

            if (targetAnvil == null || !targetAnvil.TryGetHammerHitPoint(out Vector3 hitPoint))
            {
                currentHoldTime = 0f;
                return;
            }

            MetalWorkpiece metalWorkpiece = targetAnvil.GetCurrentMetalWorkpiece();
            if (metalWorkpiece != null)
            {
                lastHammerPower = CalculateHammerPower();
                lastHammerHitPoint = hitPoint;
                totalHammerHitCount++;
                float impactCylinderRadius = CalculateImpactCylinderRadius();
                metalWorkpiece.ApplyHammerHit(hitPoint, lastHammerPower, impactCylinderRadius);
                CreateImpactCylinder(hitPoint, lastHammerPower, impactCylinderRadius);
            }

            currentHoldTime = 0f;
        }

        private float CalculateHammerPower()
        {
            float normalizedHoldTime = CalculateHammerChargeRatio();
            return Mathf.Lerp(minimumHammerPower, maximumHammerPower, normalizedHoldTime);
        }

        private float CalculateHammerChargeRatio()
        {
            if (maximumHoldTime <= minimumHoldTime)
            {
                return 1f;
            }

            return Mathf.InverseLerp(minimumHoldTime, maximumHoldTime, currentHoldTime);
        }

        private bool IsHammeringStepActive()
        {
            return swordCraftingManager == null || swordCraftingManager.CurrentCraftingStep == SwordCraftingStep.HammeringMetal;
        }

        private void CreateImpactCylinder(Vector3 hitPoint, float hammerPower, float visualRadius)
        {
            float visualThickness = CalculateImpactCylinderThickness(hammerPower);
            GameObject impactMarkerObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            impactMarkerObject.name = "Hammer Impact Cylinder";
            impactMarkerObject.transform.position = hitPoint + Vector3.up * (visualThickness * 0.5f);
            impactMarkerObject.transform.localScale = new Vector3(visualRadius * 2f, visualThickness * 0.5f, visualRadius * 2f);

            Collider impactMarkerCollider = impactMarkerObject.GetComponent<Collider>();
            if (impactMarkerCollider != null)
            {
                impactMarkerCollider.enabled = false;
            }

            Renderer renderer = impactMarkerObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = showImpactCylinderDebug;
                renderer.material.color = GetHammerPowerDebugColor(hammerPower);
            }

            Destroy(impactMarkerObject, impactMarkerLifetime);
        }

        private float CalculateImpactCylinderRadius()
        {
            return impactRadius * 0.5f;
        }

        private float CalculateImpactCylinderThickness(float hammerPower)
        {
            float normalizedPower = Mathf.Clamp01(hammerPower);
            if (normalizedPower < 0.35f)
            {
                return impactCylinderHeight * 0.5f;
            }

            if (normalizedPower < 0.7f)
            {
                return impactCylinderHeight;
            }

            if (normalizedPower < 0.95f)
            {
                return impactCylinderHeight * 1.5f;
            }

            return impactCylinderHeight * 2f;
        }

        private Color GetHammerPowerDebugColor(float hammerPower)
        {
            float normalizedPower = Mathf.Clamp01(hammerPower);
            if (normalizedPower < 0.35f)
            {
                return Color.yellow;
            }

            if (normalizedPower < 0.7f)
            {
                return new Color(1f, 0.5f, 0f);
            }

            if (normalizedPower < 0.95f)
            {
                return Color.red;
            }

            return new Color(0.35f, 0f, 0f);
        }
    }
}
