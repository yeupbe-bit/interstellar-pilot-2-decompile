// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1771
// ============================================================================
private sealed class CourierMissionGenerator.<>c__DisplayClass10_0
{
    // ---- Fields ----
    public Unit currentUnit; // 0x10
    public int maxJumpDistance; // 0x18

    // ---- Methods ----

    // RVA: 0x2077EF0 Offset: 0x2077EF0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20784B0 Offset: 0x20784B0
    internal bool <FindRandomTargetStation>b__0(Unit e)
    {
        if ((*(0x3B0B73B) & 1) != 0) {
            x1 = e;
            x19 = this;
            x20 = e;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_20784EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B73B) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_20784EC:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = this.currentUnit;
            goto L_2078500;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = this.currentUnit;
        L_2078500:
        t1 = UnityEngine.Object.op_Inequality(e, x21);
        if ((t1 & 1) == 0) goto L_2078588;
        if (e == 0) {
            x0 = t1;
            goto L_20785BC;
        }
        t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(e);
        if ((t2 & 1) == 0) goto L_2078588;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = MEM64(e + 0xA8);
            goto L_207853C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = MEM64(e + 0xA8);
        L_207853C:
        t3 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t3 & 1) == 0) goto L_2078588;
        if (this.currentUnit == 0) {
            x0 = t3;
            goto L_20785BC;
        }
        if (MEM64(e + 0xA8) == 0) {
            x0 = MEM64(e + 0xA8);
            goto L_20785BC;
        }
        t4 = Pixelfactor.IP.Engine.Factions.Faction.HasAttitudeToFaction(MEM64(e + 0xA8), MEM64(this.currentUnit + 0xA8));
        if ((t4 & 1) == 0) goto L_2078588;
        if (this.currentUnit == 0) {
            x0 = this.currentUnit;
            goto L_20785BC;
        }
        t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(this.currentUnit, MEM64(e + 0xA8));
        if ((t5 & 1) == 0) goto L_207859C;
        L_2078588:
        x0 = 0;
        L_207858C:
        return x0;
        L_207859C:
        t6 = Pixelfactor.IP.Engine.Unit.GetJumpDistTo(e, this.currentUnit);
        x0 = (t6 <= this.maxJumpDistance ? 1 : 0);
        goto L_207858C;
        L_20785BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
