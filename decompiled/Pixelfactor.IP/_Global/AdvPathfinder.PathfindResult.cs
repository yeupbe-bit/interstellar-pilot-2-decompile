// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1725
// ============================================================================
public struct AdvPathfinder.PathfindResult
{
    // ---- Fields ----
    public int TotalJumps; // 0x0
    public bool IsSuccess; // 0x4
    public float TotalDistance; // 0x8

    // ---- Methods ----

    // RVA: 0x2064FFC Offset: 0x2064FFC
    public static AdvPathfinder.PathfindResult get_Failure()
    {
        return -1;
    }

    // RVA: 0x2064D64 Offset: 0x2064D64
    public static AdvPathfinder.PathfindResult Success(int jumps, float distance)
    {
        return (jumps | 0x100000000);
    }
}
