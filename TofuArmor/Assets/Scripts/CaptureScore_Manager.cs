using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ChobiAssets.KTP {
    public class CaptureScore_Manager : Score_Manager_CS
    {
        
        /// <summary>
        /// enemyTotalKilled = friendly points
        /// friendtotalkilled = enemy points
        /// </summary>
        private void Update()
        {
            //if (!isFinished)
            //{
            //    foreach (CaptureZone flag in flags)
            //    {
            //        if (flag.captured == 0)
            //        {
            //            enemyTotalKilled++;
            //        } else if (flag.captured == 1)
            //        {
            //            friendTotalKilled++;
            //        }
            //    }
            //}
            if (enemyTotalKilled >= requiredKillCount)
            { // Player has won.
                StartCoroutine("Ending_Effects", true);
                return;
            }
            if (friendTotalKilled >= requiredKillCount)
            { // Player has lost.
                StartCoroutine("Ending_Effects", false);
                return;
            }
        }
        public override void Update_Kills_Count(Spawner_CS spwanerScript)
        {
            
        }
        public override void Update_Killed_Count(Spawner_CS spwanerScript)
        {
        }
        public override void Update_Total_Killed(int relationship, int count)
        {

        }
    }
}
