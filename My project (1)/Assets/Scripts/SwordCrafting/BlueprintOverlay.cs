using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class BlueprintOverlay : MonoBehaviour
    {
        [Header("Rendering")]
        [SerializeField] private MeshRenderer overlayRenderer;
        [SerializeField] private float overlayTransparency = 0.45f;
        [SerializeField] private float overlayHeightOffset = 0.04f;
        [SerializeField] private Vector2 overlayWorldSize = new Vector2(1.8f, 1.2f);

        [Header("References")]
        [SerializeField] private Anvil targetAnvil;
        [SerializeField] private BlueprintDrawingDesk blueprintDrawingDesk;

        private Texture2D overlayTexture;
        private Texture2D sourceBlueprintTexture;
        private int sourceBlueprintRevision = -1;

        private void Awake()
        {
            ResolveRenderer();
            ApplyTransparency();
        }

        private void Update()
        {
            UpdateOverlay();
        }

        private void OnValidate()
        {
            overlayTransparency = Mathf.Clamp01(overlayTransparency);
            overlayHeightOffset = Mathf.Max(0f, overlayHeightOffset);
            overlayWorldSize.x = Mathf.Max(0.1f, overlayWorldSize.x);
            overlayWorldSize.y = Mathf.Max(0.1f, overlayWorldSize.y);
            ResolveRenderer();
            ApplyTransparency();
        }

        public void Configure(Anvil anvil, BlueprintDrawingDesk drawingDesk)
        {
            targetAnvil = anvil;
            blueprintDrawingDesk = drawingDesk;
            UpdateOverlay();
        }

        public void ShowOverlay()
        {
            if (overlayRenderer != null)
            {
                overlayRenderer.enabled = true;
            }
        }

        public void HideOverlay()
        {
            if (overlayRenderer != null)
            {
                overlayRenderer.enabled = false;
            }
        }

        public void SetOverlayTexture(Texture2D blueprintTexture)
        {
            if (overlayRenderer == null || overlayRenderer.sharedMaterial == null)
            {
                return;
            }

            Texture2D transparentTexture = GetTransparentOverlayTexture(blueprintTexture);
            overlayRenderer.material.mainTexture = transparentTexture;
        }

        private void UpdateOverlay()
        {
            ResolveRenderer();
            ResolveReferences();

            if (overlayRenderer == null || blueprintDrawingDesk == null || !blueprintDrawingDesk.HasBlueprintInk)
            {
                HideOverlay();
                return;
            }

            SetOverlayTexture(blueprintDrawingDesk.BlueprintTexture);
            ApplyTransparency();
            MoveOverlayToTargetSurface();
            ShowOverlay();
        }

        private void ResolveReferences()
        {
            if (targetAnvil == null)
            {
                targetAnvil = FindFirstObjectByType<Anvil>();
            }

            if (blueprintDrawingDesk == null)
            {
                blueprintDrawingDesk = FindFirstObjectByType<BlueprintDrawingDesk>();
            }
        }

        private void MoveOverlayToTargetSurface()
        {
            Bounds surfaceBounds;
            if (!TryGetTargetSurfaceBounds(out surfaceBounds))
            {
                return;
            }

            transform.position = new Vector3(surfaceBounds.center.x, surfaceBounds.max.y + overlayHeightOffset, surfaceBounds.center.z);
            transform.rotation = Quaternion.identity;
            transform.localScale = new Vector3(overlayWorldSize.x * 0.1f, 1f, overlayWorldSize.y * 0.1f);
        }

        private bool TryGetTargetSurfaceBounds(out Bounds surfaceBounds)
        {
            surfaceBounds = new Bounds(transform.position, Vector3.one);

            MetalWorkpiece metalWorkpiece = targetAnvil == null ? null : targetAnvil.GetCurrentMetalWorkpiece();
            if (metalWorkpiece != null && TryGetRendererBounds(metalWorkpiece.gameObject, out surfaceBounds))
            {
                return true;
            }

            return targetAnvil != null && TryGetRendererBounds(targetAnvil.gameObject, out surfaceBounds);
        }

        private bool TryGetRendererBounds(GameObject targetObject, out Bounds bounds)
        {
            bounds = new Bounds(Vector3.zero, Vector3.zero);
            if (targetObject == null)
            {
                return false;
            }

            Renderer[] renderers = targetObject.GetComponentsInChildren<Renderer>();
            bool foundRenderer = false;
            for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
            {
                Renderer renderer = renderers[rendererIndex];
                if (renderer == null || renderer == overlayRenderer)
                {
                    continue;
                }

                if (!foundRenderer)
                {
                    bounds = renderer.bounds;
                    foundRenderer = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return foundRenderer;
        }

        private void ApplyTransparency()
        {
            ResolveRenderer();
            if (overlayRenderer == null || overlayRenderer.sharedMaterial == null)
            {
                return;
            }

            Material overlayMaterial = Application.isPlaying ? overlayRenderer.material : overlayRenderer.sharedMaterial;
            ConfigureTransparentMaterial(overlayMaterial);
            Color color = overlayMaterial.color;
            color.a = 1f;
            overlayMaterial.color = color;
        }

        private Texture2D GetTransparentOverlayTexture(Texture2D blueprintTexture)
        {
            if (blueprintTexture == null)
            {
                return null;
            }

            int currentRevision = blueprintDrawingDesk == null ? 0 : blueprintDrawingDesk.BlueprintRevision;
            if (overlayTexture != null && sourceBlueprintTexture == blueprintTexture && sourceBlueprintRevision == currentRevision)
            {
                return overlayTexture;
            }

            if (overlayTexture == null || overlayTexture.width != blueprintTexture.width || overlayTexture.height != blueprintTexture.height)
            {
                overlayTexture = new Texture2D(blueprintTexture.width, blueprintTexture.height, TextureFormat.RGBA32, false);
                overlayTexture.filterMode = FilterMode.Point;
                overlayTexture.wrapMode = TextureWrapMode.Clamp;
            }

            Color[] sourcePixels = blueprintTexture.GetPixels();
            Color[] overlayPixels = new Color[sourcePixels.Length];
            for (int pixelIndex = 0; pixelIndex < sourcePixels.Length; pixelIndex++)
            {
                Color sourceColor = sourcePixels[pixelIndex];
                if (sourceColor.grayscale < 0.6f)
                {
                    overlayPixels[pixelIndex] = new Color(0f, 0f, 0f, overlayTransparency);
                }
                else
                {
                    overlayPixels[pixelIndex] = Color.clear;
                }
            }

            overlayTexture.SetPixels(overlayPixels);
            overlayTexture.Apply();
            sourceBlueprintTexture = blueprintTexture;
            sourceBlueprintRevision = currentRevision;
            return overlayTexture;
        }

        private void ConfigureTransparentMaterial(Material material)
        {
            if (material == null)
            {
                return;
            }

            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private void ResolveRenderer()
        {
            if (overlayRenderer == null)
            {
                overlayRenderer = GetComponent<MeshRenderer>();
            }
        }
    }
}
