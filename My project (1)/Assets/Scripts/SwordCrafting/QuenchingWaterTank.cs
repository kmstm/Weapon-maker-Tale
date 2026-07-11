using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class QuenchingWaterTank : MonoBehaviour
    {
        [SerializeField] private Transform quenchingPlacementPoint;
        [SerializeField] private float quenchingTemperatureDrop = 800f;
        [SerializeField] private MetalWorkpiece currentMetalWorkpiece;

        public MetalWorkpiece CurrentMetalWorkpiece { get { return currentMetalWorkpiece; } }

        private void OnValidate()
        {
            quenchingTemperatureDrop = Mathf.Max(0f, quenchingTemperatureDrop);
        }

        public void PlaceMetalWorkpieceForQuenching(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || HasMetalWorkpiece())
            {
                return;
            }

            currentMetalWorkpiece = metalWorkpiece;
            currentMetalWorkpiece.StartCooling();
            currentMetalWorkpiece.DecreaseTemperature(quenchingTemperatureDrop);

            if (quenchingPlacementPoint != null)
            {
                Transform metalTransform = currentMetalWorkpiece.transform;
                metalTransform.SetPositionAndRotation(quenchingPlacementPoint.position, quenchingPlacementPoint.rotation);
            }
        }

        public bool HasMetalWorkpiece()
        {
            return currentMetalWorkpiece != null && !currentMetalWorkpiece.IsBroken;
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
    }
}
