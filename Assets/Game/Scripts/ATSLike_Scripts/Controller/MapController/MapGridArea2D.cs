using System.Collections.Generic;
using UnityEngine;

public class MapGridArea2D : MonoBehaviour
{
    [Range(1, 255)]
    public int cost = 1;
    public bool isBuildable;
    public List<Transform> pointTransforms = new();

    public Vector2 this[int index] => GetPointAt(index);

    public Vector2 GetPointAt(int index)
    {
        var position = pointTransforms[index].position;
        return new Vector2(position.x, position.z);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isBuildable ? Color.blue : MapGridUtility.GetDebugColor((byte)cost);

        for (var i = 0; i < pointTransforms.Count; i++)
        {
            var pointTransform = pointTransforms[i];
            if (pointTransform == null)
            {
                continue;
            }

            var point = pointTransform.position;
            Gizmos.DrawSphere(point, 0.1f);
            if (i + 1 < pointTransforms.Count)
            {
                var nextPoint = pointTransforms[i + 1].position;
                Gizmos.DrawLine(point, nextPoint);
            }
            else
            {
                var nextPoint = pointTransforms[0].position;
                Gizmos.DrawLine(point, nextPoint);
            }
        }
    }
}