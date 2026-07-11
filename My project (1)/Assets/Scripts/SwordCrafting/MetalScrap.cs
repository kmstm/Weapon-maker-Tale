using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class MetalScrap : MonoBehaviour
    {
        [Header("Remelting Data")]
        [SerializeField] private float sourceTemperature;
        [SerializeField] private int sourceCellCount;
        [SerializeField] private bool canBeRemelted = true;

        public float SourceTemperature { get { return sourceTemperature; } }
        public int SourceCellCount { get { return sourceCellCount; } }
        public int SourceShapePointCount { get { return sourceCellCount; } }
        public bool CanBeRemelted { get { return canBeRemelted; } }

        public void InitializeFromWorkpiece(float workpieceTemperature, int workpieceCellCount)
        {
            sourceTemperature = Mathf.Max(0f, workpieceTemperature);
            sourceCellCount = Mathf.Max(0, workpieceCellCount);
            canBeRemelted = true;
        }
    }
}
