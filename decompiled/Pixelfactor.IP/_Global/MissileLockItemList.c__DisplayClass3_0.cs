// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 183
// ============================================================================
private sealed class MissileLockItemList.<>c__DisplayClass3_0
{
    // ---- Fields ----
    public Unit pUnit; // 0x10
    public Func<Missile, float> <>9__0; // 0x18

    // ---- Methods ----

    // RVA: 0x1F8F9F4 Offset: 0x1F8F9F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1F8FAC4 Offset: 0x1F8FAC4
    internal float <update>b__0(Missile e)
    {
        if (this.pUnit == 0) {
            x0 = this.pUnit;
            x1 = e;
            goto L_1F8FB98;
        }
        t1 = UnityEngine.Component.get_transform(this.pUnit);
        if (t1 == 0) {
            x0 = t1;
            goto L_1F8FB98;
        }
        t2 = UnityEngine.Transform.get_position(t1);
        if (e == 0) {
            x0 = t2;
            goto L_1F8FB98;
        }
        t3 = UnityEngine.Component.get_transform(e);
        if (t3 == 0) {
            x0 = t3;
            goto L_1F8FB98;
        }
        UnityEngine.Transform.get_position(t3);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_1F8FB48;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_1F8FB48:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x0 = typeof(System.Math);
            goto L_1F8FB6C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_1F8FB6C:
        return x0;
        L_1F8FB98:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
