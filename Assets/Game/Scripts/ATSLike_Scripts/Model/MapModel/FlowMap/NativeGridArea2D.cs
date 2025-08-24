using System;
using Unity.Collections;
using Unity.Mathematics;

/// <summary>
/// Represents a 2D grid area with associated properties and points stored in a native array.
/// 基本上可以理解为地图上的一个小区域 这地方是用来存储不能寻路的点的
/// </summary>
public struct NativeGridArea2D : IDisposable
{
    /// <summary>
    /// The cost associated with the grid area.
    /// </summary>
    public readonly byte cost;

    /// <summary>
    /// Indicates whether the grid area is buildable.
    /// </summary>
    public readonly bool isBuildable;

    /// <summary>
    /// A read-only native array containing the points that define the grid area.
    /// </summary>
    [ReadOnly]
    public readonly NativeArray<float2> points;

    /// <summary>
    /// Initializes a new instance of the <see cref="NativeGridArea2D"/> struct.
    /// </summary>
    /// <param name="gridArea">The grid area data used to initialize the structure.</param>
    /// <param name="allocator">The memory allocator for the native array.</param>
    public NativeGridArea2D(MapGridArea2D gridArea, Allocator allocator)
    {
        cost = (byte)gridArea.cost;
        isBuildable = gridArea.isBuildable;
        points = new NativeArray<float2>(gridArea.pointTransforms.Count, allocator);

        // Populate the native array with points from the grid area.
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = gridArea.GetPointAt(i);
        }
    }

    /// <summary>
    /// Disposes of the native array to release allocated memory.
    /// </summary>
    public void Dispose()
    {
        points.Dispose();
    }
}