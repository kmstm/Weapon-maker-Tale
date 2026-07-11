using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class Forge : MonoBehaviour
    {
        [Header("Heating")]
        [SerializeField] private float heatingSpeedPerSecond = 60f;
        [SerializeField] private Transform metalPlacementPoint;

        [Header("Runtime State")]
        [SerializeField] private MetalWorkpiece currentMetalWorkpiece;

        public MetalWorkpiece CurrentMetalWorkpiece { get { return currentMetalWorkpiece; } }

        private void Update()
        {
            HeatCurrentMetalWorkpiece();
        }

        private void OnValidate()
        {
            heatingSpeedPerSecond = Mathf.Max(0f, heatingSpeedPerSecond);
        }

        public bool HasMetalWorkpiece()
        {
            return currentMetalWorkpiece != null;
        }

        public void PlaceMetalWorkpiece(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || currentMetalWorkpiece != null)
            {
                return;
            }

            currentMetalWorkpiece = metalWorkpiece;
            currentMetalWorkpiece.SetInsideForge(true);

            if (metalPlacementPoint != null)
            {
                Transform metalTransform = currentMetalWorkpiece.transform;
                metalTransform.SetPositionAndRotation(metalPlacementPoint.position, metalPlacementPoint.rotation);
            }
        }

        public MetalWorkpiece RemoveMetalWorkpiece()
        {
            if (currentMetalWorkpiece == null)
            {
                return null;
            }

            MetalWorkpiece removedMetalWorkpiece = currentMetalWorkpiece;
            currentMetalWorkpiece = null;
            removedMetalWorkpiece.StartCooling();
            return removedMetalWorkpiece;
        }

        private void HeatCurrentMetalWorkpiece()
        {
            if (currentMetalWorkpiece == null)
            {
                return;
            }

            currentMetalWorkpiece.IncreaseTemperature(heatingSpeedPerSecond * Time.deltaTime);
        }
    }
}
