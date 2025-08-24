using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

public struct NativeGridSurface : IDisposable
{
    /// <summary>
    /// 所有的Grid数据
    /// </summary>
    public NativeArray<GridCell> buffer;
    /// <summary>
    /// Grid的边界信息
    /// </summary>
    public GridArea2DBounds bounds;
    /// <summary>
    /// Grid的尺寸 就是每行每列有多少个格子
    /// </summary>
    public int2 dimensions; 
    public float gridSize;
    public byte defaultCost;

    public NativeGridSurface(MapController mapController, Allocator allocator)
    {
        var surfaceBounds = new GridArea2DBounds(
            new float2(mapController.transform.position.x, mapController.transform.position.z),
            new float2(mapController.mainBound.extents.x, mapController.mainBound.extents.z));
        
        var gridDimensions = new int2((int)(surfaceBounds.Size.x / mapController.gridSize),
            (int)(surfaceBounds.Size.y / mapController.gridSize));
        
        buffer = new NativeArray<GridCell>(gridDimensions.x * gridDimensions.y, allocator);
        bounds = surfaceBounds;
        dimensions = gridDimensions;
        gridSize = mapController.gridSize;
        defaultCost = (byte)mapController.defaultCost;
    }

    public NativeGridSurface(GridArea2DBounds areaBounds, float size, byte cost, Allocator allocator)
    {
        var gridDimensions = new int2((int)(areaBounds.Size.x / size), (int)(areaBounds.Size.y / size));
        buffer = new NativeArray<GridCell>(gridDimensions.x * gridDimensions.y, allocator);
        bounds = areaBounds;
        dimensions = gridDimensions;
        gridSize = size;
        defaultCost = cost;
    }
    
    public bool TryGetGrid(float2 targetPosition, out GridCell output)
    {
        var index = new int2((int)((targetPosition.x - bounds.Min.x) / gridSize),
            (int)((targetPosition.y - bounds.Min.y) / gridSize));
        var targetIndex = MapGridUtility.GetGridIndex(index.x, index.y, dimensions.x);

        if (targetIndex < 0 || targetIndex >= buffer.Length)
        {
            output = default;
            return false;
        }

        output = buffer[targetIndex];
        return true;
    }
    
    public IEnumerable<GridCell> GetGrids(float2 positionWS, int2 size)
    {
        var min = positionWS - new float2(size.x * gridSize, size.y * gridSize);
        var max = positionWS;
        var minIndex = new int2((int)((min.x - bounds.Min.x) / gridSize), (int)((min.y - bounds.Min.y) / gridSize));
        var maxIndex = new int2((int)((max.x - bounds.Min.x) / gridSize), (int)((max.y - bounds.Min.y) / gridSize));

        for (int y = minIndex.y; y < maxIndex.y; y++)
        {
            for (int x = minIndex.x; x < maxIndex.x; x++)
            {
                var index = y * (int)(bounds.Size.x / gridSize) + x;
                yield return buffer[index];
            }
        }
    }
    
    public bool IsGridBuildable(float2 positionWS, int2 size)
    {
        foreach (var grid in GetGrids(positionWS, size))
        {
            if (grid.IsBlocked() || !grid.isBuildable)
            {
                return false;
            }
        }
        return true;
    }
    
    public bool TrySetGridsCost(float2 positionWS, int2 size, byte newCost)
    {
        if (!IsGridBuildable(positionWS, size))
        {
            return false;
        }

        foreach (var grid in GetGrids(positionWS, size))
        {
            var index = grid.index.y * (int)(bounds.Size.x / gridSize) + grid.index.x;
            var newGrid = grid;
            newGrid.currentCost = newCost;
            buffer[index] = newGrid;
        }

        return true;
    }
    
    public void ResetGridsCost(float2 positionWS, int2 size)
    {
        foreach (var grid in GetGrids(positionWS, size))
        {
            var index = grid.index.y * (int)(bounds.Size.x / gridSize) + grid.index.x;
            var newGrid = grid;
            newGrid.currentCost = newGrid.initialCost;
            buffer[index] = newGrid;
        }
    }
    
    public void Dispose()
    {
        buffer.Dispose();
    }
}