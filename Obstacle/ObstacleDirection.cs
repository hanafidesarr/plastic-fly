using UnityEngine;
using System.Collections.Generic;

public class ObstacleDirection : MonoBehaviour
{
    [Header("Allowed Directions")]

    public bool leftToRight = true;
    public bool rightToLeft = true;
    public bool bottomToTop = false;
    public bool topToBottom = false;
    public bool frontToBack = false;
    public bool backToFront = false;

    public Vector3 GetRandomDirection()
    {
        List<Vector3> dirs = new List<Vector3>();

        if (leftToRight) dirs.Add(Vector3.right);
        if (rightToLeft) dirs.Add(Vector3.left);
        if (bottomToTop) dirs.Add(Vector3.up);
        if (topToBottom) dirs.Add(Vector3.down);
        if (frontToBack) dirs.Add(Vector3.forward);
        if (backToFront) dirs.Add(Vector3.back);

        if (dirs.Count == 0)
        {
            Debug.LogWarning("No direction selected!");
            return Vector3.right;
        }

        return dirs[Random.Range(0, dirs.Count)];
    }
}