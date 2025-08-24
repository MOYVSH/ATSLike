using Unity.Mathematics;
using System.Runtime.CompilerServices;

// Unity 自带的 Bounds 太大了 为了减少计算量和内存占用自己写了一个2D的Bounds结构体
// 该方法非常简单，只是返回一个计算结果，内联后可以减少函数调用的开销。
// 在高性能场景（如游戏开发、频繁调用的数学计算）中，内联可以提升运行效率。
// Unity.Mathematics 相关结构体本身就鼓励使用内联以获得更好的性能。
public struct GridArea2DBounds
{
    public float2 center;
    public float2 extents; 
    
    public GridArea2DBounds(float2 center, float2 size)
    {
        this.center = center;
        extents = size;
    }
    
    public readonly float2 Min
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => center - extents;
    }
    public readonly float2 Max
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => center + extents;
    }

    public readonly float2 Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => extents * 2f;
    }
    
    /// <summary>
    /// Set the min and max of the bounds.
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetMinMax(float2 min, float2 max)
    {
        extents = (max - min) * 0.5f;
        center = min + extents;
    }

    /// <summary>
    /// Encapsulate the point into the bounds.
    /// </summary>
    /// <param name="point"> The location of the point </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Encapsulate(float2 point)
    {
        SetMinMax(math.min(Min, point), math.max(Max, point));
    }
}