using UnityEngine;


namespace ChobiAssets.KTP
{

    public class Camera_Rotate_Input_02_Mobile_CS : Camera_Rotate_Input_00_Base_CS
    {
#if UNITY_ANDROID || UNITY_IPHONE

        bool isCameraButtonDown;
        Vector3 previousTouchPos;
#if !UNITY_EDITOR
        int fingerID;
#endif


        public override void Get_Input()
        {
            // Start camera rotation.
            if (isCameraButtonDown == false && (Key_Bindings_CS.IsCameraButtonPressing || Key_Bindings_CS.IsLockButtonPressing))
            { // Camera button is pressed.
                isCameraButtonDown = true;
#if UNITY_EDITOR
                previousTouchPos = Input.mousePosition;
#else
                if (Input.touches.Length == 0)
                {
                    return;
                }
                var currentTouch = Input.touches[Input.touches.Length - 1];
				fingerID = currentTouch.fingerId;
				previousTouchPos = currentTouch.position;
#endif
                return;
            }

            // Camera rotation.
            if (isCameraButtonDown && (Key_Bindings_CS.IsCameraButtonPressing || Key_Bindings_CS.IsLockButtonPressing))
            { // Camera button is being pressed.
#if UNITY_EDITOR
                var currentTouchPos = Input.mousePosition;
#else
                var currentTouch = new Touch();
                for (int i = 0; i < Input.touches.Length; i++)
                {
                    if (fingerID == Input.touches[i].fingerId)
                    {
                        currentTouch = Input.touches[i];
                    }
                }
                var currentTouchPos = currentTouch.position;
#endif
                //Original right code
                //cameraRotateScript.rotationInput.y = (currentTouchPos.x - previousTouchPos.x) * General_Settings_CS.cameraRotationSensibilityMobile;

                //Worked for PC
                //cameraRotateScript.rotationInput = Key_Bindings_CS.GetCameraRotationAxis() * General_Settings_CS.cameraRotationSensibility;

                //Originally commented, probably wrong code
                //cameraRotateScript.rotationInput.z = -(currentTouchPos.y - previousTouchPos.y) * General_Settings_CS.cameraRotationSensibilityMobile * 0.5f;

                cameraRotateScript.rotationInput.y = (currentTouchPos.x - previousTouchPos.x) * General_Settings_CS.cameraRotationSensibilityMobile;
                cameraRotateScript.rotationInput.z = (previousTouchPos.y - currentTouchPos.y) * General_Settings_CS.cameraRotationSensibilityMobile;

                previousTouchPos = currentTouchPos;
                return;
            }

            // Finish camera rotation.
            if (isCameraButtonDown && (Key_Bindings_CS.IsCameraButtonPressing == false || Key_Bindings_CS.IsLockButtonPressing == false))
            { // Camera button is released.
                isCameraButtonDown = false;
                cameraRotateScript.rotationInput = Vector3.zero;
            }
        }
#endif
    }

}