using System.Collections.Generic;
using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class HandleAttachmentController : MonoBehaviour
    {
        [SerializeField] private List<SwordHandleData> availableSwordHandles = new List<SwordHandleData>();
        [SerializeField] private SwordHandleData selectedSwordHandle;
        [SerializeField] private SwordHandleData attachedSwordHandle;

        public IReadOnlyList<SwordHandleData> AvailableSwordHandles { get { return availableSwordHandles; } }
        public SwordHandleData SelectedSwordHandle { get { return selectedSwordHandle; } }
        public SwordHandleData AttachedSwordHandle { get { return attachedSwordHandle; } }

        public void SelectSwordHandle(SwordHandleData swordHandleData)
        {
            if (swordHandleData == null)
            {
                return;
            }

            selectedSwordHandle = swordHandleData;
        }

        public void SelectSwordHandleByIndex(int handleIndex)
        {
            if (availableSwordHandles == null || availableSwordHandles.Count == 0)
            {
                return;
            }

            selectedSwordHandle = availableSwordHandles[Mathf.Clamp(handleIndex, 0, availableSwordHandles.Count - 1)];
        }

        public void AttachSelectedHandle(MetalWorkpiece metalWorkpiece)
        {
            if (metalWorkpiece == null || metalWorkpiece.IsBroken || selectedSwordHandle == null)
            {
                return;
            }

            attachedSwordHandle = selectedSwordHandle;
            metalWorkpiece.AttachHandle(selectedSwordHandle);
        }

        public bool HasSelectedHandle()
        {
            return selectedSwordHandle != null;
        }
    }
}
