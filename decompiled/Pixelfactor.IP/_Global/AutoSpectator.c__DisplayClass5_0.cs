// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2161
// ============================================================================
private sealed class AutoSpectator.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public PriorityQueue<Unit, float> list; // 0x10
    public AutoSpectator <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x212A2A4 Offset: 0x212A2A4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x212A7EC Offset: 0x212A7EC
    internal void <FindSpecateTargetUnit>b__0(Unit unit)
    {
        if ((*(0x3B0BDF2) & 1) != 0) {
            x1 = unit;
            x19 = unit;
            x20 = this;
            goto L_212A81C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
        *(0x3B0BDF2) = 1;
        L_212A81C:
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_212A854;
        }
        Pixelfactor.IP.Engine.Core.AutoSpectator.GetSpectateScore(this.<>4__this, unit);
        if (this.list == 0) goto L_212A854;
        Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(this.list, unit, methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue())); // tail call
        return;
        L_212A854:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
