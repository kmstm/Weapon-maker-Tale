using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BlacksmithStory.SwordCrafting
{
    public static class SwordCraftingMouseInput
    {
        public static bool IsLeftButtonPressedThisFrame()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        public static bool IsLeftButtonHeld()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
            return Input.GetMouseButton(0);
#endif
        }

        public static bool IsLeftButtonReleasedThisFrame()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
#else
            return Input.GetMouseButtonUp(0);
#endif
        }

        public static Vector3 GetMousePosition()
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                return new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
            }

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null)
            {
                return Vector3.zero;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            return new Vector3(mousePosition.x, mousePosition.y, 0f);
#else
            return Input.mousePosition;
#endif
        }

        public static Vector2 GetMoveInput()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return Vector2.zero;
            }

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null)
            {
                return Vector2.zero;
            }

            Vector2 moveInput = Vector2.zero;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                moveInput.x -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                moveInput.x += 1f;
            }

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                moveInput.y -= 1f;
            }

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                moveInput.y += 1f;
            }

            return moveInput.sqrMagnitude > 1f ? moveInput.normalized : moveInput;
#else
            Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            return moveInput.sqrMagnitude > 1f ? moveInput.normalized : moveInput;
#endif
        }

        public static Vector2 GetLookDelta()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return Vector2.zero;
            }

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null)
            {
                return Vector2.zero;
            }

            return Mouse.current.delta.ReadValue();
#else
            return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
        }

        public static bool IsInteractPressedThisFrame()
        {
            if (BlueprintDrawingDesk.IsAnyDeskOpen)
            {
                return false;
            }

#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.F);
#endif
        }
    }
}
