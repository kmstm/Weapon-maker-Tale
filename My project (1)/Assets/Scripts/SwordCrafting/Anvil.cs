using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class Anvil : MonoBehaviour
    {
        [Header("Placement")]
        [SerializeField] private Transform metalPlacementPoint;
        [SerializeField] private MetalWorkpiece currentMetalWorkpiece;

        [Header("Hammer Targeting")]
        [SerializeField] private Camera craftingCamera;
        [SerializeField] private LayerMask metalHitLayerMask = ~0;

        public bool HasMetalWorkpiece()
        {
            return currentMetalWorkpiece != null && !currentMetalWorkpiece.IsBroken;
        }

        public void PlaceMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || HasMetalWorkpiece())
            {
                return;
            }

            currentMetalWorkpiece = metalWorkpiece;

            if (metalPlacementPoint != null)
            {
                Transform metalTransform = currentMetalWorkpiece.transform;
                metalTransform.SetPositionAndRotation(metalPlacementPoint.position, metalPlacementPoint.rotation);
            }
        }

        public MetalWorkpiece RemoveMetalWorkpiece()
        {
            if (!HasMetalWorkpiece())
            {
                currentMetalWorkpiece = null;
                return null;
            }

            MetalWorkpiece removedMetalWorkpiece = currentMetalWorkpiece;
            currentMetalWorkpiece = null;
            return removedMetalWorkpiece;
        }

        public bool TryGetHammerHitPoint(out Vector3 hitPoint)
        {
            hitPoint = Vector3.zero;

            if (!HasMetalWorkpiece())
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
            if (hitMetalWorkpiece != currentMetalWorkpiece)
            {
                return false;
            }

            hitPoint = hit.point;
            return true;
        }

        public MetalWorkpiece GetCurrentMetalWorkpiece()
        {
            return HasMetalWorkpiece() ? currentMetalWorkpiece : null;
        }
    }
}
