// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1558
// ============================================================================
private sealed class AbandonedCargoSeeder.<>c__DisplayClass7_0
{
    // ---- Fields ----
    public Func<CargoClass, bool> predicate; // 0x10

    // ---- Methods ----

    // RVA: 0x2012078 Offset: 0x2012078
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2012824 Offset: 0x2012824
    internal bool <GetSpawnableCargoClasses>b__2(CargoClass e)
    {
        if (this.predicate == 0) goto L_201283C;
        goto MEM64(this.predicate + 0x18); // indirect jump / switch
        L_201283C:
        return 1;
    }
}
