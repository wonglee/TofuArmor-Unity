using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ChobiAssets.KTP {
    public class EliminateScore_Manager : Score_Manager_CS
    {
        public int numberOfLives = 5;
        public override void Update_Kills_Count(Spawner_CS spwanerScript)
        {
            if (isFinished)
            {
                return;
            }
            if (spwanerScript.isPlayer || spwanerScript.relationship == 1) { 
                tanksDictionary[spwanerScript].killsCount += 1;

                // Call "Tank_List_CS" to update the list.
                if (Tank_List_CS.instance)
                {
                    var valueString = tanksDictionary[spwanerScript].killsCount.ToString();
                    Tank_List_CS.instance.Update_Tank_List(spwanerScript, 1, valueString);
                }
            }
        }
        public override void Update_Killed_Count(Spawner_CS spwanerScript)
        {
            if (isFinished)
            {
                return;
            }
            if (spwanerScript.isPlayer || spwanerScript.relationship == 1)
            {
                // Update the dictionary.
                tanksDictionary[spwanerScript].killedCount += 1;

                // Call "Tank_List_CS" to update the list.
                if (Tank_List_CS.instance)
                {
                    var valueString = tanksDictionary[spwanerScript].killedCount.ToString();
                    Tank_List_CS.instance.Update_Tank_List(spwanerScript, 2, valueString);
                }

                // Update the total killed counts.
                Update_Total_Killed(spwanerScript.relationship, spwanerScript.cost);
            }
            

        }
        public override void Update_Total_Killed(int relationship, int count)
        {
            switch (relationship)
            {
                case 0: // Friend.
                    friendTotalKilled += count;
                    break;

                case 1: // Enemy.
                    enemyTotalKilled += count;
                    break;
            }

            // Call "KillCounter_CS" in the scene to update the values.
            if (KillCounter_CS.instance)
            {
                KillCounter_CS.instance.Update_KillCounter((relationship == 0), requiredKillCount, numberOfLives, enemyTotalKilled, friendTotalKilled);
            }

            // Check the total killed counts.
            if (enemyTotalKilled >= requiredKillCount)
            { // Player has won.
                StartCoroutine("Ending_Effects", true);
                return;
            }
            if (friendTotalKilled >= numberOfLives)
            { // Player has lost.
                StartCoroutine("Ending_Effects", false);
                return;
            }

            // Show message.
            if (messageScript)
            {
                switch (relationship)
                {
                    case 0: // Friend.
                        messageScript.Show_Message("Lost " + count + " pts", 1.0f, enemyColor);
                        break;

                    case 1: // Enemy.
                        messageScript.Show_Message("Got " + count + " pts", 1.0f, friendColor);
                        break;
                }
            }
        }
    }
}
