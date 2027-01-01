// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1099
// ============================================================================
private sealed class EngineResources.<>c__DisplayClass19_0
{
    // ---- Fields ----
    public Sprite sprite; // 0x10
    public Func<ComponentBayType, bool> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F13B68 Offset: 0x1F13B68
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F14A7C Offset: 0x1F14A7C
    internal bool <LoadComponentTypeSprites>b__0(ComponentBayType e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F14AC8;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(e) + 0x178))(e, MEM64(MEM64(e) + 0x180), x2, x3, x4, x5, x6, x7);
        if (this.sprite == 0) {
            x0 = t1;
            goto L_1F14AC8;
        }
        t2 = UnityEngine.Object.get_name(this.sprite);
        return System.String.op_Equality(t1, t2); // tail call
        L_1F14AC8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
