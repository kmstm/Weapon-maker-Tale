using System.Collections.Generic;
using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class MetalWorkpiece : MonoBehaviour
    {
        private enum HammerFalloffMode
        {
            Gaussian,
            Linear
        }

        [Header("Temperature")]
        [SerializeField] private float currentTemperature;
        [SerializeField] private float minimumHotTemperature = 500f;
        [SerializeField] private float maximumTemperature = 1000f;
        [SerializeField] private float coolingSpeedPerSecond = 35f;

        [Header("Temperature Visual")]
        [SerializeField] private Color heatedMetalColor = new Color(1f, 0.16f, 0.05f);

        [Header("Runtime State")]
        [SerializeField] private string swordName = "Unnamed Sword";
        [SerializeField] private string materialName = "Steel";
        [SerializeField] private float materialQualityBonus;
        [SerializeField] private MetalTemperatureState currentTemperatureState = MetalTemperatureState.Cold;
        [SerializeField] private bool isInsideForge;
        [SerializeField] private bool isBroken;
        [SerializeField] private SwordHandleData attachedSwordHandle;
        [SerializeField] private GameObject attachedHandleObject;

        [Header("Height Map")]
        [SerializeField] private int gridWidth = 64;
        [SerializeField] private int gridLength = 32;
        [SerializeField] private float workpieceWidth = 1f;
        [SerializeField] private float workpieceLength = 0.65f;
        [SerializeField] private float initialThickness = 0.75f;
        [SerializeField] private float minimumThickness = 0.05f;
        [SerializeField] private float maximumThickness = 1.2f;
        [SerializeField] private bool debugGrid;

        [Header("Hammer Deformation")]
        [SerializeField] private bool deformationEnabled = true;
        [SerializeField] private float yellowPressedAmount = 0.0025f;
        [SerializeField] private float orangePressedAmount = 0.015f;
        [SerializeField] private float redPressedAmount = 0.04f;
        [SerializeField] private float maxPressedAmount = 0.075f;
        [SerializeField] private HammerFalloffMode hammerFalloffMode = HammerFalloffMode.Gaussian;
        [SerializeField] private float hammerFalloffSharpness = 4f;
        [SerializeField] private float hammerInfluenceRadiusMultiplier = 1f;
        [SerializeField] private float minimumHammerFalloff = 0f;
        [SerializeField] private bool redistributePressedVolume = true;
        [Range(0f, 0.35f)]
        [SerializeField] private float volumeRedistributionRatio = 0.1f;
        [SerializeField] private float volumeRedistributionInnerRadiusMultiplier = 1f;
        [SerializeField] private float volumeRedistributionOuterRadiusMultiplier = 1.3f;
        [SerializeField] private float volumeRedistributionSharpness = 2.25f;
        [Range(0f, 0.25f)]
        [SerializeField] private float maximumRedistributionHeightRatio = 0.1f;
        [SerializeField] private bool logHammerDeformationDebugInformation;
        [SerializeField] private float coldBreakChancePerHammerHit = 0.25f;
        [SerializeField] private GameObject metalScrapPrefab;

        [Header("Material Response")]
        [SerializeField] private float hardness = 1f;
        [SerializeField] private float coldDeformationMultiplier = 0.15f;
        [SerializeField] private float hotDeformationMultiplier = 1f;
        [SerializeField] private float idealForgingTemperature = 750f;

        [Header("Quality Preparation")]
        [Range(0f, 100f)]
        [SerializeField] private float temporaryShapeMatchScore = 50f;

        public float CurrentTemperature { get { return currentTemperature; } }
        public float MinimumHotTemperature { get { return minimumHotTemperature; } }
        public float MaximumTemperature { get { return maximumTemperature; } }
        public string SwordName { get { return swordName; } }
        public string MaterialName { get { return materialName; } }
        public float MaterialQualityBonus { get { return materialQualityBonus; } }
        public MetalTemperatureState CurrentTemperatureState { get { return currentTemperatureState; } }
        public bool IsInsideForge { get { return isInsideForge; } }
        public bool IsBroken { get { return isBroken; } }
        public SwordHandleData AttachedSwordHandle { get { return attachedSwordHandle; } }
        public int GridWidth { get { return gridWidth; } }
        public int GridLength { get { return gridLength; } }
        public float WorkpieceWidth { get { return workpieceWidth; } }
        public float WorkpieceLength { get { return workpieceLength; } }
        public float InitialThickness { get { return initialThickness; } }
        public float MinimumThickness { get { return minimumThickness; } }
        public float MaximumThickness { get { return maximumThickness; } }
        public float[,] HeightMap { get { return heightMap; } }

        private float[,] heightMap;
        private Renderer[] cachedRenderers;
        private Color[] originalRendererColors;
        private MeshFilter cachedMeshFilter;
        private MeshCollider cachedMeshCollider;
        private Mesh generatedHeightMapMesh;

        private void Awake()
        {
            CacheMeshComponents();
            EnsureHeightMap();
            RebuildMeshFromHeightMap();
            CacheRendererColors();
            UpdateTemperatureVisual();
        }

        private void Update()
        {
            if (isInsideForge || currentTemperature <= 0f)
            {
                UpdateTemperatureState();
                UpdateTemperatureVisual();
                return;
            }

            currentTemperature = Mathf.Max(0f, currentTemperature - coolingSpeedPerSecond * Time.deltaTime);
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        private void OnValidate()
        {
            gridWidth = Mathf.Max(2, gridWidth);
            gridLength = Mathf.Max(2, gridLength);
            workpieceWidth = Mathf.Max(0.01f, workpieceWidth);
            workpieceLength = Mathf.Max(0.01f, workpieceLength);
            initialThickness = Mathf.Max(0f, initialThickness);
            minimumThickness = Mathf.Max(0f, minimumThickness);
            maximumThickness = Mathf.Max(minimumThickness, maximumThickness);
            initialThickness = Mathf.Clamp(initialThickness, minimumThickness, maximumThickness);
            minimumHotTemperature = Mathf.Max(0f, minimumHotTemperature);
            maximumTemperature = Mathf.Max(minimumHotTemperature, maximumTemperature);
            coolingSpeedPerSecond = Mathf.Max(0f, coolingSpeedPerSecond);
            currentTemperature = Mathf.Clamp(currentTemperature, 0f, maximumTemperature);
            materialQualityBonus = Mathf.Clamp(materialQualityBonus, -100f, 100f);
            yellowPressedAmount = Mathf.Max(0f, yellowPressedAmount);
            orangePressedAmount = Mathf.Max(yellowPressedAmount, orangePressedAmount);
            redPressedAmount = Mathf.Max(orangePressedAmount, redPressedAmount);
            maxPressedAmount = Mathf.Max(redPressedAmount, maxPressedAmount);
            hammerFalloffSharpness = Mathf.Max(0.01f, hammerFalloffSharpness);
            hammerInfluenceRadiusMultiplier = Mathf.Clamp(hammerInfluenceRadiusMultiplier, 0.1f, 1.5f);
            minimumHammerFalloff = Mathf.Clamp01(minimumHammerFalloff);
            volumeRedistributionRatio = Mathf.Clamp(volumeRedistributionRatio, 0f, 0.35f);
            volumeRedistributionInnerRadiusMultiplier = Mathf.Clamp(volumeRedistributionInnerRadiusMultiplier, 1f, 1.2f);
            volumeRedistributionOuterRadiusMultiplier = Mathf.Clamp(volumeRedistributionOuterRadiusMultiplier, volumeRedistributionInnerRadiusMultiplier + 0.01f, 1.4f);
            volumeRedistributionSharpness = Mathf.Max(0.01f, volumeRedistributionSharpness);
            maximumRedistributionHeightRatio = Mathf.Clamp(maximumRedistributionHeightRatio, 0f, 0.25f);
            coldBreakChancePerHammerHit = Mathf.Clamp01(coldBreakChancePerHammerHit);
            hardness = Mathf.Max(0.01f, hardness);
            coldDeformationMultiplier = Mathf.Max(0f, coldDeformationMultiplier);
            hotDeformationMultiplier = Mathf.Max(coldDeformationMultiplier, hotDeformationMultiplier);
            idealForgingTemperature = Mathf.Max(0.01f, idealForgingTemperature);
            temporaryShapeMatchScore = Mathf.Clamp(temporaryShapeMatchScore, 0f, 100f);
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        public void InitializeHeightMap()
        {
            heightMap = new float[gridWidth, gridLength];
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    heightMap[x, z] = initialThickness;
                }
            }

            RebuildMeshFromHeightMap();
        }

        public void IncreaseTemperature(float amount)
        {
            if (amount <= 0f)
            {
                UpdateTemperatureState();
                return;
            }

            currentTemperature = Mathf.Clamp(currentTemperature + amount, 0f, maximumTemperature);
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        public void DecreaseTemperature(float amount)
        {
            if (amount <= 0f)
            {
                UpdateTemperatureState();
                UpdateTemperatureVisual();
                return;
            }

            currentTemperature = Mathf.Clamp(currentTemperature - amount, 0f, maximumTemperature);
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        public void StartCooling()
        {
            isInsideForge = false;
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        public void SetInsideForge(bool value)
        {
            isInsideForge = value;
            UpdateTemperatureState();
            UpdateTemperatureVisual();
        }

        public bool IsHotEnoughForHammering()
        {
            return currentTemperature >= minimumHotTemperature;
        }

        public bool IsCompletelyCold()
        {
            return currentTemperature <= 0.01f;
        }

        public void SetSwordName(string value)
        {
            swordName = string.IsNullOrWhiteSpace(value) ? "Unnamed Sword" : value;
        }

        public void SetMaterialName(string value)
        {
            materialName = string.IsNullOrWhiteSpace(value) ? "Unknown Material" : value;
        }

        public void AttachHandle(SwordHandleData swordHandleData)
        {
            if (swordHandleData == null || isBroken)
            {
                return;
            }

            attachedSwordHandle = swordHandleData;
            if (swordHandleData.HandlePrefab == null)
            {
                return;
            }

            if (attachedHandleObject != null)
            {
                Destroy(attachedHandleObject);
            }

            attachedHandleObject = Instantiate(swordHandleData.HandlePrefab, transform);
            attachedHandleObject.transform.localPosition = Vector3.zero;
            attachedHandleObject.transform.localRotation = Quaternion.identity;
        }

        public void ApplyHammerHit(Vector3 worldHitPoint, float hammerPower)
        {
            ApplyHammerHit(worldHitPoint, hammerPower, 0.35f);
        }

        public void ApplyHammerHit(Vector3 worldHitPoint, float hammerPower, float impactRadius)
        {
            if (isBroken)
            {
                return;
            }

            if (currentTemperatureState == MetalTemperatureState.Cold)
            {
                TryBreakWhenCold();
                if (isBroken)
                {
                    return;
                }
            }

            if (!ModifyHeightMapWithHammer(worldHitPoint, Mathf.Clamp01(hammerPower), impactRadius))
            {
                return;
            }

            RebuildMeshFromHeightMap();
        }

        public void ApplyRefining(Vector3 worldRefiningPoint, float refiningPower, float refiningRadius, float bladeSharpeningPower = -1f)
        {
            if (isBroken || refiningRadius <= 0f)
            {
                return;
            }

            ModifyHeightMapWithRefining(worldRefiningPoint, refiningPower, refiningRadius);
            RebuildMeshFromHeightMap();
        }

        public float GetShapeMatchScore()
        {
            return temporaryShapeMatchScore;
        }

        public float GetSmoothnessScore()
        {
            EnsureHeightMap();
            return Mathf.Clamp(CalculateHeightMapSmoothness() * 100f, 0f, 100f);
        }

        public float GetSharpnessScore()
        {
            EnsureHeightMap();
            return Mathf.Clamp(CalculateHeightMapEdgeScore() * 100f, 0f, 100f);
        }

        public Vector3 GetCellLocalPosition(int gridX, int gridZ)
        {
            EnsureHeightMap();
            float normalizedX = gridWidth <= 1 ? 0f : gridX / (float)(gridWidth - 1);
            float normalizedZ = gridLength <= 1 ? 0f : gridZ / (float)(gridLength - 1);
            return new Vector3(
                Mathf.Lerp(-workpieceWidth * 0.5f, workpieceWidth * 0.5f, normalizedX),
                heightMap[gridX, gridZ],
                Mathf.Lerp(-workpieceLength * 0.5f, workpieceLength * 0.5f, normalizedZ));
        }

        public Vector3 GetCellWorldPosition(int gridX, int gridZ)
        {
            return transform.TransformPoint(GetCellLocalPosition(gridX, gridZ));
        }

        public float GetNormalizedHeight(int gridX, int gridZ)
        {
            EnsureHeightMap();
            return Mathf.InverseLerp(minimumThickness, maximumThickness, heightMap[gridX, gridZ]);
        }

        private bool ModifyHeightMapWithHammer(Vector3 worldHitPoint, float hammerPower, float impactRadius)
        {
            if (!deformationEnabled || impactRadius <= 0f)
            {
                return false;
            }

            EnsureHeightMap();
            float pressedAmount = CalculatePressedAmount(hammerPower) * CalculateTemperatureDeformationMultiplier();
            pressedAmount /= hardness;
            if (pressedAmount <= 0f)
            {
                return false;
            }

            Vector3 localHitPoint = transform.InverseTransformPoint(worldHitPoint);
            Vector2 impactCenter = new Vector2(localHitPoint.x, localHitPoint.z);
            float localImpactRadius = ConvertWorldRadiusToLocalRadius(impactRadius);
            float depressionRadius = Mathf.Max(0.0001f, localImpactRadius * Mathf.Clamp(hammerInfluenceRadiusMultiplier, 0.1f, 1.5f));
            float redistributionInnerRadiusMultiplier = Mathf.Clamp(volumeRedistributionInnerRadiusMultiplier, 1f, 1.2f);
            float redistributionOuterRadiusMultiplier = Mathf.Clamp(volumeRedistributionOuterRadiusMultiplier, redistributionInnerRadiusMultiplier + 0.01f, 1.4f);
            float redistributionInnerRadius = depressionRadius * redistributionInnerRadiusMultiplier;
            float redistributionOuterRadius = depressionRadius * redistributionOuterRadiusMultiplier;
            float[,] previousHeightMap = logHammerDeformationDebugInformation ? CopyHeightMap() : null;
            bool changedHeightMap = false;
            float totalPressedAmount = 0f;
            int depressedCellCount = 0;
            float maximumActualDepressionDepth = 0f;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 cellLocalPosition = GetCellLocalPosition(x, z);
                    Vector2 cellPosition = new Vector2(cellLocalPosition.x, cellLocalPosition.z);
                    float distanceFromImpact = Vector2.Distance(cellPosition, impactCenter);
                    float falloff = CalculateHammerFalloff(distanceFromImpact, depressionRadius);
                    if (falloff <= Mathf.Clamp01(minimumHammerFalloff))
                    {
                        continue;
                    }

                    float previousHeight = heightMap[x, z];
                    float heightReduction = pressedAmount * falloff;
                    float nextHeight = Mathf.Max(minimumThickness, previousHeight - heightReduction);
                    float appliedReduction = previousHeight - nextHeight;
                    if (appliedReduction <= 0f)
                    {
                        continue;
                    }

                    heightMap[x, z] = nextHeight;
                    totalPressedAmount += appliedReduction;
                    maximumActualDepressionDepth = Mathf.Max(maximumActualDepressionDepth, appliedReduction);
                    depressedCellCount++;
                    changedHeightMap = true;
                }
            }

            HammerRedistributionResult redistributionResult = default;
            if (changedHeightMap && redistributePressedVolume)
            {
                float maximumRedistributionHeightPerCell = pressedAmount * Mathf.Clamp(maximumRedistributionHeightRatio, 0f, 0.25f);
                redistributionResult = RedistributePressedVolume(
                    impactCenter,
                    redistributionInnerRadius,
                    redistributionOuterRadius,
                    totalPressedAmount,
                    maximumRedistributionHeightPerCell);
            }

            if (changedHeightMap && logHammerDeformationDebugInformation)
            {
                LogHammerDeformationDebugInformation(
                    impactCenter,
                    depressionRadius,
                    redistributionInnerRadius,
                    redistributionOuterRadius,
                    depressedCellCount,
                    redistributionResult.AffectedCellCount,
                    maximumActualDepressionDepth,
                    totalPressedAmount,
                    redistributionResult.TotalRedistributedHeight,
                    previousHeightMap);
            }

            return changedHeightMap;
        }

        private void ModifyHeightMapWithRefining(Vector3 worldRefiningPoint, float refiningPower, float refiningRadius)
        {
            EnsureHeightMap();
            float polishAmount = Mathf.Max(0f, refiningPower) * 0.002f;
            if (polishAmount <= 0f)
            {
                return;
            }

            Vector2 refiningCenter = new Vector2(worldRefiningPoint.x, worldRefiningPoint.z);
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 cellWorldPosition = GetCellWorldPosition(x, z);
                    Vector2 cellPosition = new Vector2(cellWorldPosition.x, cellWorldPosition.z);
                    if (Vector2.Distance(cellPosition, refiningCenter) > refiningRadius)
                    {
                        continue;
                    }

                    heightMap[x, z] = Mathf.Clamp(heightMap[x, z] - polishAmount, minimumThickness, maximumThickness);
                }
            }
        }

        private float CalculatePressedAmount(float hammerPower)
        {
            float normalizedPower = Mathf.Clamp01(hammerPower);
            if (normalizedPower < 0.35f)
            {
                return Mathf.Lerp(maxPressedAmount * 0.25f, maxPressedAmount * 0.3f, normalizedPower / 0.35f);
            }

            if (normalizedPower < 0.7f)
            {
                return Mathf.Lerp(maxPressedAmount * 0.5f, maxPressedAmount * 0.65f, (normalizedPower - 0.35f) / 0.35f);
            }

            if (normalizedPower < 0.95f)
            {
                return Mathf.Lerp(maxPressedAmount * 0.8f, maxPressedAmount * 0.9f, (normalizedPower - 0.7f) / 0.25f);
            }

            return maxPressedAmount;
        }

        private float CalculateTemperatureDeformationMultiplier()
        {
            float heatRatio = Mathf.Clamp01(currentTemperature / idealForgingTemperature);
            return Mathf.Lerp(coldDeformationMultiplier, hotDeformationMultiplier, heatRatio);
        }

        private float CalculateHammerFalloff(float distanceFromImpact, float influenceRadius)
        {
            float normalizedDistance = distanceFromImpact / Mathf.Max(0.0001f, influenceRadius);
            if (normalizedDistance >= 1f)
            {
                return 0f;
            }

            if (hammerFalloffMode == HammerFalloffMode.Linear)
            {
                return 1f - normalizedDistance;
            }

            float rawFalloff = Mathf.Exp(-hammerFalloffSharpness * normalizedDistance * normalizedDistance);
            float edgeFalloff = Mathf.Exp(-hammerFalloffSharpness);
            return Mathf.Clamp01((rawFalloff - edgeFalloff) / Mathf.Max(0.0001f, 1f - edgeFalloff));
        }

        private HammerRedistributionResult RedistributePressedVolume(
            Vector2 impactCenter,
            float innerRadius,
            float outerRadius,
            float totalPressedAmount,
            float maximumRedistributionHeightPerCell)
        {
            float redistributedAmount = totalPressedAmount * Mathf.Clamp(volumeRedistributionRatio, 0f, 0.35f);
            if (redistributedAmount <= 0f)
            {
                return default;
            }

            float totalRedistributionWeight = CalculateTotalRedistributionWeight(impactCenter, innerRadius, outerRadius);
            if (totalRedistributionWeight <= 0f)
            {
                return default;
            }

            HammerRedistributionResult result = default;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 cellLocalPosition = GetCellLocalPosition(x, z);
                    Vector2 cellPosition = new Vector2(cellLocalPosition.x, cellLocalPosition.z);
                    float distanceFromImpact = Vector2.Distance(cellPosition, impactCenter);
                    float redistributionWeight = CalculateRedistributionWeight(distanceFromImpact, innerRadius, outerRadius);
                    if (redistributionWeight <= 0f)
                    {
                        continue;
                    }

                    float requestedHeightIncrease = redistributedAmount * (redistributionWeight / totalRedistributionWeight);
                    float redistributedHeight = Mathf.Min(requestedHeightIncrease, maximumRedistributionHeightPerCell);
                    float previousHeight = heightMap[x, z];
                    float nextHeight = Mathf.Clamp(previousHeight + redistributedHeight, minimumThickness, maximumThickness);
                    float actualHeightIncrease = nextHeight - previousHeight;
                    if (actualHeightIncrease <= 0f)
                    {
                        continue;
                    }

                    heightMap[x, z] = nextHeight;
                    result.TotalRedistributedHeight += actualHeightIncrease;
                    result.AffectedCellCount++;
                }
            }

            return result;
        }

        private float CalculateTotalRedistributionWeight(Vector2 impactCenter, float innerRadius, float outerRadius)
        {
            float totalWeight = 0f;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 cellLocalPosition = GetCellLocalPosition(x, z);
                    Vector2 cellPosition = new Vector2(cellLocalPosition.x, cellLocalPosition.z);
                    float distanceFromImpact = Vector2.Distance(cellPosition, impactCenter);
                    totalWeight += CalculateRedistributionWeight(distanceFromImpact, innerRadius, outerRadius);
                }
            }

            return totalWeight;
        }

        private float CalculateRedistributionWeight(float distanceFromImpact, float innerRadius, float outerRadius)
        {
            if (distanceFromImpact < innerRadius || distanceFromImpact > outerRadius)
            {
                return 0f;
            }

            float normalizedRingPosition = Mathf.InverseLerp(innerRadius, outerRadius, distanceFromImpact);
            float ringWeight = 1f - Mathf.SmoothStep(0f, 1f, normalizedRingPosition);
            return Mathf.Pow(Mathf.Clamp01(ringWeight), volumeRedistributionSharpness);
        }

        private float[,] CopyHeightMap()
        {
            float[,] copiedHeightMap = new float[gridWidth, gridLength];
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    copiedHeightMap[x, z] = heightMap[x, z];
                }
            }

            return copiedHeightMap;
        }

        private void LogHammerDeformationDebugInformation(
            Vector2 impactCenter,
            float depressionRadius,
            float redistributionInnerRadius,
            float redistributionOuterRadius,
            int depressedCellCount,
            int redistributedCellCount,
            float maximumActualDepressionDepth,
            float totalActualDepressionHeight,
            float totalRedistributedHeight,
            float[,] previousHeightMap)
        {
            int changedCellCountOutsideAllowedRadius = CountChangedCellsOutsideRadius(previousHeightMap, impactCenter, redistributionOuterRadius);
            Debug.Log(
                "Hammer deformation debug" +
                " | depressionRadius=" + depressionRadius.ToString("0.0000") +
                " | redistributionInnerRadius=" + redistributionInnerRadius.ToString("0.0000") +
                " | redistributionOuterRadius=" + redistributionOuterRadius.ToString("0.0000") +
                " | depressedCells=" + depressedCellCount +
                " | redistributedCells=" + redistributedCellCount +
                " | maxActualDepressionDepth=" + maximumActualDepressionDepth.ToString("0.0000") +
                " | totalActualDepressionHeight=" + totalActualDepressionHeight.ToString("0.0000") +
                " | totalRedistributedHeight=" + totalRedistributedHeight.ToString("0.0000") +
                " | changedCellsOutsideAllowedRadius=" + changedCellCountOutsideAllowedRadius,
                this);
        }

        private int CountChangedCellsOutsideRadius(float[,] previousHeightMap, Vector2 impactCenter, float allowedRadius)
        {
            if (previousHeightMap == null)
            {
                return 0;
            }

            int changedCellCount = 0;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    if (Mathf.Approximately(previousHeightMap[x, z], heightMap[x, z]))
                    {
                        continue;
                    }

                    Vector3 cellLocalPosition = GetCellLocalPosition(x, z);
                    Vector2 cellPosition = new Vector2(cellLocalPosition.x, cellLocalPosition.z);
                    if (Vector2.Distance(cellPosition, impactCenter) > allowedRadius)
                    {
                        changedCellCount++;
                    }
                }
            }

            return changedCellCount;
        }

        private float ConvertWorldRadiusToLocalRadius(float worldRadius)
        {
            Vector3 lossyScale = transform.lossyScale;
            float horizontalScale = (Mathf.Abs(lossyScale.x) + Mathf.Abs(lossyScale.z)) * 0.5f;
            return worldRadius / Mathf.Max(0.0001f, horizontalScale);
        }

        private void EnsureHeightMap()
        {
            if (heightMap != null && heightMap.GetLength(0) == gridWidth && heightMap.GetLength(1) == gridLength)
            {
                return;
            }

            InitializeHeightMapData();
        }

        private void InitializeHeightMapData()
        {
            heightMap = new float[gridWidth, gridLength];
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    heightMap[x, z] = initialThickness;
                }
            }
        }

        private void RebuildMeshFromHeightMap()
        {
            EnsureHeightMap();
            CacheMeshComponents();

            HeightMapMeshData meshData = CreateHeightMapMeshData();

            if (generatedHeightMapMesh == null)
            {
                generatedHeightMapMesh = new Mesh();
                generatedHeightMapMesh.name = "Generated HeightMap Metal Mesh";
            }
            else
            {
                generatedHeightMapMesh.Clear();
            }

            generatedHeightMapMesh.indexFormat = meshData.Vertices.Length > 65000
                ? UnityEngine.Rendering.IndexFormat.UInt32
                : UnityEngine.Rendering.IndexFormat.UInt16;
            generatedHeightMapMesh.vertices = meshData.Vertices;
            generatedHeightMapMesh.triangles = meshData.Triangles;
            generatedHeightMapMesh.uv = meshData.Uvs;
            generatedHeightMapMesh.normals = meshData.Normals;
            generatedHeightMapMesh.RecalculateNormals();
            generatedHeightMapMesh.RecalculateTangents();
            generatedHeightMapMesh.RecalculateBounds();
            cachedMeshFilter.sharedMesh = generatedHeightMapMesh;
            UpdateMeshCollider();
        }

        private HeightMapMeshData CreateHeightMapMeshData()
        {
            List<Vector3> vertices = new List<Vector3>(gridWidth * gridLength * 2 + (gridWidth + gridLength) * 8);
            List<int> triangles = new List<int>((gridWidth - 1) * (gridLength - 1) * 12 + (gridWidth + gridLength - 2) * 24);
            List<Vector2> uvs = new List<Vector2>(vertices.Capacity);
            List<Vector3> normals = new List<Vector3>(vertices.Capacity);

            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    vertices.Add(GetCellLocalPosition(x, z));
                    uvs.Add(CreateGridUv(x, z));
                    normals.Add(CalculateTopNormal(x, z));
                }
            }

            int bottomVertexOffset = vertices.Count;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 topPosition = GetCellLocalPosition(x, z);
                    vertices.Add(new Vector3(topPosition.x, 0f, topPosition.z));
                    uvs.Add(CreateGridUv(x, z));
                    normals.Add(Vector3.down);
                }
            }

            for (int x = 0; x < gridWidth - 1; x++)
            {
                for (int z = 0; z < gridLength - 1; z++)
                {
                    int nearLeft = ToVertexIndex(x, z);
                    int nearRight = ToVertexIndex(x + 1, z);
                    int farLeft = ToVertexIndex(x, z + 1);
                    int farRight = ToVertexIndex(x + 1, z + 1);

                    int bottomNearLeft = bottomVertexOffset + nearLeft;
                    int bottomNearRight = bottomVertexOffset + nearRight;
                    int bottomFarLeft = bottomVertexOffset + farLeft;
                    int bottomFarRight = bottomVertexOffset + farRight;

                    if ((x + z) % 2 == 0)
                    {
                        AddTriangle(triangles, nearLeft, farLeft, nearRight);
                        AddTriangle(triangles, nearRight, farLeft, farRight);
                        AddTriangle(triangles, bottomNearLeft, bottomNearRight, bottomFarLeft);
                        AddTriangle(triangles, bottomNearRight, bottomFarRight, bottomFarLeft);
                    }
                    else
                    {
                        AddTriangle(triangles, nearLeft, farLeft, farRight);
                        AddTriangle(triangles, nearLeft, farRight, nearRight);
                        AddTriangle(triangles, bottomNearLeft, bottomFarRight, bottomFarLeft);
                        AddTriangle(triangles, bottomNearLeft, bottomNearRight, bottomFarRight);
                    }
                }
            }

            for (int x = 0; x < gridWidth - 1; x++)
            {
                AddSideQuad(x, 0, x + 1, 0, Vector3.back, vertices, triangles, uvs, normals);
                AddSideQuad(x + 1, gridLength - 1, x, gridLength - 1, Vector3.forward, vertices, triangles, uvs, normals);
            }

            for (int z = 0; z < gridLength - 1; z++)
            {
                AddSideQuad(0, z + 1, 0, z, Vector3.left, vertices, triangles, uvs, normals);
                AddSideQuad(gridWidth - 1, z, gridWidth - 1, z + 1, Vector3.right, vertices, triangles, uvs, normals);
            }

            return new HeightMapMeshData(vertices.ToArray(), triangles.ToArray(), uvs.ToArray(), normals.ToArray());
        }

        private Vector2 CreateGridUv(int gridX, int gridZ)
        {
            return new Vector2(gridX / (float)(gridWidth - 1), gridZ / (float)(gridLength - 1));
        }

        private Vector3 CalculateTopNormal(int gridX, int gridZ)
        {
            int leftX = Mathf.Max(0, gridX - 1);
            int rightX = Mathf.Min(gridWidth - 1, gridX + 1);
            int nearZ = Mathf.Max(0, gridZ - 1);
            int farZ = Mathf.Min(gridLength - 1, gridZ + 1);

            float xDistance = Mathf.Max(0.0001f, Mathf.Abs(GetCellLocalPosition(rightX, gridZ).x - GetCellLocalPosition(leftX, gridZ).x));
            float zDistance = Mathf.Max(0.0001f, Mathf.Abs(GetCellLocalPosition(gridX, farZ).z - GetCellLocalPosition(gridX, nearZ).z));
            float xSlope = (heightMap[rightX, gridZ] - heightMap[leftX, gridZ]) / xDistance;
            float zSlope = (heightMap[gridX, farZ] - heightMap[gridX, nearZ]) / zDistance;

            return new Vector3(-xSlope, 1f, -zSlope).normalized;
        }

        private void AddSideQuad(
            int firstX,
            int firstZ,
            int secondX,
            int secondZ,
            Vector3 normal,
            List<Vector3> vertices,
            List<int> triangles,
            List<Vector2> uvs,
            List<Vector3> normals)
        {
            Vector3 firstTop = GetCellLocalPosition(firstX, firstZ);
            Vector3 secondTop = GetCellLocalPosition(secondX, secondZ);
            Vector3 firstBottom = new Vector3(firstTop.x, 0f, firstTop.z);
            Vector3 secondBottom = new Vector3(secondTop.x, 0f, secondTop.z);
            int startIndex = vertices.Count;

            vertices.Add(firstBottom);
            vertices.Add(firstTop);
            vertices.Add(secondBottom);
            vertices.Add(secondTop);

            uvs.Add(new Vector2(0f, 0f));
            uvs.Add(new Vector2(0f, 1f));
            uvs.Add(new Vector2(1f, 0f));
            uvs.Add(new Vector2(1f, 1f));

            for (int normalIndex = 0; normalIndex < 4; normalIndex++)
            {
                normals.Add(normal);
            }

            AddTriangle(triangles, startIndex, startIndex + 1, startIndex + 2);
            AddTriangle(triangles, startIndex + 2, startIndex + 1, startIndex + 3);
        }

        private void AddTriangle(List<int> triangles, int first, int second, int third)
        {
            triangles.Add(first);
            triangles.Add(second);
            triangles.Add(third);
        }

        private int ToVertexIndex(int gridX, int gridZ)
        {
            return gridZ * gridWidth + gridX;
        }

        private struct HammerRedistributionResult
        {
            public int AffectedCellCount;
            public float TotalRedistributedHeight;
        }

        private struct HeightMapMeshData
        {
            public readonly Vector3[] Vertices;
            public readonly int[] Triangles;
            public readonly Vector2[] Uvs;
            public readonly Vector3[] Normals;

            public HeightMapMeshData(Vector3[] vertices, int[] triangles, Vector2[] uvs, Vector3[] normals)
            {
                Vertices = vertices;
                Triangles = triangles;
                Uvs = uvs;
                Normals = normals;
            }
        }

        private void CacheMeshComponents()
        {
            if (cachedMeshFilter == null)
            {
                cachedMeshFilter = GetComponent<MeshFilter>();
                if (cachedMeshFilter == null)
                {
                    cachedMeshFilter = gameObject.AddComponent<MeshFilter>();
                }
            }

            if (cachedMeshCollider == null)
            {
                cachedMeshCollider = GetComponent<MeshCollider>();
                if (cachedMeshCollider == null)
                {
                    cachedMeshCollider = gameObject.AddComponent<MeshCollider>();
                }
            }

            DisablePrimitiveColliders();
        }

        private void UpdateMeshCollider()
        {
            if (cachedMeshCollider == null)
            {
                return;
            }

            cachedMeshCollider.sharedMesh = null;
            cachedMeshCollider.sharedMesh = generatedHeightMapMesh;
        }

        private void DisablePrimitiveColliders()
        {
            Collider[] colliders = GetComponents<Collider>();
            for (int colliderIndex = 0; colliderIndex < colliders.Length; colliderIndex++)
            {
                Collider collider = colliders[colliderIndex];
                if (collider == null || collider is MeshCollider)
                {
                    continue;
                }

                collider.enabled = false;
            }
        }

        private float CalculateHeightMapSmoothness()
        {
            float totalDifference = 0f;
            int comparisonCount = 0;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    if (x + 1 < gridWidth)
                    {
                        totalDifference += Mathf.Abs(heightMap[x, z] - heightMap[x + 1, z]);
                        comparisonCount++;
                    }

                    if (z + 1 < gridLength)
                    {
                        totalDifference += Mathf.Abs(heightMap[x, z] - heightMap[x, z + 1]);
                        comparisonCount++;
                    }
                }
            }

            if (comparisonCount == 0)
            {
                return 1f;
            }

            float averageDifference = totalDifference / comparisonCount;
            return Mathf.Clamp01(1f - averageDifference / Mathf.Max(0.0001f, maximumThickness - minimumThickness));
        }

        private float CalculateHeightMapEdgeScore()
        {
            float centerHeight = GetAverageHeightInZRange(0.35f, 0.65f);
            float edgeHeight = (GetAverageHeightInZRange(0f, 0.15f) + GetAverageHeightInZRange(0.85f, 1f)) * 0.5f;
            if (centerHeight <= 0.0001f)
            {
                return 0f;
            }

            return Mathf.Clamp01((centerHeight - edgeHeight) / centerHeight);
        }

        private float GetAverageHeightInZRange(float minimumNormalizedZ, float maximumNormalizedZ)
        {
            float totalHeight = 0f;
            int cellCount = 0;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    float normalizedZ = z / (float)(gridLength - 1);
                    if (normalizedZ < minimumNormalizedZ || normalizedZ > maximumNormalizedZ)
                    {
                        continue;
                    }

                    totalHeight += heightMap[x, z];
                    cellCount++;
                }
            }

            return cellCount == 0 ? initialThickness : totalHeight / cellCount;
        }

        private void TryBreakWhenCold()
        {
            if (Random.value > coldBreakChancePerHammerHit)
            {
                return;
            }

            BreakIntoMetalScraps();
        }

        private void BreakIntoMetalScraps()
        {
            if (isBroken)
            {
                return;
            }

            isBroken = true;

            if (metalScrapPrefab != null)
            {
                GameObject metalScrapObject = Instantiate(metalScrapPrefab, transform.position, transform.rotation);
                MetalScrap metalScrap = metalScrapObject.GetComponent<MetalScrap>();
                if (metalScrap != null)
                {
                    metalScrap.InitializeFromWorkpiece(currentTemperature, gridWidth * gridLength);
                }
            }

            Destroy(gameObject);
        }

        private void UpdateTemperatureState()
        {
            if (IsCompletelyCold())
            {
                currentTemperatureState = MetalTemperatureState.Cold;
                return;
            }

            if (IsHotEnoughForHammering())
            {
                currentTemperatureState = MetalTemperatureState.Hot;
                return;
            }

            currentTemperatureState = isInsideForge ? MetalTemperatureState.Heating : MetalTemperatureState.Cooling;
        }

        private void CacheRendererColors()
        {
            cachedRenderers = GetComponentsInChildren<Renderer>();
            originalRendererColors = new Color[cachedRenderers.Length];

            for (int rendererIndex = 0; rendererIndex < cachedRenderers.Length; rendererIndex++)
            {
                Renderer cachedRenderer = cachedRenderers[rendererIndex];
                if (cachedRenderer == null || cachedRenderer.sharedMaterial == null)
                {
                    originalRendererColors[rendererIndex] = Color.white;
                    continue;
                }

                originalRendererColors[rendererIndex] = cachedRenderer.sharedMaterial.color;
            }
        }

        private void UpdateTemperatureVisual()
        {
            if (cachedRenderers == null || originalRendererColors == null || cachedRenderers.Length != originalRendererColors.Length)
            {
                CacheRendererColors();
            }

            bool shouldShowHeatedColor = currentTemperature >= minimumHotTemperature;
            for (int rendererIndex = 0; rendererIndex < cachedRenderers.Length; rendererIndex++)
            {
                Renderer cachedRenderer = cachedRenderers[rendererIndex];
                if (cachedRenderer == null)
                {
                    continue;
                }

                Material targetMaterial = Application.isPlaying ? cachedRenderer.material : cachedRenderer.sharedMaterial;
                if (targetMaterial == null)
                {
                    continue;
                }

                targetMaterial.color = shouldShowHeatedColor ? heatedMetalColor : originalRendererColors[rendererIndex];
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!debugGrid)
            {
                return;
            }

            EnsureHeightMap();
            Gizmos.color = Color.cyan;
            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridLength; z++)
                {
                    Vector3 cellWorldPosition = GetCellWorldPosition(x, z);
                    float normalizedHeight = GetNormalizedHeight(x, z);
                    Gizmos.color = Color.Lerp(Color.blue, Color.red, normalizedHeight);
                    Gizmos.DrawSphere(cellWorldPosition, 0.01f);
                }
            }
        }
    }
}
