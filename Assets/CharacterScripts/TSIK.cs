using System;
using UnityEngine;

public class IKSolver
{
    private float firstSegment, secondSegment;
    private bool inverted;

    public IKSolver(float a, float b, bool inv)
    {
        firstSegment = a;
        secondSegment = b;
        inverted = inv;
    }
    public void SetInvert(bool invert)
    {
        inverted = invert;
    }
    public void Solve(Vector2 origin, Vector2 target, Transform bone0, Transform bone1, float offsetRot)
    {
        float dist = Vector2.Distance(origin, target);
        float totalLength = firstSegment + secondSegment;

        dist = Mathf.Min(dist, totalLength);

        float theta0 = Mathf.Acos(
            (firstSegment * firstSegment + secondSegment * secondSegment - dist * dist) /
            (2 * firstSegment * secondSegment)
        );

        theta0 = Mathf.Acos(
            (dist*dist + firstSegment * firstSegment - secondSegment * secondSegment) /
            (2 * dist * firstSegment)
        ) * (inverted ? -1 : 1);

        //Debug.Log(theta0);

        float theta1 = Mathf.Asin(
            (secondSegment * Mathf.Sin(theta0)) / dist
        );

        theta1 = Mathf.Asin(
            (dist * Mathf.Sin(theta0)) / secondSegment
        ) * (inverted ? -1 : 1);

        Vector2 dirToTarget = (target - origin).normalized;

        float baseAngle = Mathf.Atan2(dirToTarget.y, dirToTarget.x);

        float shoulderAngle = baseAngle + theta0;// * (inverted?-1:1);
        float elbowAngle = Mathf.PI - theta1;

        bone0.position = origin;
        bone0.rotation = Quaternion.Euler(0, 0, shoulderAngle * Mathf.Rad2Deg + offsetRot);

        Vector2 jointPos = origin + (Vector2)(-bone0.up * firstSegment);

        bone1.position = jointPos;
        dirToTarget = (target - jointPos).normalized;
        bone1.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dirToTarget.y, dirToTarget.x) * Mathf.Rad2Deg + offsetRot);
    }
}
