// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1100
// ============================================================================
private sealed class EngineResources.<>c__DisplayClass20_0
{
    // ---- Fields ----
    public Sprite sprite; // 0x10
    public Func<ComponentClass, bool> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F13B70 Offset: 0x1F13B70
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F14ACC Offset: 0x1F14ACC
    internal bool <LoadComponentClassSprites>b__0(ComponentClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F14B18;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(e) + 0x1A8))(e, MEM64(MEM64(e) + 0x1B0), x2, x3, x4, x5, x6, x7);
        if (this.sprite == 0) {
            x0 = t1;
            goto L_1F14B18;
        }
        t2 = UnityEngine.Object.get_name(this.sprite);
        return System.String.op_Equality(t1, t2); // tail call
        L_1F14B18:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
