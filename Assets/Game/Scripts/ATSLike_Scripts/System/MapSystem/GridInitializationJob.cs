using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Initialize the grid system with the grid areas.
/// This job batched on each grid.
/// </summary>
[BurstCompile]
internal struct GridInitializationJob : IJobParallelForBatch
{
    [NativeDisableContainerSafetyRestriction]
    [WriteOnly]
    public NativeArray<GridCell> grids;

    public GridArea2DBounds gridVolume;
    [NativeDisableContainerSafetyRestriction]
    [ReadOnly]
    public NativeArray<NativeGridArea2D> gridAreas; // 这个就是NativeGridAreaArray.buffer 地面上的每个区域

    public float gridSize;
    public int xCount;
    public int yCount;
    public float2 startingPoint;
    public byte defaultCost;

    public void Execute(int startIndex, int count)
    {
        var halfGridSize = gridSize / 2;

        for (int i = startIndex; i < startIndex + count; i++)
        {
            var x = i % xCount;
            var y = i / xCount;
            var gridCoordinate = new int2(x, y);
            var position = startingPoint + new float2((x + 0.5f) * gridSize, (y + 0.5f) * gridSize);

            if (i >= grids.Length)
            {
                return;
            }

            var grid = default(GridCell);
            var isInsideGridArea = false;

            var corners = new NativeArray<float2>(4, Allocator.Temp);
            corners[0] = position + new float2(-halfGridSize, -halfGridSize);
            corners[1] = position + new float2(halfGridSize, -halfGridSize);
            corners[2] = position + new float2(halfGridSize, halfGridSize);
            corners[3] = position + new float2(-halfGridSize, halfGridSize);

            foreach (NativeGridArea2D area in gridAreas)
            {
                GridArea2DBounds areaBounds = area.CalculateBounds();

                foreach (var corner in corners)
                {
                    // Check if current grid is inside the area Bounds
                    if (areaBounds.Max.x > corner.x && areaBounds.Min.x < corner.x &&
                        areaBounds.Max.y > corner.y && areaBounds.Min.y < corner.y)
                    {
                        var intersectionCount = 0;
                        for (var a = 0; a < area.points.Length; a++)
                        {
                            var pointA = area.points[a];
                            var pointB = area.points[(a + 1) % area.points.Length];
                            if (RayIntersectsSegment(corner, pointA, pointB))
                            {
                                intersectionCount++;
                            }
                        }

                        // Check if the position is inside the area
                        if (intersectionCount % 2 == 1)
                        {
                            isInsideGridArea = true;
                            grid = new GridCell(gridCoordinate, position, area.cost, area.isBuildable);
                            break;
                        }
                    }
                }

                if (isInsideGridArea)
                {
                    break;
                }
            }

            corners.Dispose();

            if (!isInsideGridArea)
            {
                grid = new GridCell(gridCoordinate, position, defaultCost);
            }

            grids[i] = grid;
        }
    }

    private static bool RayIntersectsSegment(float2 point, float2 a, float2 b)
    {
        // Ensure a.y <= b.y
        if (a.y > b.y)
        {
            (b, a) = (a, b);
        }

        // Ensure point.y != a.y
        if (Mathf.Approximately(point.y, a.y) || Mathf.Approximately(point.y, b.y))
        {
            point.y += 0.0001f;
        }

        // Check if point is outside of the segment
        if (point.y > b.y || point.y < a.y || point.x > math.max(a.x, b.x))
        {
            return false;
        }

        // Check if point is to the left of the segment
        if (point.x < math.min(a.x, b.x))
        {
            return true;
        }

        // Calculate the slope of the segment and the slope of the point to the start of the segment
        float red = (point.y - a.y) / (point.x - a.x);
        float blue = (b.y - a.y) / (b.x - a.x);

        // True if the slope of the point is greater than the slope of the segment
        return red >= blue;
    }

}