// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2149
// ============================================================================
private class ProjectileTurretComponent.ProjectileClassComparer : IComparer<ProjectileClass>
{
    // ---- Methods ----

    // RVA: 0x21265E0 Offset: 0x21265E0
    public int Compare(ProjectileClass x, ProjectileClass y)
    {
        if ((*(0x3B0BDC2) & 1) != 0) {
            x0 = this;
            x1 = x;
            x19 = y;
            x2 = y;
            x20 = x;
            goto L_2126614;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0BDC2) = 1;
        L_2126614:
        if (x == 0) goto L_21266B4;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x21 = MEM64(x + 0x38);
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_2126634;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x21 = MEM64(x + 0x38);
        x22 = &slot(typeof(UnityEngine.Object));
        L_2126634:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) goto L_21266A0;
        if (y == 0) {
            x0 = t1;
            goto L_21266B4;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = MEM64(y + 0x38);
            goto L_2126660;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = MEM64(y + 0x38);
        L_2126660:
        t2 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t2 & 1) == 0) goto L_21266A0;
        if (MEM64(x + 0x38) == 0) {
            x0 = t2;
            goto L_21266B4;
        }
        if (MEM64(y + 0x38) == 0) {
            x0 = t2;
            goto L_21266B4;
        }
        return System.Int32.CompareTo((MEM64(x + 0x38) + 0x28), MEM32(MEM64(y + 0x38) + 0x28)); // tail call
        L_21266A0:
        return 1;
        L_21266B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21265D8 Offset: 0x21265D8
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
