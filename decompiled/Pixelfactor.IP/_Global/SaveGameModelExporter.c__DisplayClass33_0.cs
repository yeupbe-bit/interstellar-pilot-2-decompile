// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1702
// ============================================================================
private sealed class SaveGameModelExporter.<>c__DisplayClass33_0
{
    // ---- Fields ----
    public Nullable<int> uniqueId; // 0x10

    // ---- Methods ----

    // RVA: 0x2060EEC Offset: 0x2060EEC
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2060EF4 Offset: 0x2060EF4
    internal bool <GetModelActiveJob>b__0(ModelMission e)
    {
        if ((*(0x3B0B65F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_2060F30;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B0B65F) = 1;
        L_2060F30:
        if (e == 0) goto L_2060F5C;
        return (((this.uniqueId & 0xff) != 0 ? 1 : 0) & (MEM32(e + 0x14) == MEM32(this + 0x14) ? 1 : 0));
        L_2060F5C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
