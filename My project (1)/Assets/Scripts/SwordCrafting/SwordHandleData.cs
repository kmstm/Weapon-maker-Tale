using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    [CreateAssetMenu(fileName = "SwordHandleData", menuName = "Blacksmith Story/Sword Handle Data")]
    public class SwordHandleData : ScriptableObject
    {
        [SerializeField] private string handleDisplayName = "Simple Handle";
        [SerializeField] private GameObject handlePrefab;
        [SerializeField] private float gripQualityBonus = 5f;
        [SerializeField] private float appearanceScoreBonus = 5f;

        public string HandleDisplayName { get { return handleDisplayName; } }
        public GameObject HandlePrefab { get { return handlePrefab; } }
        public float GripQualityBonus { get { return gripQualityBonus; } }
        public float AppearanceScoreBonus { get { return appearanceScoreBonus; } }
    }
}
