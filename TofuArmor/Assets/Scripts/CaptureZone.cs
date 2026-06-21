using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChobiAssets.KTP;
using Unity.Collections;
public class CaptureZone : MonoBehaviour
{
    /// -1 = neutral
    /// 0 = friendly
    /// 1 = enemy
    /// 2 = contested
    public int captured = -1;
    /// -100 = friendly captured
    /// 100 = enemy captured
    public float capturingValue = 0;
    [SerializeField] private int capturingTeam;
    [SerializeField] private float captureRate =0.1f;
    [SerializeField] private SkinnedMeshRenderer flag;

    public float testNum;
    private MeshRenderer flagpoleBase;
    public List<ID_Control_CS> tanks;

    [SerializeField] private Material neutralFlag, friendlyFlag, enemyFlag;
    [SerializeField] private Vector3 maxHeight, minHeight;

    
    private void Awake()
    {
        flagpoleBase = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        capturingTeam = -1;
        foreach (ID_Control_CS tank in tanks)
        {
            if (tank.tag == "Finish") {
                tanks.Remove(tank);
                return;
            } else
            {
                if (capturingTeam == -1)
                {
                    capturingTeam = tank.relationship;
                }
                else if (capturingTeam != tank.relationship)
                {
                    capturingTeam = -2;
                    break;
                }
            }
        }
        if (capturingTeam == 0)
        {
            if (capturingValue > -100)
                capturingValue -= captureRate;
        } else if (capturingTeam == 1)
        {
            if (capturingValue < 100)
                capturingValue += captureRate;
        } else
        {
            if (capturingValue > 0 && capturingValue < 100)
                capturingValue -= captureRate;
            if (capturingValue < 0 && capturingValue > -100)
                capturingValue += captureRate;
        }
        if (capturingValue <= -100)
        {
            captured = 0;
        } else if (capturingValue >= 100)
        {
            captured = 1;
        } else
        {
            captured = -1;
        }
        UpdateFlag();
        UpdateScore();

    }
    private void OnTriggerEnter(Collider other)
    { 
        if (other.tag == "Tank")
        {
            ID_Control_CS tank = other.GetComponentInParent<ID_Control_CS>();
            tanks.Add(tank);
            tank.flag = this;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Tank")
        {
            ID_Control_CS tank = other.GetComponentInParent<ID_Control_CS>();
            tanks.Remove(tank);
            tank.flag = null;
        }
    }
    private void UpdateFlag()
    {
        if (capturingValue <  0)
        {
            flag.material = friendlyFlag;
            flagpoleBase.material = friendlyFlag;
            flag.transform.localPosition = Vector3.Lerp(minHeight, maxHeight, capturingValue / -100);
        } else if (capturingValue > 1)
        {
            flag.material = enemyFlag;
            flagpoleBase.material = enemyFlag;
            flag.transform.localPosition = Vector3.Lerp(minHeight, maxHeight, capturingValue / 100);
        } else
        {
            flag.material = neutralFlag;
            flagpoleBase.material = neutralFlag;
            flag.transform.localPosition = minHeight;
        }
    }
    private void UpdateScore()
    {
        if (captured == 0)
        {
            CaptureScore_Manager.instance.enemyTotalKilled++;
        }
        else if (captured == 1)
        {
            CaptureScore_Manager.instance.friendTotalKilled++;
        }
    }
}
