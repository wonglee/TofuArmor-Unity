using UnityEngine;


namespace ChobiAssets.KTP
{

    public class Key_Bindings_CS
    {
        /*
         * You can change the key bindings form this script.
        */


#if !UNITY_ANDROID && !UNITY_IPHONE
        // Move axes
        public static string moveVerticalAxisName = "Vertical";
        public static string moveHorizontalAxisName = "Horizontal";

        // Lock on/off
        public static KeyCode lockOnFrontKeyCode = KeyCode.Space;
        public static KeyCode lockOnLeftKeyCode = KeyCode.Q;
        public static KeyCode lockOnRightKeyCode = KeyCode.E;

        // Switch aiming
        public static KeyCode switchAimingModeKeyCode = KeyCode.Mouse2;

        // Aiming key
        public static KeyCode aimingKeyCode = KeyCode.Mouse1;

        // Fire key
        public static KeyCode fireKeyCode = KeyCode.Mouse0;

        

        // Camera zooming axes
        public static string cameraZoomingAxisName = "Mouse ScrollWheel";

        // Quit key
        public static KeyCode quitKeyCode = KeyCode.Escape;

        // Restart keys
        public static KeyCode restartKeyCode = KeyCode.Backspace;
        public static KeyCode restartAltKeyCode = KeyCode.Tab;

        // Pause key
        public static KeyCode pauseKeyCode = KeyCode.P;

        // Switch cursor mode key
        public static KeyCode switchCursorModeKeyCode = KeyCode.LeftShift;

#else
		// Quit key
		public static KeyCode quitKeyCode = KeyCode.Escape; // Return button on Android.
#endif


#if !UNITY_ANDROID && !UNITY_IPHONE
        // Move axis
        public static Vector2 GetMoveAxis()
        {
            Vector2 axis;
            axis.x = Input.GetAxisRaw(moveHorizontalAxisName);
            axis.y = Input.GetAxisRaw(moveVerticalAxisName);
            axis.y = Mathf.Clamp(axis.y, -0.5f, 1.0f);
            return axis;
        }
        
        // Lock on/off (Down)
        public static bool IsLockOnFrontKeyDown()
        {
            return (Input.GetKeyDown(lockOnFrontKeyCode));
        }
        public static bool IsLockOnLeftKeyDown()
        {
            return (Input.GetKeyDown(lockOnLeftKeyCode));
        }
        public static bool IsLockOnRightKeyDown()
        {
            return (Input.GetKeyDown(lockOnRightKeyCode));
        }

        // Switch aiming mode (Down)
        public static bool IsSwitchAimingModeKeyDown()
        {
            return Input.GetKeyDown(switchAimingModeKeyCode);
        }

        // Aiming (Pressing, Down, Up)
        public static bool IsAimingKeyPressing()
        {
            return (Input.GetKey(aimingKeyCode));
        }
        public static bool IsAimingKeyDown()
        {
            return (Input.GetKeyDown(aimingKeyCode));
        }
        public static bool IsAimingKeyUp()
        {
            return (Input.GetKeyUp(aimingKeyCode));
        }

        // Fire (Pressing)
        public static bool IsFireKeyPressing()
        {
            return (Input.GetKey(fireKeyCode));
        }

        

        // Camera zooming axis
        public static float GetCameraZoomingAxis()
        {
            return Input.GetAxis(cameraZoomingAxisName);
        }

        // Quit key (Down)
        public static bool IsQuitKeyDown()
        {
            return Input.GetKeyDown(quitKeyCode);
        }

        // Restart keys (Down)
        public static bool IsRestartKeyDown()
        {
            return Input.GetKeyDown(restartKeyCode) || Input.GetKeyDown(restartAltKeyCode);
        }

        // Pause key (Down)
        public static bool IsPauseKeyDown()
        {
            return Input.GetKeyDown(pauseKeyCode);
        }

        // Switch cursor mode key (Down)
        public static bool IsSwitchCursorModeKeyDown()
        {
            return Input.GetKeyDown(switchCursorModeKeyCode);
        }


#else
        // Move buttons.
        public static bool IsForwardButtonPressing;
        public static bool IsBackwardButtonPressing;
        public static bool IsLeftButtonPressing;
        public static bool IsRightButtonPressing;
        public static bool IsStopButtonPressing;

        // Lock button.
        public static bool IsLockButtonPressing;

        // Aiming button.
        public static bool IsAimButtonPressing;

        // Fire button.
        public static bool IsFireButtonPressing;

        // Camera button.
        public static bool IsCameraButtonPressing;

        // Zoom button.
        public static bool IsZoomButtonPressing;

        // Quit key.
        public static bool IsQuitKeyDown()
        {
            return Input.GetKeyDown(quitKeyCode);
        }

        // Pause button.
        public static bool IsPauseButtonPressing;

#endif

        // Camera rotation axes
        public static string cameraHorizontalAxisName = "Mouse X";
        public static string cameraVerticalAxisName = "Mouse Y";

        // Camera rotation axis
        public static Vector3 GetCameraRotationAxis()
        {
            Vector3 axis;
            axis.x = 0.0f;
            axis.y = Input.GetAxis(cameraHorizontalAxisName);
            axis.z = -Input.GetAxis(cameraVerticalAxisName) * 0.5f;
            return axis;
        }

        // Aiming axes
        public static string aimingHorizontalAxisName = "Mouse X";
        public static string aimingVerticalAxisName = "Mouse Y";

        // Aiming axis
        public static Vector3 GetAimingAxis()
        {
            Vector3 axis;
            axis.x = Input.GetAxis(aimingHorizontalAxisName);
            axis.y = Input.GetAxis(aimingVerticalAxisName);
            axis.z = 0.0f;
            return axis;
        }

    }
}
