using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

/// <summary>
/// 批量计算每个点到目标点的最短代价
/// </summary>
[BurstCompile]
internal struct IntegrationCalculationJob : IJob
{
    public static readonly int2x4 neighborsDirections = new(
        new int2(1, 0),
        new int2(0, 1),
        new int2(-1, 0),
        new int2(0, -1)
    );
    
    // 结果格子数据
    public NativeQueue<GridCell> gridQueue;
    // 复制出来的一份原始格子数据
    public NativeArray<GridCell> sourceGrids;

    public int xCount;
    public int yCount;

    // 目标格子
    public GridCell destinationGrid;
    
    public void Execute()
    {
        for (var i = 0; i < sourceGrids.Length; i++)
        {
            var grid = sourceGrids[i];
            grid.Reset();
            sourceGrids[i] = grid;
        }
        
        // 设置目标格子并重置数据 
        var destinationIndex = destinationGrid.GetGridIndex(xCount);
        destinationGrid.currentCost = 0;
        destinationGrid.flowFieldCost = 0;
        sourceGrids[destinationIndex] = destinationGrid;
        
        gridQueue.Clear();
        gridQueue.Enqueue(destinationGrid);
        
        while (gridQueue.Count > 0)
        {
            var currentGrid = gridQueue.Dequeue();

            if (currentGrid.IsBlocked())
            {
                continue;
            }

            for (var i = 0; i < 4; i++)
            {
                var neighborIndex2D = currentGrid.index + neighborsDirections[i];
                if (neighborIndex2D.x >= 0 && neighborIndex2D.x < xCount &&
                    neighborIndex2D.y >= 0 && neighborIndex2D.y < yCount)
                {
                    var neighborIndex = MapGridUtility.GetGridIndex(neighborIndex2D.x, neighborIndex2D.y, xCount);
                    var neighbor = sourceGrids[neighborIndex];
                    if (neighbor.IsBlocked())
                    {
                        continue;
                    }

                    var newCost = (ushort)(currentGrid.flowFieldCost + neighbor.currentCost);
                    if (newCost < neighbor.flowFieldCost)
                    {
                        neighbor.flowFieldCost = newCost;
                        sourceGrids[neighborIndex] = neighbor;
                        gridQueue.Enqueue(neighbor);
                    }
                }
            }
        }
    }
}

/// <summary>
/// 批量计算指向代价最低邻居的流向
/// </summary>
[BurstCompile]
internal struct FlowFieldCalculationJob : IJobParallelForBatch
    {
        private readonly static int4x4 neighborsDirections = new(
            new int4(1, 0, 1, 1),
            new int4(0, 1, -1, 1),
            new int4(-1, 0, -1, -1),
            new int4(0, -1, 1, -1)
        );

        [NativeDisableContainerSafetyRestriction]
        public NativeArray<GridCell> sourceGrids;

        public int xCount;
        public int yCount;

        public void Execute(int startIndex, int count)
        {
            for (var i = startIndex; i < startIndex + count; i++)
            {
                var grid = sourceGrids[i];
                if (grid.IsBlocked())
                {
                    continue;
                }

                var minCost = grid.flowFieldCost;
                var direction = float2.zero;
                for (var j = 0; j < 8; j++)
                {
                    var neighborIndex2D = GetNeighborIndex2D(grid.index, j);
                    if (neighborIndex2D.x >= 0 && neighborIndex2D.x < xCount &&
                        neighborIndex2D.y >= 0 && neighborIndex2D.y < yCount)
                    {
                        var neighborIndex = MapGridUtility.GetGridIndex(neighborIndex2D.x, neighborIndex2D.y, xCount);
                        var neighbor = sourceGrids[neighborIndex];
                        if (neighbor.IsBlocked())
                        {
                            continue;
                        }

                        if (neighbor.flowFieldCost < minCost)
                        {
                            minCost = neighbor.flowFieldCost;
                            direction = math.normalizesafe(neighbor.positionWS - grid.positionWS);
                        }
                    }
                }

                grid.flowDirection = direction;
                sourceGrids[i] = grid;
            }
        }

        private readonly int2 GetNeighborIndex2D(int2 currentIndex2D, int index)
        {
            var dobleIndex2D = neighborsDirections[index / 2];
            var index2D = int2.zero;
            if (index % 2 == 0)
            {
                index2D.x = dobleIndex2D.x;
                index2D.y = dobleIndex2D.y;
            }
            else
            {
                index2D.x = dobleIndex2D.z;
                index2D.y = dobleIndex2D.w;
            }
            return currentIndex2D + index2D;
        }
    }