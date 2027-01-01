// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1119
// ============================================================================
public struct PathFinder.PathfindResult
{
    // ---- Fields ----
    public int TotalJumps; // 0x0
    public bool IsSuccess; // 0x4
    public float TotalDistance; // 0x8

    // ---- Methods ----

    // RVA: 0x1F20128 Offset: 0x1F20128
    public static PathFinder.PathfindResult get_Failure()
    {
        return -1;
    }

    // RVA: 0x1F20134 Offset: 0x1F20134
    public static PathFinder.PathfindResult Success(int jumps, float distance)
    {
        return (jumps | 0x100000000);
    }
}
