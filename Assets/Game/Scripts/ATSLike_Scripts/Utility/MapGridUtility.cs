using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using System.Runtime.CompilerServices;

public static class MapGridUtility
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color GetDebugColor(byte cost)
    {
        return Color.Lerp(Color.green, Color.red, (float)cost / byte.MaxValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetGridIndex(int x, int y, int xDimension)
    {
        return y * xDimension + x;
    }
}

public static class GridExtensions
{
    #region GrigCell
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsBlocked(this GridCell grid)
    {
        return grid.currentCost == byte.MaxValue;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPointInside(this GridCell grid, float2 point)
    {
        return grid.positionWS.x < point.x && grid.positionWS.x + 1.0f > point.x &&
               grid.positionWS.y < point.y && grid.positionWS.y + 1.0f > point.y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetGridIndex(this GridCell grid, int xDimension)
    {
        return grid.index.y * xDimension + grid.index.x;
    }

    public static Color GetDebugColor(this GridCell grid)
    {
        if (grid.IsBlocked())
        {
            return Color.red;
        }

        if (grid.isBuildable)
        {
            return Color.blue;
        }
        else
        {
            return Color.Lerp(Color.green, Color.red, (float)grid.currentCost / byte.MaxValue);
        }
    }
    #endregion // GrigCell
    
    #region GridArea2D
    public static GridArea2DBounds CalculateBounds(this MapGridArea2D gridArea)
    {
        var bounds = new GridArea2DBounds(gridArea.GetPointAt(0), float2.zero);
        for (var i = 0; i < gridArea.pointTransforms.Count; i++)
        {
            bounds.Encapsulate(gridArea[i]);
        }

        return bounds;
    }

    public static GridArea2DBounds CalculateBounds(this NativeGridArea2D nativeGridArea)
    {
        var bounds = new GridArea2DBounds(nativeGridArea.points[0], float2.zero);
        for (var i = 0; i < nativeGridArea.points.Length; i++)
        {
            bounds.Encapsulate(nativeGridArea.points[i]);
        }

        return bounds;
    }

    public static Mesh GenerateGridAreaMesh(this MapGridArea2D gridArea)
    {
        var mesh = new Mesh();
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var pointTransforms = gridArea.pointTransforms;

        for (var i = 0; i < pointTransforms.Count; i++)
        {
            var point = pointTransforms[i].position;
            vertices.Add(point);
            if (i + 1 < pointTransforms.Count)
            {
                var nextPoint = pointTransforms[i + 1].position;
                vertices.Add(nextPoint);
                vertices.Add(new Vector3(point.x, 0.0f, point.z));
                vertices.Add(new Vector3(nextPoint.x, 0.0f, nextPoint.z));
                triangles.Add(vertices.Count - 4);
                triangles.Add(vertices.Count - 3);
                triangles.Add(vertices.Count - 2);
                triangles.Add(vertices.Count - 3);
                triangles.Add(vertices.Count - 1);
                triangles.Add(vertices.Count - 2);
            }
            else
            {
                var nextPoint = pointTransforms[0].position;
                vertices.Add(nextPoint);
                vertices.Add(new Vector3(point.x, 0.0f, point.z));
                vertices.Add(new Vector3(nextPoint.x, 0.0f, nextPoint.z));
                triangles.Add(vertices.Count - 4);
                triangles.Add(vertices.Count - 3);
                triangles.Add(vertices.Count - 2);
                triangles.Add(vertices.Count - 3);
                triangles.Add(vertices.Count - 1);
                triangles.Add(vertices.Count - 2);
            }
        }
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
    #endregion // GridArea2D

    #region GridArea2DBounds
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool isPointInside(this GridArea2DBounds bounds, float2 point)
    {
        return bounds.Max.x > point.x && bounds.Min.x < point.x &&
               bounds.Max.y > point.y && bounds.Min.y < point.y;
    }
    #endregion // GridArea2DBounds
}