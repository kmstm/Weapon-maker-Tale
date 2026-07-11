using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    public class MakerTestPlayerController : MonoBehaviour
    {
        [SerializeField] private float movementSpeed = 3.5f;
        [SerializeField] private float mouseSensitivity = 0.12f;
        [SerializeField] private float minimumPitch = -75f;
        [SerializeField] private float maximumPitch = 75f;
        [SerializeField] private bool lockCursorOnPlay = true;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Vector3 cameraLocalPosition = new Vector3(0f, 0.72f, 0f);
        [SerializeField] private Vector3 cameraLocalEulerAngles = Vector3.zero;

        private float cameraPitch;

        private void Start()
        {
            if (cameraTransform != null)
            {
                cameraTransform.SetParent(transform);
                cameraTransform.localPosition = cameraLocalPosition;
                cameraTransform.localRotation = Quaternion.Euler(cameraLocalEulerAngles);
            }

            cameraPitch = cameraLocalEulerAngles.x;

            if (lockCursorOnPlay)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            UpdateLookRotation();
            UpdateMovement();
        }

        private void UpdateLookRotation()
        {
            Vector2 lookDelta = SwordCraftingMouseInput.GetLookDelta() * mouseSensitivity;
            transform.Rotate(Vector3.up, lookDelta.x, Space.World);

            cameraPitch = Mathf.Clamp(cameraPitch - lookDelta.y, minimumPitch, maximumPitch);
            if (cameraTransform != null)
            {
                cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
            }
        }

        private void UpdateMovement()
        {
            Vector2 moveInput = SwordCraftingMouseInput.GetMoveInput();
            Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;
            movement.y = 0f;
            transform.position += movement * movementSpeed * Time.deltaTime;
        }
    }
}
