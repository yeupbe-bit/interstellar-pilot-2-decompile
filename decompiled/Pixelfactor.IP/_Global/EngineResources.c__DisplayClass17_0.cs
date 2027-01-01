// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1097
// ============================================================================
private sealed class EngineResources.<>c__DisplayClass17_0
{
    // ---- Fields ----
    public Sprite sprite; // 0x10
    public Func<UnitClass, bool> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F13B58 Offset: 0x1F13B58
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F1488C Offset: 0x1F1488C
    internal bool <LoadUnitIconSprites>b__0(UnitClass e)
    {
        if ((*(0x3B0AB22) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = this;
            x20 = e;
            goto L_1F148D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
        IL2CPP_RUNTIME_CLASS_INIT("DisplayData" /* string literal */);
        *(0x3B0AB22) = 1;
        L_1F148D4:
        if (e == 0) goto L_1F149C8;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(e + 0x40);
            goto L_1F148F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(e + 0x40);
        L_1F148F4:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) goto L_1F1493C;
        if (this.sprite == 0) {
            x0 = this.sprite;
            goto L_1F149C8;
        }
        t2 = UnityEngine.Object.get_name(this.sprite);
        if (MEM64(e + 0x40) == 0) {
            x0 = t2;
            goto L_1F149C8;
        }
        t3 = System.String.Equals(t2, MEM64(MEM64(e + 0x40) + 0x50), 3);
        if ((t3 & 1) == 0) goto L_1F1494C;
        x0 = 1;
        goto L_1F14940;
        L_1F1493C:
        x0 = 0;
        L_1F14940:
        return x0;
        L_1F1494C:
        if (MEM64(e + 0x40) == 0) {
            x0 = MEM64(e + 0x40);
            goto L_1F149C8;
        }
        t4 = UnityEngine.Component.get_gameObject(MEM64(e + 0x40));
        if (t4 == 0) {
            x0 = t4;
            goto L_1F149C8;
        }
        t5 = UnityEngine.Object.get_name(t4);
        if (t5 == 0) {
            x0 = t5;
            goto L_1F149C8;
        }
        t6 = System.String.Replace(t5, "DisplayData" /* string literal */, MEM64(MEM64(typeof(string) + 0xB8)));
        if (this.sprite == 0) {
            x0 = t6;
            goto L_1F149C8;
        }
        t7 = UnityEngine.Object.get_name(this.sprite);
        return System.String.Equals(t6, t7, 3); // tail call
        L_1F149C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
