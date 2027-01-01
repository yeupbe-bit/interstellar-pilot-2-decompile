// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1980
// ============================================================================
private struct FactionIntelProcessor.QueueItem
{
    // ---- Fields ----
    public Unit Detected; // 0x0
    public Unit Scanner; // 0x8
    public float Distance; // 0x10

    // ---- Methods ----

    // RVA: 0x20F9C70 Offset: 0x20F9C70
    public void .ctor(Unit detected, Unit scanner, float distance)
    {
        this.Distance = 0;
        this.Scanner = 0;
        this.Detected = detected;
        IL2CPP_WRITE_BARRIER(this, detected);
        MEM64((this + 0x8)) = scanner;
        IL2CPP_WRITE_BARRIER((this + 0x8), scanner);
        this.Distance = f0;
        return;
    }
}
