// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1098
// ============================================================================
private sealed class EngineResources.<>c__DisplayClass18_0
{
    // ---- Fields ----
    public Sprite sprite; // 0x10
    public Func<UnitClass, bool> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F13B60 Offset: 0x1F13B60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F149CC Offset: 0x1F149CC
    internal bool <LoadUnitThumbnailSprites>b__0(UnitClass e)
    {
        if ((*(0x3B0AB23) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = this;
            x20 = e;
            goto L_1F149FC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AB23) = 1;
        L_1F149FC:
        if (e == 0) goto L_1F14A78;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(e + 0x40);
            goto L_1F14A1C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(e + 0x40);
        L_1F14A1C:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) goto L_1F14A68;
        if (MEM64(e + 0x40) == 0) {
            x0 = t1;
            goto L_1F14A78;
        }
        if (this.sprite == 0) {
            x0 = this.sprite;
            goto L_1F14A78;
        }
        t2 = UnityEngine.Object.get_name(this.sprite);
        return System.String.Equals(MEM64(MEM64(e + 0x40) + 0x48), t2, 3); // tail call
        L_1F14A68:
        return 0;
        L_1F14A78:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
