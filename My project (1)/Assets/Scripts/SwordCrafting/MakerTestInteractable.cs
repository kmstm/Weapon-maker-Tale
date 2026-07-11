using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class MakerTestInteractable : MonoBehaviour
    {
        [SerializeField] private MakerTestInteractionAction interactionAction;
        [SerializeField] private string displayName;

        public MakerTestInteractionAction InteractionAction { get { return interactionAction; } }
        public string DisplayName { get { return displayName; } }

        public void Configure(MakerTestInteractionAction action, string name)
        {
            interactionAction = action;
            displayName = name;
            gameObject.name = name;
        }
    }
}
