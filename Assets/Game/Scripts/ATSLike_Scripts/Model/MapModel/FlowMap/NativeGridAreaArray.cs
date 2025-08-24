using System;
using Unity.Collections;
using System.Linq;

public struct NativeGridAreaArray : IDisposable
{
    public NativeArray<NativeGridArea2D> buffer;

    public NativeGridAreaArray(MapGridArea2D[] gridAreas, Allocator allocator)
    {
        buffer = new NativeArray<NativeGridArea2D>(gridAreas.Length, allocator);
        var sortedAreas = gridAreas.OrderByDescending(a => a.cost);
        var index = 0;
        foreach (var area in sortedAreas)
        {
            buffer[index++] = new NativeGridArea2D(area, allocator);
        }
    }

    public void Dispose()
    {
        foreach (var nativeGridArea2D in buffer)
        {
            nativeGridArea2D.Dispose();
        }

        buffer.Dispose();
    }
}