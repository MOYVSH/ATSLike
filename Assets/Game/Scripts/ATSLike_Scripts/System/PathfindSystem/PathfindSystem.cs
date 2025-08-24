using QFramework;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

public class PathfindSystem : AbstractSystem
{
    private MapGridSystem mapGridSystem;
    
    private bool _isInitialized;
    public bool IsInitialized => _isInitialized;
    
    protected override void OnInit()
    {
        
    }

    public void AfterSceneInit()
    {
        _isInitialized = false;
        mapGridSystem = this.GetSystem<MapGridSystem>();

        _isInitialized = true;
    }
    
    public void GenerateFlowField(float2 targetPosition)
    {
        if (!_isInitialized || !mapGridSystem.IsInitialized)
        {
            LogError("检查一下System注没注册");
            return;
        }

        if (!mapGridSystem.gridSurface.TryGetGrid(targetPosition, out var destinationGrid))
        {
            return;
        }

        if (destinationGrid.IsBlocked())
        {
            return;
        }

        UnityEngine.Profiling.Profiler.BeginSample("FlowFieldPathfindingSystem.GenerateFlowField");

        using var gridQueue = new NativeQueue<GridCell>(Allocator.TempJob);
        var integrationCalculationJob = new IntegrationCalculationJob
        {
            gridQueue = gridQueue,
            sourceGrids = mapGridSystem.gridSurface.buffer,
            destinationGrid = destinationGrid,
            xCount = mapGridSystem.gridSurface.dimensions.x,
            yCount = mapGridSystem.gridSurface.dimensions.y,
        };

        var flowFieldCalculationJob = new FlowFieldCalculationJob
        {
            sourceGrids = mapGridSystem.gridSurface.buffer,
            xCount = mapGridSystem.gridSurface.dimensions.x,
            yCount = mapGridSystem.gridSurface.dimensions.y,
        };

        var integrationJobhandle = integrationCalculationJob.Schedule();
        var flowFieldJobHandle = flowFieldCalculationJob.ScheduleBatch(mapGridSystem.gridSurface.buffer.Length, 64, integrationJobhandle);

        flowFieldJobHandle.Complete();

        UnityEngine.Profiling.Profiler.EndSample();
    }
}