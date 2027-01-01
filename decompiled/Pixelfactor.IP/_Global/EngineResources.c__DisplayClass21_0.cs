// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1101
// ============================================================================
private sealed class EngineResources.<>c__DisplayClass21_0
{
    // ---- Fields ----
    public Sprite sprite; // 0x10

    // ---- Methods ----

    // RVA: 0x1F13B78 Offset: 0x1F13B78
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F14B1C Offset: 0x1F14B1C
    internal bool <LoadCargoSprites>b__0(CargoClass e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1F14B94;
        }
        if (this.sprite == 0) {
            x0 = this.sprite;
            goto L_1F14B94;
        }
        t1 = UnityEngine.Object.get_name(this.sprite);
        t2 = System.String.op_Equality(MEM64(e + 0x30), t1);
        if ((t2 & 1) == 0) {
            x19 = e;
            x20 = this;
            goto L_1F14B68;
        }
        return 1;
        L_1F14B68:
        if (this.sprite == 0) {
            x0 = this.sprite;
            goto L_1F14B94;
        }
        t3 = UnityEngine.Object.get_name(this.sprite);
        return System.String.op_Equality(MEM64(e + 0x68), t3); // tail call
        L_1F14B94:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
