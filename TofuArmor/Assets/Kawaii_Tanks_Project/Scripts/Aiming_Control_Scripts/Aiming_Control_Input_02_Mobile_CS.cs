using UnityEngine;


namespace ChobiAssets.KTP
{

    public class Aiming_Control_Input_02_Mobile_CS : Aiming_Control_Input_00_Base_CS
    {
#if UNITY_ANDROID || UNITY_IPHONE

        bool isLockButtonDown;
        bool isAimButtonDown;
        Vector3 aimingPreviousTouchPos;
#if !UNITY_EDITOR
        int aimingFingerID;
#endif

        public override void Prepare(Aiming_Control_CS aimingScript)
        {
            this.aimingScript = aimingScript;

            // Set the "useAutoTurn".
            aimingScript.useAutoTurn = true;

            // Enable the "useAutoLead".
            aimingScript.useAutoLead = true;

            // Set the initial aiming mode.
            aimingScript.mode = 1; // Free aiming.
            aimingScript.Switch_Mode();
        }


        public override void Get_Input()
        {
            Lock_On();
            if (aimingScript.mode == 0)
                if (Key_Bindings_CS.IsCameraButtonPressing)
                {
                    // Set the initial aiming mode.
                    aimingScript.mode = 1; // Free aiming.
                    aimingScript.Switch_Mode();
                }

            if (aimingScript.mode == 1)
            { // Free aiming.
                screenCenter.x = Screen.width * 0.5f;
                screenCenter.y = Screen.height * 0.7f;
                aimingScript.Cast_Ray_Free(screenCenter);
            }

            Aiming();
        }

        
        void Lock_On()
        {
            // Start lock on process.
            if (isLockButtonDown == false && Key_Bindings_CS.IsLockButtonPressing)
            {
                isLockButtonDown = true;
#if UNITY_EDITOR
                aimingScript.Touch_Lock(Input.mousePosition);
#else
                aimingScript.Touch_Lock(Input.touches[Input.touches.Length - 1].position);
#endif
                return;
            }

            // Set the button down flag.
            if (isLockButtonDown && Key_Bindings_CS.IsLockButtonPressing == false)
            {
                isLockButtonDown = false;
            }
        }


        void Aiming()
        {
            // Start aiming process.
            if (isAimButtonDown == false && Key_Bindings_CS.IsAimButtonPressing)
            { // Aiming button is pressed.
                isAimButtonDown = true;

#if UNITY_EDITOR
                aimingPreviousTouchPos = Input.mousePosition;
#else
				aimingFingerID = Input.touches.Length - 1;
				aimingPreviousTouchPos = Input.touches [aimingFingerID].position;
#endif
                return;
            }

            // Control aiming.
            if (isAimButtonDown && Key_Bindings_CS.IsAimButtonPressing)
            { // Aiming button is being pressed.
                // Control adjusting angle.
#if UNITY_EDITOR
                Vector3 currentTouchPos = Input.mousePosition;
#else
				if (Input.touches.Length <= aimingFingerID)
                { // Lost finger ID.
					return;
				}
				Vector3 currentTouchPos = Input.touches [aimingFingerID].position;
#endif
                aimingScript.adjustAngle += (currentTouchPos - aimingPreviousTouchPos) * General_Settings_CS.aimingSensibilityMobile;
                aimingPreviousTouchPos = currentTouchPos;
                return;
            }

            // Finish aiming.
            if (isAimButtonDown && Key_Bindings_CS.IsAimButtonPressing == false)
            { // Aiming button is released.
                isAimButtonDown = false;
                aimingScript.adjustAngle = Vector3.zero;
                return;
            }

            //// Camera rotation.
            //if (Key_Bindings_CS.IsCameraButtonPressing)
            //{
            //    //Free aiming
            //    // Find the target.
            //    screenCenter.x = Screen.width * 0.5f;
            //    screenCenter.y = Screen.height * 0.6f;
            //    aimingScript.Cast_Ray_Free(screenCenter);
            //}
        }
#endif
    }

}