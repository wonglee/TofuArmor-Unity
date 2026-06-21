using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace ChobiAssets.KTP
{

    public class Touch_Pad_Event_Listener_CS : MonoBehaviour
    {

#if UNITY_ANDROID || UNITY_IPHONE

        // Move buttons.
        public void ForwardButtonDown()
        {
            Key_Bindings_CS.IsForwardButtonPressing = true;
        }
        public void ForwardButtonUp()
        {
            Key_Bindings_CS.IsForwardButtonPressing = false;
        }

        public void BackwardButtonDown()
        {
            Key_Bindings_CS.IsBackwardButtonPressing = true;
        }
        public void BackwardButtonUp()
        {
            Key_Bindings_CS.IsBackwardButtonPressing = false;
        }

        public void LeftButtonDown()
        {
            Key_Bindings_CS.IsLeftButtonPressing = true;
        }
        public void LeftButtonUp()
        {
            Key_Bindings_CS.IsLeftButtonPressing = false;
        }

        public void RightButtonDown()
        {
            Key_Bindings_CS.IsRightButtonPressing = true;
        }
        public void RightButtonUp()
        {
            Key_Bindings_CS.IsRightButtonPressing = false;
        }

        public void StopButtonDown()
        {
            Key_Bindings_CS.IsStopButtonPressing = true;
        }
        public void StopButtonUp()
        {
            Key_Bindings_CS.IsStopButtonPressing = false;
        }


        // Lock button.
        public void LockButtonDown()
        {
            Key_Bindings_CS.IsLockButtonPressing = true;
        }
        public void LockButtonUp()
        {
            Key_Bindings_CS.IsLockButtonPressing = false;
        }


        // Aim button.
        public void AimButtonDown()
        {
            Key_Bindings_CS.IsAimButtonPressing = true;
        }
        public void AimButtonUp()
        {
            Key_Bindings_CS.IsAimButtonPressing = false;
        }


        // Aim button.
        public void FireButtonDown()
        {
            Key_Bindings_CS.IsFireButtonPressing = true;
        }
        public void FireButtonUp()
        {
            Key_Bindings_CS.IsFireButtonPressing = false;
        }


        // Camera button.
        public void CameraButtonDown()
        {
            Key_Bindings_CS.IsCameraButtonPressing = true;
        }
        public void CameraButtonUp()
        {
            Key_Bindings_CS.IsCameraButtonPressing = false;
        }


        // Zoom button.
        public void ZoomButtonDown()
        {
            Key_Bindings_CS.IsZoomButtonPressing = true;
        }
        public void ZoomButtonUp()
        {
            Key_Bindings_CS.IsZoomButtonPressing = false;
        }


        // Pause button.
        public void PauseButtonDown()
        {
            Key_Bindings_CS.IsPauseButtonPressing = true;
        }
        public void PauseButtonUp()
        {
            Key_Bindings_CS.IsPauseButtonPressing = false;
        }

#endif

    }

}
