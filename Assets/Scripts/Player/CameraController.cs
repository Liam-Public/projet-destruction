using UnityEngine.InputSystem;
using UnityEngine;
using Menus;
using Utils;

namespace Player
{
    /// <summary>
    /// Used to move the camera direction according to the movement of the mouse
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Attributes")] 
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Camera arrowCamera;
        [SerializeField] private Camera handCamera;

        // Private attributes
        private float mouseSensitivity;
        private float xRotation;

        // Player input actions
        private PlayerInputActions playerActions;
        private InputAction lookAction;

        //deltaTime
        private float lastDeltaTime = 999;

        private void Awake()
        {
            playerActions = new PlayerInputActions();
            Cursor.lockState = CursorLockMode.Locked;

            Settings.instance.onMouseSensitivityChanged.AddListener(newSensitivity => mouseSensitivity = newSensitivity * 10);

            Settings.instance.onFOVChanged.AddListener(newFOV => {
                playerCamera.fieldOfView = newFOV;
                arrowCamera.fieldOfView = newFOV;
                handCamera.fieldOfView = newFOV;
            });
        }

        private static float Average(float[] list) 
        {
            float total = 0;
            float notNull = 0;
            foreach (float t in list)
            {
                total += t;
                if (t != 0) notNull++;
            }

            if (notNull == 0)
                return 0;

            return total / notNull;
        }

        private void Update()
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 lookDir = lookAction.ReadValue<Vector2>() * (mouseSensitivity * Mathf.Min(lastDeltaTime * 1.1f, Time.deltaTime));
                lastDeltaTime = Mathf.Min(lastDeltaTime * 1.1f, Time.deltaTime);
                if (lastDeltaTime == 0) lastDeltaTime = Time.deltaTime;

                xRotation -= lookDir.y;
                xRotation = Mathf.Clamp(xRotation, -90f, 90f);

                playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                transform.Rotate(Vector3.up * lookDir.x);
            }
        }



        private void OnEnable()
        {
            lookAction = playerActions.Player.Look;
            lookAction.Enable();
        }



        private void OnDisable()
        {
            lookAction.Disable();
        }
    }
}