using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChobiAssets.KTP;
using UnityEngine.AI;
public class AI_Core : AI_Control_CS
{
    [SerializeField] Transform buttCast;
    [SerializeField] Transform frontCast;
    [SerializeField] Transform turretBase;
    public bool noShot;
    public enum MovementType
    {
        patrol = 0,
        patrolShuffle = 1,
        capture = 2
    }
    public MovementType movementType;
    int waypointDirection = -1;
    private void Awake()
    {

    }
    protected override void Start()
    {
        base.Start();
        if (movementType == MovementType.patrol)
            nextWayPoint = 2;
    }
    protected override void Update_Next_WayPoint()
    {
        Debug.Log(nextWayPoint);
        switch (movementType)
        {
            case MovementType.patrol:
                nextWayPoint += waypointDirection;
                if (nextWayPoint >= wayPoints.Length - 1 || nextWayPoint <= 0)
                    waypointDirection *= -1;
                break;
            case MovementType.patrolShuffle:
                nextWayPoint = Random.Range(0, wayPoints.Length);
                break;
            case MovementType.capture:
                if (nextWayPoint < wayPoints.Length - 1)
                    nextWayPoint++;
                else if (idScript.flag && idScript.flag.captured == idScript.relationship)
                {
                    Vector3 spot = wayPoints[nextWayPoint].position + new Vector3(Random.Range(0, 100), 0, Random.Range(0, 100));
                    currentWaypoint = spot;
                    navAgent.SetDestination(currentWaypoint);
                    return;
                }
                break;
        }
        currentWaypoint = wayPoints[nextWayPoint].position;
        navAgent.SetDestination(currentWaypoint);
        //navAgent.SetDestination(wayPoints[nextWayPoint].position);
    }
    protected override void Update()
    {
        // Control the NavMeshAgent.
        var navAgentDistance = Vector3.Distance(navAgentTransform.position, thisTransform.position);
        if (navAgentDistance > agentDistance + agentAdditionalDistance)
        { // The NavMeshAgent is too far.
          // Reset the position.
            navAgent.nextPosition = thisTransform.position;
        }
        else
        {
            // Control the speed to keep the distance from the tank.
            float tempRate = Mathf.Pow(wheelControlScript.currentVelocityMag / wheelControlScript.maxSpeed, 2.0f);
            tempRate = Mathf.Clamp(tempRate, 0.0f, 1.0f);
            navAgent.speed = Mathf.Lerp(64.0f, 0.0f, navAgentDistance / (agentDistance + (agentAdditionalDistance * tempRate)));
        }

        // Search the target.
        if (targetTransform)
        {
            Search_Target();
        }
        RaycastHit raycastHit;
        // Action
        switch (actionType)
        {
            case 0: //no target
                WayPoint_Mode();
                break;
            case 1: //verify target
                if (targetTransform)
                {
                    if (!Cast(buttCast.position, targetTransform))
                    {
                        speedOrder = -1f;
                        actionType = 2;
                        //reverse till butt hidden
                    }
                    else if (!Cast(frontCast.position, targetTransform))
                    {
                        speedOrder = 1f;
                        actionType = 3;
                    }
                    else
                    {
                        speedOrder = 0;
                        actionType = 4;
                    }
                    //check back
                    //check forward
                    //engage
                }
                break;
            case 2: //reverse aim
                Debug.Log("back hidden");
                if (Physics.SphereCast(turretBase.position, .1f, (targetTransform.position - turretBase.position).normalized, out raycastHit, Vector3.Distance(turretBase.position, targetTransform.position), Layer_Settings_CS.Layer_Mask))
                {
                    if (raycastHit.transform.root != targetTransform.parent)
                    {
                        speedOrder = 0;
                        actionType = 4;
                    }
                    //hits something thats not the enemy
                }
                break;
            case 3: //forward aim;
                if (Physics.SphereCast(turretBase.position, .1f, (targetTransform.position - turretBase.position).normalized, out raycastHit, Vector3.Distance(turretBase.position, targetTransform.position), Layer_Settings_CS.Layer_Mask))
                {
                    if (raycastHit.transform.root != targetTransform.parent)
                    {
                        //hits something thats not the enemy
                        speedOrder = 0;
                        actionType = 4;
                    }
                }
                break;
            case 4:
                if (targetTransform)
                {
                    if (detectFlag == true && !noShot)
                    {
                        float sign = Mathf.Sign(Calculate_2D_Angle(targetTransform.position));
                        float angle = Mathf.Abs(Calculate_2D_Angle(targetTransform.position));
                        if (angle > 15)
                        { // Pivot turn.
                            turnOrder = 0.2f * sign;
                            speedOrder = 0.0f;
                        }
                        else
                        {
                            speedOrder = 0;
                            turnOrder = 0;
                            stop = true;
                        }
                        return;
                    }
                }
                else
                {
                    Lost_Target();
                }
                break;
        }
        if (actionType != 0)
        {
            if (targetTransform)
            {
                // Check the gun can aim the target or not.
                if (detectFlag == true)
                { // The target is detected.
                    castRayCount += Time.fixedDeltaTime;
                    if (castRayCount > 0.5f)
                    {
                        castRayCount = 0.0f;
                        fireSpawnScript.canAim = Set_Can_Aim();
                        if (noShot)
                        { //something blocking
                            Chase_Mode();
                            Auto_Drive();
                        }
                    }


                }// chase targeted
                else
                {
                    Chase_Mode();
                    Auto_Drive();
                }
            }
        }
        else
        {
            Auto_Drive();
        }

        // Auto brake function.
        if ((handScript && handScript.isWorking) || ceaseFire)
        { // An obstacle is detected in fornt of the tank, or cease fire now.
            drivingTargetDistance = 0.0f; // The tank will stop, and will be allowed only to turn.
        }

        // Calculate the "speedOrder" and "turnOrder" for driving.
        //speedOrder = 10;
        //turnOrder = 10;

    }
    bool Cast(Vector3 start, Transform target)
    {
        RaycastHit raycastHit;
        if (Physics.Linecast(start, target.position, out raycastHit, Layer_Settings_CS.Layer_Mask))
        {
            if (raycastHit.transform.root == target.parent)
            { // The ray hits the target.
                return true;
            }
            else
            { // The ray hits other object.
                return false;
            }
        }
        return false;
    }
    // Start is called before the first frame update
    //void Awake()
    //{
    //    thisTransform = transform;
    //    var agentObject = Instantiate(navMeshAgentPrefab, thisTransform.position, thisTransform.rotation, thisTransform.parent.parent) as GameObject;
    //    navAgent = agentObject.GetComponent<NavMeshAgent>();
    //    navAgentTransform = agentObject.transform;
    //    navAgent.acceleration = 120.0f;
    //    SetWayPoint();
    //    StartCoroutine(Move());
    //}
    //public void SetWayPoint()
    //{
    //    switch (movementType)
    //    {
    //        case MovementType.patrol:
    //            currentwayPoint = waypoints[movementCount].transform;
    //            movementCount+= movementDirection;
    //            if (movementCount >= waypoints.Length-1 || movementCount <= 0)
    //                movementDirection *= -1;
    //            break;
    //        case MovementType.patrolShuffle:
    //            currentwayPoint = waypoints[Random.Range(0, waypoints.Length)].transform;
    //            break;
    //        default:
    //            break;
    //    }
    //}
    //private IEnumerator Move()
    //{
    //    SetWayPoint();
    //    navAgent.SetDestination(currentwayPoint.position);
    //    while (Vector3.Distance(thisTransform.position,currentwayPoint.position) > waypointRadius)
    //    {
    //        lookAtPosition = currentwayPoint.position + (currentwayPoint.forward * 100.0f);
    //        drivingTargetAngle = Calculate_2D_Angle(lookAtPosition);
    //        drivingTargetDistance = Vector3.Distance(thisTransform.position, navAgent.path.corners[0]);
    //        drivingNextCornerAngle = 180.0f;
    //        Auto_Drive();
    //        yield return null;
    //    }
    //    yield return new WaitForSeconds(3);
    //}
    public void Reverse()
    {
        speedOrder = -5.0f;
    }
}
